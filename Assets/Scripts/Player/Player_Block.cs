using System;
using System.Runtime.ConstrainedExecution;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Block : MonoBehaviour
{
    [Header("Damage Reduction")]
    [Range(0f, 100f)]
    [SerializeField] private float _damageReductionPercent = 50f;
    [SerializeField] private bool _isBlocking;

    [Header("Movement Reduction")]
    [Range(0f, 100f)]
    [SerializeField] private float _speedReduction = 40f;

    [Header("Animation")]
    [SerializeField] private Animator _animator;
    private static readonly int ParryTrigger = Animator.StringToHash("IsBlocking");
    [SerializeField] private ParryCounterVisuals _combatVisuals;

    public event Action _onParryActivated;
    public event Action _onParryEnded;

    // Evento desacoplado: envía 1f al soltar, o (1 - reducción) al bloquear
    public static event Action<float> OnSpeedMultiplierChanged;

    public bool IsBlocking => _isBlocking;
    public float DamageReductionPercent => _damageReductionPercent;

    void OnEnable()
    {
        GameInputManager.Instance.Controls.Player.Parry.started += StartBlocking;
        GameInputManager.Instance.Controls.Player.Parry.canceled += StopBlocking;
    }

    void OnDisable()
    {
        GameInputManager.Instance.Controls.Player.Parry.started -= StartBlocking;
        GameInputManager.Instance.Controls.Player.Parry.canceled -= StopBlocking;

        if (_isBlocking)
            SetBlockingState(false);
    }

    private void StartBlocking(InputAction.CallbackContext context)
    {
        if (_animator.GetBool("IsAiming")) return;

        if (!_isBlocking)
            SetBlockingState(true);
    }

    private void StopBlocking(InputAction.CallbackContext context)
    {
        if (_isBlocking)
        {
            SetBlockingState(false);
            Debug.Log("Block Finished");
        }
    }

    private void SetBlockingState(bool active)
    {
        _isBlocking = active;
        _animator.SetBool(ParryTrigger, active);

        // Ej: si _speedReduction es 40%, el multiplicador es 0.6 (60% de velocidad)
        float speedMultiplier = active ? 1f - (_speedReduction / 100f) : 1f;
        OnSpeedMultiplierChanged?.Invoke(speedMultiplier);

        if (active) _onParryActivated?.Invoke();
        else _onParryEnded?.Invoke();
    }

    public void PlayBlockFeedback()
    {
        _animator.SetTrigger("TakeDamage");
        if (_combatVisuals != null)
            _combatVisuals.PlayParryVisuals();
    }
}