using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEngine;

public class Enemy_HealthSystem : MonoBehaviour, Enemy_Interface_Damage
{
    private SoulRandomAmount _RandomAmount;
    [SerializeField] private float _maxHealth = 100f;
    [SerializeField] private float _currentHealth;

    [Header("Soul Energy")]
    [SerializeField] private GameObject _soulEnergyPrefab;

    public Action OnDeath;
    public Action<float> OnDamaged;

    private bool _isDead;
    public bool IsDead => _isDead;
    [SerializeField] private AngelDemonAnim anim;
    [SerializeField] private DitheredTransparency[] _ditheredTransparencies;
    [SerializeField] private float _fadeDuration;
    [SerializeField] private float _healthDelay = 1.2f;
    [SerializeField] private BloodVFX bloodVFXScript;

    void Start()
    {
        _currentHealth = _maxHealth;
        OnDeath += Death;
        anim = GetComponent<AngelDemonAnim>();
        _RandomAmount = GetComponent<SoulRandomAmount>();
    }

    public void TakeDamage(float amount)
    {
        TakeDamageFromPart(amount, BodyPartType.Chest);
    }

    public void TakeDamageFromPart(float amount, BodyPartType part)
    {
        Debug.Log($"[Enemy_HealthSystem] TakeDamage llamado. Amount: {amount}, Vida antes: {_currentHealth}");
        _currentHealth -= amount;
        Debug.Log($"[Enemy_HealthSystem] Vida después: {_currentHealth}");
        SFXManager.Instance.PlaySFXAtPosition(SFXManager.SFXCategoryType.EnemyGruntSFX, transform.position);
        OnDamaged?.Invoke(_currentHealth);

        // Efecto según la parte
        switch (part)
        {
            case BodyPartType.Head:
                HeadShotEffect();
                break;
            case BodyPartType.Chest:
                ChestShotEffect();
                break;
            case BodyPartType.Left_Leg:
                LeftLegShotEffect();
                break;
            case BodyPartType.Right_Leg:
                RightLegShotEffect();
                break;
            case BodyPartType.Left_Arm:
                LeftArmShotEffect();
                break;
            case BodyPartType.Right_Arm:
                RightArmShotEffect();
                break;
        }

        if (_currentHealth <= 0)
            OnDeath?.Invoke();
    }

    void HeadShotEffect()
    {
        Debug.Log("Headshot");
        anim.HeadshotAnim();
        SFXManager.Instance.PlaySFXAtPosition(SFXManager.SFXCategoryType.CriticalHitSFX, transform.position);
    }

    void LeftArmShotEffect()
    {
        anim.LeftArmAnim();
        Debug.Log("Left Arm Shot");
    }
    void RightArmShotEffect()
    {
        anim.RightArmAnim();
        Debug.Log("Right Arm Shot");
    }
    void ChestShotEffect()
    {
        anim.ChestAnim();
        Debug.Log("Chest shot");
    }
    void RightLegShotEffect()
    {
        anim.RightLegAnim();
        Debug.Log("Right Leg shot");
    }
    void LeftLegShotEffect()
    {
        anim.LeftLegAnim();
        Debug.Log("Left Leg shot");
    }
    void Death()
    {
        if (_isDead) return;

        _isDead = true;
        StartCoroutine(DieCoroutine());
    }

    IEnumerator DieCoroutine()
    {
        bloodVFXScript.BloodDead();
        anim.DeactivateEnemy();
        anim.DieAnim();


        foreach (DitheredTransparency dither in _ditheredTransparencies)
        {
            if (dither != null)
                dither.FadeAlphaToZero(_fadeDuration);
        }
        _soulEnergyPrefab.SetActive(true);

        yield return new WaitForSeconds(_healthDelay);

        Debug.Log("Soul Energy Drop");

        Destroy(gameObject);

    }
    public void ForceDie()
    {
        Death();
    }
}
