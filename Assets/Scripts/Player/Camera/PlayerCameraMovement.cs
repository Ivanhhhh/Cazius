using UnityEngine;

public class PlayerCameraMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _followAnchor;
    [SerializeField] private Transform _cameraTarget;
    [SerializeField] private Transform _cameraRigTransform;
    [SerializeField] private Camera _camera;
    [SerializeField] private Player_CameraRecoil _recoil;
    [SerializeField] private PlayerMovement _playerMovement;

    [Header("Camera Elevator Logic")]
    [SerializeField] private float _rotationCenterY = 0.6f;
    [SerializeField] private float _rotationCenterZ = 0.2f;
    [SerializeField] private float _cameraXOffset = 1.33f;

    [Header("Camera Height (Y)")]
    [SerializeField] private float _minCameraY = -0.67f;
    [SerializeField] private float _maxCameraY = 0.76f;

    [Header("Camera Depth (Z)")]
    [SerializeField] private float _minCameraZ = -1.2f;
    [SerializeField] private float _maxCameraZ = -0.83f;

    [Header("Camera Target Dynamic")]
    [SerializeField] private float _minTargetY = 4.95f;
    [SerializeField] private float _maxTargetY = -0.67f;

    [Header("Camera Collision")]
    [SerializeField] private float _sphereCollisionRadius = 0.2f;
    [SerializeField] private LayerMask _cameraCollisionMask;
    [SerializeField] private float _xOffsetShiftSpeed = 10f;
    [SerializeField] private float _xOffsetReturnSpeed = 5f;

    [Header("Aim Settings")]
    [SerializeField] private float _normalFOV = 60f;
    [SerializeField] private float _aimFOV = 47f;
    [SerializeField] private float _fovSpeed = 25f;

    [Header("Rotation Smoothing")]
    [SerializeField, Min(0f)] private float _rotationSmoothTime = 0.035f;
    [SerializeField, Min(0f)] private float _aimRotationSmoothTime = 0.012f;

    [Header("Position Smoothing")]
    [Tooltip("Inercia de la cámara al seguir al jugador (genera el retraso al moverse, girar o frenar). Solo se nota si Max Follow Distance es mayor a 0. Al frenar en seco tras un sprint, compite con el Return Smooth Time del sprint y manda el valor más bajo (más rápido).")]
    [SerializeField, Min(0f)] private float _positionSmoothTime = 0.04f;

    [Tooltip("Inercia de la cámara mientras apuntas. No tiene efecto visual si Max Follow Distance está en 0.")]
    [SerializeField, Min(0f)] private float _aimPositionSmoothTime = 0.015f;

    [Tooltip("Límite máximo que la cámara puede rezagarse detrás del jugador. En 0 la cámara va pegada y anula Position Smooth Time. Se actualiza en tiempo real desde eventos como Player_EdenSprint (donde Return Smooth Time lo cierra suavemente a 0 si sigues caminando al soltar el sprint).")]
    [SerializeField, Min(0f)] private float _maxFollowDistance = 0f;

    private Vector3 _smoothedPosition;
    private bool _positionInitialized;
    private bool _isSprinting;
    private float _currentMaxFollowDistance;

    private float _smoothedYaw;
    private float _smoothedPitch;
    private float _smoothedPitchT;

    private bool _rotationInitialized;

    private float _currentXOffset;
    private float _lastPitchT = 0.5f;


    private void Awake()
    {
        _currentXOffset = _cameraXOffset;
    }
        private void OnEnable()
    {
        Player_EdenSprint.OnMaxFollowDistanceChanged += SetMaxFollowDistance;
    }

    private void OnDisable()
    {
        Player_EdenSprint.OnMaxFollowDistanceChanged -= SetMaxFollowDistance;
    }

    public void SetMaxFollowDistance(float distance)
    {
        _maxFollowDistance = Mathf.Max(0f, distance);
    }

    private void LateUpdate()
    {
        if (_playerMovement == null)
            return;

        float targetYaw = _playerMovement.CameraYaw;
        float targetPitch = _playerMovement.CameraPitch;
        float targetPitchT = _playerMovement.CameraPitchT;

        if (!_rotationInitialized)
        {
            _smoothedYaw = targetYaw;
            _smoothedPitch = targetPitch;
            _smoothedPitchT = targetPitchT;

            _rotationInitialized = true;
        }

        float smoothTime = _playerMovement.IsAiming
            ? _aimRotationSmoothTime
            : _rotationSmoothTime;

        float interpolation = smoothTime <= 0f
            ? 1f
            : 1f - Mathf.Exp(-Time.deltaTime / smoothTime);

        _smoothedYaw = Mathf.LerpAngle(
            _smoothedYaw, targetYaw, interpolation);

        _smoothedPitch = Mathf.Lerp(
            _smoothedPitch, targetPitch, interpolation);

        _smoothedPitchT = Mathf.Lerp(
            _smoothedPitchT, targetPitchT, interpolation);

        UpdateCameraPose(
            _smoothedYaw,
            _smoothedPitch,
            _smoothedPitchT
        );

        if (_playerMovement.isActiveAndEnabled)
        {
            _playerMovement.UpdateVisualAim();
        }
    }

    public void UpdateCameraPose(float yaw, float pitch, float pitchT)
    {
        transform.SetPositionAndRotation(
            CalculateFollowPosition(),
            Quaternion.Euler(0f, yaw, 0f)
        );

        _lastPitchT = pitchT;
        ApplyCameraPitch(pitch, pitchT);

        Vector3 pivotPosition = transform.position
                              + Vector3.up * _rotationCenterY
                              + transform.forward * _rotationCenterZ;

        Vector3 collisionPivot = _followAnchor.position
                       + Vector3.up * _rotationCenterY
                       + transform.forward * _rotationCenterZ;

        float dynamicYOffset = Mathf.Lerp(_minCameraY, _maxCameraY, pitchT);
        float dynamicZOffset = Mathf.Lerp(_minCameraZ, _maxCameraZ, pitchT);

        float targetXOffset = _cameraXOffset;  

        Vector3 desiredFull = pivotPosition
                            + transform.right * _cameraXOffset
                            + Vector3.up * dynamicYOffset
                            + transform.forward * dynamicZOffset;

        Vector3 dirFull = desiredFull - collisionPivot;

        if (Physics.Raycast(pivotPosition, dirFull.normalized, dirFull.magnitude, _cameraCollisionMask))
        {
            targetXOffset = 0f;

            Vector3 desiredCenter = pivotPosition
                                  + Vector3.up * dynamicYOffset
                                  + transform.forward * dynamicZOffset;

            Vector3 dirCenter = desiredCenter - collisionPivot;

            if (Physics.Raycast(pivotPosition, dirCenter.normalized, dirCenter.magnitude, _cameraCollisionMask))
            {
                targetXOffset = -_cameraXOffset;
            }
        }

        float lerpSpeed = (targetXOffset == _cameraXOffset) ? _xOffsetReturnSpeed : _xOffsetShiftSpeed;
        _currentXOffset = Mathf.Lerp(_currentXOffset, targetXOffset, Time.deltaTime * lerpSpeed);

        Vector3 desiredPosition = pivotPosition
                              + transform.right * _currentXOffset
                              + Vector3.up * dynamicYOffset
                              + transform.forward * dynamicZOffset;

        Vector3 direction = desiredPosition - collisionPivot;
        float distance = direction.magnitude;

        if (Physics.SphereCast(pivotPosition, _sphereCollisionRadius, direction.normalized,
                                out RaycastHit hit, distance, _cameraCollisionMask))
        {
            float safeDistance = Mathf.Max(0f, hit.distance - _sphereCollisionRadius);

            _cameraRigTransform.position =
                collisionPivot + direction.normalized * safeDistance;
        }
        else
        {
            _cameraRigTransform.position = desiredPosition;
        }

        _cameraRigTransform.LookAt(_cameraTarget.position);

        _cameraRigTransform.rotation *= Quaternion.Euler(_recoil.CurrentRotation);

    }

    private void ApplyCameraPitch(float pitch, float pitchT)
    {
        _cameraTarget.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        Vector3 localPos = _cameraTarget.localPosition;
        localPos.y = Mathf.Lerp(_minTargetY, _maxTargetY, pitchT);
        _cameraTarget.localPosition = localPos;
    }

    public void UpdateFieldOfView(bool isAiming)
    {
        float targetFOV = isAiming ? _aimFOV : _normalFOV;
        _camera.fieldOfView = Mathf.Lerp(
            _camera.fieldOfView, targetFOV, Time.deltaTime * _fovSpeed
        );
    }

    private void OnDrawGizmos()
    {
        if (_followAnchor == null) return;

        Transform basis = Application.isPlaying ? transform : _followAnchor;
        Vector3 pivotPosition = basis.position
                              + Vector3.up * _rotationCenterY
                              + basis.forward * _rotationCenterZ;

        float pitchT = Application.isPlaying ? _lastPitchT : 0.5f;
        float dynamicYOffset = Mathf.Lerp(_minCameraY, _maxCameraY, pitchT);
        float dynamicZOffset = Mathf.Lerp(_minCameraZ, _maxCameraZ, pitchT);

        float xOffset = Application.isPlaying ? _currentXOffset : _cameraXOffset;

        Vector3 desiredPosition = pivotPosition
                                + basis.right * xOffset
                                + Vector3.up * dynamicYOffset
                                + basis.forward * dynamicZOffset;

        Vector3 direction = desiredPosition - pivotPosition;
        float distance = direction.magnitude;

        if (Physics.SphereCast(pivotPosition, _sphereCollisionRadius, direction.normalized,
                                out RaycastHit hit, distance, _cameraCollisionMask))
        {
            Vector3 clampedPosition = pivotPosition
                                    + direction.normalized
                                    * Mathf.Max(0f, hit.distance - _sphereCollisionRadius);

            Gizmos.color = Color.red;
            Gizmos.DrawLine(pivotPosition, clampedPosition);

            Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
            Gizmos.DrawSphere(clampedPosition, _sphereCollisionRadius);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(clampedPosition, _sphereCollisionRadius);

            Gizmos.color = new Color(1f, 1f, 0f, 0.4f);
            Gizmos.DrawLine(clampedPosition, desiredPosition);
            Gizmos.DrawWireSphere(desiredPosition, _sphereCollisionRadius);
        }
        else
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(pivotPosition, desiredPosition);

            Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
            Gizmos.DrawSphere(desiredPosition, _sphereCollisionRadius);
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(desiredPosition, _sphereCollisionRadius);
        }

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(pivotPosition, 0.05f);

    }

    private Vector3 CalculateFollowPosition()
    {
        Vector3 targetPosition = _followAnchor.position;

        if (!_positionInitialized)
        {
            _smoothedPosition = targetPosition;
            _positionInitialized = true;
        }

        float smoothTime = _playerMovement.IsAiming
            ? _aimPositionSmoothTime
            : _positionSmoothTime;

        float interpolation = smoothTime <= 0f
            ? 1f
            : 1f - Mathf.Exp(-Time.deltaTime / smoothTime);

        _smoothedPosition = Vector3.Lerp(
            _smoothedPosition,
            targetPosition,
            interpolation
        );

        _smoothedPosition.y = targetPosition.y;

        Vector3 offset = _smoothedPosition - targetPosition;

        _smoothedPosition = targetPosition +
            Vector3.ClampMagnitude(offset, _maxFollowDistance);

        return _smoothedPosition;
    }

}
