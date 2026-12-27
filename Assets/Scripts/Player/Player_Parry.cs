using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Parry : MonoBehaviour
{
    [Header("Damage Reduction")]
    [Range(0f, 100f)]
    [SerializeField] private float _damageReductionPercent = 50f;
    [SerializeField] private bool _isBlocking;

    [Header("Animation")]
    [SerializeField] private Animator _animator;
    private static readonly int ParryTrigger = Animator.StringToHash("IsBlocking");
    [SerializeField] private ParryCounterVisuals _combatVisuals;

    // Se mantienen los nombres de los eventos para no romper otros scripts
    public event Action _onParryActivated;
    public event Action _onParryEnded;

    // Propiedades públicas para que Player_HealthSystem las consulte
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

        // Evita que la animación o el estado queden trabados si el jugador muere bloqueando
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
            SetBlockingState(false);
    }

    private void SetBlockingState(bool active)
    {
        _isBlocking = active;
        _animator.SetBool(ParryTrigger, active);

        if (active) _onParryActivated?.Invoke();
        else _onParryEnded?.Invoke();
    }

    /// <summary>
    /// Se llama desde Player_HealthSystem.Hit() para reproducir el feedback visual al bloquear un golpe.
    /// </summary>
    public void PlayBlockFeedback()
    {
        _animator.SetTrigger("TakeDamage");
        if (_combatVisuals != null)
            _combatVisuals.PlayParryVisuals();
    }
}