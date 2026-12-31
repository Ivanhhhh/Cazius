using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private PlayerCameraMovement _cameraMovement;
    [SerializeField] private Animator _animator;
    [SerializeField] private Camera playerCamera;

    [Header("Movement")]
    [SerializeField] public float _moveSpeed = 10f;
    [SerializeField] private float _groundingForce = 20f;
    [SerializeField] private float _groundCheckDistance = 0.1f;
    public float MoveSpeed => _moveSpeed;
    private float _speedMultiplier = 1f;
    private float _sprintSpeedMultiplier = 1f;
    [Header("Camera Input")]
    [SerializeField] private float _mouseSensitivityY = 0.115f;
    [SerializeField] private float _mouseSensitivityX = 0.15f;
    private float _sensMult = 1.0f;
    [SerializeField] private float _minPitch = -20f;
    [SerializeField] private float _maxPitch = 20f;
    private bool _inventoryCameraLocked;
    private float _pitchBeforeInventory;
    [SerializeField] private float _inventoryPitch = 0f;

    public float CameraYaw => _yaw;
    public float CameraPitch => _cameraPitch;

    public float CameraPitchT => Mathf.InverseLerp(_minPitch,_maxPitch,_cameraPitch);

    [Header("Crosshair Aim Target")]
    [SerializeField] private Transform _targetObject;

    [SerializeField] private LayerMask _aimCollisionMask;

    [SerializeField] private float _maximumAimDistance = 100f;

    [SerializeField] private float _fallbackAimDistance = 30f;

    [SerializeField] private float _followSpeed = 25f;

    [SerializeField] private float _minimumVisualAimDistance = 10f;

    [SerializeField] Transform _headWallOrigin;
    [SerializeField] float _headWallRadius = 0.15f;
    [SerializeField] float _headWallDistance = 0.35f;
    [SerializeField] float _minimumBlockedAimYOffset = -0.05f;
    [SerializeField] float _headWallBlendSpeed = 12f;

    private float _headWallBlend;

    private Vector3 _currentAimPoint;

    public Vector3 CurrentAimPoint => _currentAimPoint;

    private Vector3 _visualAimPoint;
    private Vector3 _actualAimPoint;

    public Vector3 ActualAimPoint => _actualAimPoint;

    [Header("Visual Aim Alignment")]
    [SerializeField] private Transform _modelAimPivot;

    [SerializeField] private float _aimYawOffset = 8f;

    [SerializeField] private float _aimYawRotationSpeed = 12f;

    private Quaternion _modelAimDefaultLocalRotation;

    [Header("Visual Aim Target Offset")]
    [SerializeField] private float _aimTargetYawOffset = 5f;

    [SerializeField] private float _aimTargetYawSpeed = 10f;

    [Header("ShowUIAmmo")]

    [SerializeField] private DiageticAmmoUIManager _ammoUI;


    private float _currentAimTargetYawOffset;

    private Rigidbody _rb;
    private Camera _camera;
    public Transform CameraTransform => _cameraTransform;
    public PlayerControls _controls;
    private Quaternion _targetRotation;
    private Vector2 _moveInput;
    private Vector2 _lookInput;
    private float _cameraPitch = 0f;
    private bool _isAiming;
    public bool IsAiming => _isAiming;
    private float _aimSpeed;
    private float _yaw;
    private Vector2 _smoothedMoveInput;
    float _verticalOffset;

    public float _currentSpeed { get; set; }

    private bool _canAim = true;

    private void Awake()
    {
        GameManager.Instance.RegisterPlayer(this);
        _camera = _cameraTransform.GetComponent<Camera>();
        _rb = GetComponent<Rigidbody>();
        _aimSpeed = _moveSpeed / 2;
        _targetRotation = _rb.rotation;
        _modelAimDefaultLocalRotation = _modelAimPivot.localRotation;
    }

    private void Start()
    {
        _controls = GameInputManager.Instance.Controls;

        _controls.Player.Move.performed += ctx => _moveInput = ctx.ReadValue<Vector2>();
        _controls.Player.Move.canceled += _ => _moveInput = Vector2.zero;

        _controls.Player.Look.performed += ctx => _lookInput = ctx.ReadValue<Vector2>();
        _controls.Player.Look.canceled += _ => _lookInput = Vector2.zero;

        _controls.Player.Aim.performed += _ =>
        {
            if (_canAim) _isAiming = true;
        };

        _controls.Player.Aim.canceled += _ =>
        {
            _isAiming = false;
        };

        Cursor.lockState = CursorLockMode.Locked;
    }
    private void OnEnable()
    {
        _sensMult = UISensitivityManager.GetSensitivityMult();
        UISensitivityManager.OnSensitivityChanged += UpdateSensMult;
        Player_Block.OnSpeedMultiplierChanged += UpdateSpeedMultiplier;
        Player_EdenSprint.OnSpeedMultiplierChanged += UpdateSprintSpeedMultiplier;
        
    }
    private void OnDisable()
    {
        // Liberar la petición de visibilidad para no dejar la UI colgada
        if (_ammoUI != null)
            _ammoUI.RequestHide(this);
        UISensitivityManager.OnSensitivityChanged -= UpdateSensMult;
        Player_Block.OnSpeedMultiplierChanged -= UpdateSpeedMultiplier;
        Player_EdenSprint.OnSpeedMultiplierChanged -= UpdateSprintSpeedMultiplier;
        _speedMultiplier = 1f;
        _sprintSpeedMultiplier = 1f;
    }

    private void Update()
    {
        HandleLook();
        HandleAim();
        _smoothedMoveInput = Vector2.Lerp(_smoothedMoveInput, _moveInput, Time.deltaTime * 10f);
    }

    private void FixedUpdate()
    {
        ApplyRotation();
        HandleMovement();
    }

    public void UpdateVisualAim()
    {
        UpdateAimTarget();
        HandleVisualAimRotation();
    }


    private void UpdateSensMult(float mult)
    {
        _sensMult = mult;
    }

    void HandleLook()
    {
        if (_inventoryCameraLocked)
            return;

        float mouseX = _lookInput.x * (_mouseSensitivityX * _sensMult);
        float mouseY = _lookInput.y * (_mouseSensitivityY * _sensMult);

        _yaw += mouseX;

        _cameraPitch -= mouseY;

        ApplyCameraPitch();
    }

    private void ApplyCameraPitch()
    {
        _cameraPitch = Mathf.Clamp(_cameraPitch, _minPitch, _maxPitch);
    }

    void HandleMovement()
    {
        float actualSpeed = (_isAiming ? _aimSpeed : _moveSpeed) * _speedMultiplier * _sprintSpeedMultiplier;        
        Vector3 camForward = _cameraTransform.forward;
        Vector3 camRight = _cameraTransform.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 move = camForward * _moveInput.y + camRight * _moveInput.x;

        if (move.sqrMagnitude > 1f)
            move.Normalize();


        _rb.linearVelocity = new Vector3(
            move.x * actualSpeed,
            _rb.linearVelocity.y,
            move.z * actualSpeed

        );




        _rb.AddForce(Vector3.down * _groundingForce, ForceMode.Force);

        bool isMoving = _smoothedMoveInput.sqrMagnitude > 0.01f;

        _animator.SetBool("IsMoving", isMoving);
        _animator.SetFloat("MoveX", _smoothedMoveInput.y, 0.3f, Time.deltaTime);
        _animator.SetFloat("MoveZ", _smoothedMoveInput.x, 0.3f, Time.deltaTime);

        _currentSpeed = _rb.linearVelocity.magnitude;
    }

    void HandleAim()
    {
        _animator.SetBool("IsAiming", _isAiming);

        _cameraMovement.UpdateFieldOfView(_isAiming);

        // NUEVO: pedir mostrar/ocultar la UI de munición según el estado de aim
        if (_ammoUI != null)
        {
            if (_isAiming)
                _ammoUI.RequestShow(this);
            else
                _ammoUI.RequestHide(this);
        }
    }

    void ApplyRotation()
    {
        _rb.MoveRotation(Quaternion.Euler(0f, _yaw, 0f));
    }

    public void ResetInput()
    {
        _moveInput = Vector2.zero;
        _lookInput = Vector2.zero;

        Debug.Log(_moveInput);
    }

    private void HandleVisualAimRotation()
    {
        if (_modelAimPivot == null)
            return;

        float yawOffset = _isAiming ? _aimYawOffset : 0f;

        Quaternion desiredRotation =
            _modelAimDefaultLocalRotation *
            Quaternion.Euler(0f, yawOffset, 0f);

        float interpolation =
            1f - Mathf.Exp(-_aimYawRotationSpeed * Time.deltaTime);

        _modelAimPivot.localRotation = Quaternion.Slerp(
            _modelAimPivot.localRotation,
            desiredRotation,
            interpolation
        );
    }

    private void UpdateAimTarget()
    {
        if (_targetObject == null || _camera == null)
            return;

        Ray crosshairRay = _camera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        float fallbackDistance = Mathf.Max(
            _fallbackAimDistance,
            _minimumVisualAimDistance
        );

        Vector3 fallbackPoint =
            crosshairRay.GetPoint(fallbackDistance);

        _actualAimPoint = fallbackPoint;
        _visualAimPoint = fallbackPoint;

        if (Physics.Raycast(
            crosshairRay,
            out RaycastHit hit,
            _maximumAimDistance,
            _aimCollisionMask,
            QueryTriggerInteraction.Ignore))
        {
            _actualAimPoint = hit.point;

            float distanceFromPlayer =
                Vector3.Distance(transform.position, hit.point);

            if (distanceFromPlayer >= _minimumVisualAimDistance)
            {
                _visualAimPoint = hit.point;
            }
        }

        float interpolation =
            1f - Mathf.Exp(-_followSpeed * Time.deltaTime);

        Vector3 adjustedVisualAimPoint = ApplyVisualAimTargetOffset(_visualAimPoint);

        adjustedVisualAimPoint = ApplyHeadWallLimit(adjustedVisualAimPoint);

        _targetObject.position = Vector3.Lerp(
            _targetObject.position,
            adjustedVisualAimPoint,
            interpolation
        );
    }

    private Vector3 ApplyVisualAimTargetOffset(Vector3 originalAimPoint)
    {
        float desiredYawOffset = _isAiming
            ? _aimTargetYawOffset
            : 0f;

        float interpolation =
            1f - Mathf.Exp(-_aimTargetYawSpeed * Time.deltaTime);

        _currentAimTargetYawOffset = Mathf.Lerp(
            _currentAimTargetYawOffset,
            desiredYawOffset,
            interpolation
        );

        Vector3 rotationPivot = _modelAimPivot != null
            ? _modelAimPivot.position
            : transform.position;

        Vector3 directionToTarget =
            originalAimPoint - rotationPivot;

        if (directionToTarget.sqrMagnitude < 0.001f)
            return originalAimPoint;

        Quaternion yawRotation = Quaternion.AngleAxis(
            _currentAimTargetYawOffset,
            transform.up
        );

        return rotationPivot +
               yawRotation * directionToTarget;
    }

    private Vector3 ApplyHeadWallLimit(Vector3 aimPoint)
    {
        bool wallAhead = Physics.SphereCast(_headWallOrigin.position, _headWallRadius, _headWallOrigin.forward, out RaycastHit hit, _headWallDistance, _aimCollisionMask, QueryTriggerInteraction.Ignore);

        float targetBlend = wallAhead ? 1f : 0f;

        float interpolation = 1f - Mathf.Exp(-_headWallBlendSpeed * Time.deltaTime);

        _headWallBlend = Mathf.Lerp(_headWallBlend, targetBlend, interpolation);

        if (_headWallBlend <= 0.001f)
            return aimPoint;

        Vector3 limitedAimPoint = aimPoint;

        float minimumAimY = _headWallOrigin.position.y + _minimumBlockedAimYOffset;

        if (limitedAimPoint.y < minimumAimY)
        {
            limitedAimPoint.y = minimumAimY;
        }

        return Vector3.Lerp(aimPoint, limitedAimPoint, _headWallBlend);
    }

    private void OnDrawGizmosSelected()
    {
        if (_headWallOrigin == null)
            return;

        Gizmos.DrawWireSphere(_headWallOrigin.position, _headWallRadius);
        Gizmos.DrawLine(_headWallOrigin.position, _headWallOrigin.position + _headWallOrigin.forward * _headWallDistance);
        Gizmos.DrawWireSphere(_headWallOrigin.position + _headWallOrigin.forward * _headWallDistance, _headWallRadius);
    }

    public void BeginInventoryCamera()
    {
        _pitchBeforeInventory = _cameraPitch;

        _inventoryCameraLocked = true;

        _lookInput = Vector2.zero;
    }

    public void SetInventoryCameraBlend(float blend)
    {
        blend = Mathf.Clamp01(blend);

        _cameraPitch = Mathf.Lerp(
            _pitchBeforeInventory,
            _inventoryPitch,
            blend
        );

        ApplyCameraPitch();
    }

    public void EndInventoryCamera()
    {
        _cameraPitch = _inventoryPitch;

        ApplyCameraPitch();

        _inventoryCameraLocked = false;
    }

    public void SetCanAim(bool canAim)
    {
        _canAim = canAim;

        if (!canAim)
        {
            _isAiming = false;
            _animator.SetBool("IsAiming", false);
        }
    }

    private void UpdateSpeedMultiplier(float mult)
    {
        _speedMultiplier = Mathf.Clamp01(mult);
    }
    private void UpdateSprintSpeedMultiplier(float mult)
    {
        _sprintSpeedMultiplier = Mathf.Max(1f, mult);
    }
}