using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
public class Player_EdenSprint : MonoBehaviour
{
    [Header("Movement Increase")]
    [Tooltip("Porcentaje extra de velocidad (ej. 50 = +50%, 100 = doble de velocidad).")]
    [Range(0f, 300f)]
    [SerializeField] private float _movementIncrease = 50f;
    [SerializeField] private bool _isSprinting;

    [Header("Camera Follow Distance")]
    [SerializeField, Min(0f)] private float _normalFollowDistance = 0f;
    [SerializeField, Min(0f)] private float _sprintFollowDistance = 0.45f;
    [SerializeField, Min(0f)] private float _enterSmoothTime = 0.15f;
    [SerializeField, Min(0f)] private float _returnSmoothTime = 0.3f;

    public static event Action<float> OnSpeedMultiplierChanged;
    public static event Action<float> OnMaxFollowDistanceChanged;

    public bool IsSprinting => _isSprinting;

    private float _currentFollowDistance;
    private Coroutine _followDistanceRoutine;

    private void Awake()
    {
        _currentFollowDistance = _normalFollowDistance;
    }

    private void OnEnable()
    {
        GameInputManager.Instance.Controls.Player.Sprint.started += StartSprinting;
        GameInputManager.Instance.Controls.Player.Sprint.canceled += StopSprinting;

        if (WorldChangeManager.Instance != null)
            WorldChangeManager.Instance.SwapToPurgatoryEvent += HandleSwapToPurgatory;
    }

    private void OnDisable()
    {
        GameInputManager.Instance.Controls.Player.Sprint.started -= StartSprinting;
        GameInputManager.Instance.Controls.Player.Sprint.canceled -= StopSprinting;

        if (WorldChangeManager.Instance != null)
            WorldChangeManager.Instance.SwapToPurgatoryEvent -= HandleSwapToPurgatory;

        if (_followDistanceRoutine != null)
        {
            StopCoroutine(_followDistanceRoutine);
            _followDistanceRoutine = null;
        }

        if (_isSprinting)
        {
            _isSprinting = false;
            OnSpeedMultiplierChanged?.Invoke(1f);
        }

        // Asegura que la cámara no quede trabada si este componente se desactiva a mitad de transición
        _currentFollowDistance = _normalFollowDistance;
        OnMaxFollowDistanceChanged?.Invoke(_currentFollowDistance);
    }

    private void StartSprinting(InputAction.CallbackContext context)
    {
        if (WorldChangeManager.Instance == null || !WorldChangeManager.Instance.IsInEden)
            return;

        if (!_isSprinting)
            SetSprintingState(true);
    }

    private void StopSprinting(InputAction.CallbackContext context)
    {
        if (_isSprinting)
            SetSprintingState(false);
    }

    private void HandleSwapToPurgatory()
    {
        if (_isSprinting)
            SetSprintingState(false);
    }

    private void SetSprintingState(bool active)
    {
        _isSprinting = active;

        float speedMultiplier = active ? 1f + (_movementIncrease / 100f) : 1f;
        OnSpeedMultiplierChanged?.Invoke(speedMultiplier);

        float targetDistance = active ? _sprintFollowDistance : _normalFollowDistance;
        float smoothTime = active ? _enterSmoothTime : _returnSmoothTime;

        if (_followDistanceRoutine != null)
            StopCoroutine(_followDistanceRoutine);

        _followDistanceRoutine = StartCoroutine(TransitionFollowDistance(targetDistance, smoothTime));
    }

    private IEnumerator TransitionFollowDistance(float targetDistance, float smoothTime)
    {
        while (Mathf.Abs(_currentFollowDistance - targetDistance) > 0.001f)
        {
            float interpolation = smoothTime <= 0f
                ? 1f
                : 1f - Mathf.Exp(-Time.deltaTime / smoothTime);

            _currentFollowDistance = Mathf.Lerp(_currentFollowDistance, targetDistance, interpolation);
            OnMaxFollowDistanceChanged?.Invoke(_currentFollowDistance);

            yield return null;
        }

        _currentFollowDistance = targetDistance;
        OnMaxFollowDistanceChanged?.Invoke(_currentFollowDistance);
        _followDistanceRoutine = null;
    }
}
