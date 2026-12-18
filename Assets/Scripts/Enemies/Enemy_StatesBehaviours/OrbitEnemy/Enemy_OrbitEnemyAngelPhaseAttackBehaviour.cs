using UnityEngine;

public class Enemy_OrbitEnemyAngelPhaseAttackBehaviour : Enemy_OrbitEnemyAngelPhaseChasingBehaviour
{
    private readonly Enemy_OrbitEnemyData _orbitData;
    private readonly Enemy_OrbitEnemySecondAttackBehaviour _secondAttack;

    private bool _hasAttackedOnce;
    private float _secondAttackReadyTime;
    private float _specialAttackReadyTime;
    private const float SPECIAL_ATTACK_COOLDOWN = 50f;

    public Enemy_OrbitEnemyAngelPhaseAttackBehaviour(
        Transform transform,
        Rigidbody rb,
        Transform playerTransform,
        FlyingEnemyStatsSO stats,
        Vector3 targetPosition,
        Enemy_OrbitEnemyData orbitData)
        : base(transform, rb, playerTransform, stats, targetPosition)
    {
        _orbitData = orbitData;
        _secondAttack = new Enemy_OrbitEnemySecondAttackBehaviour(orbitData);
    }

    public override void EnterChase()
    {
        base.EnterChase();
        _hasAttackedOnce = false;
        _secondAttackReadyTime = 0f;
    }

    protected override void ExecuteAttack()
    {
        if (IsBossDead()) return;
        if (_orbitData.IsInSecondPhaseWave2OrMore && Time.time >= _specialAttackReadyTime)
        {
            _specialAttackReadyTime = Time.time + SPECIAL_ATTACK_COOLDOWN;
            if (_orbitData.EnemyMeteoriteSpawnZone != null)
                _orbitData.EnemyMeteoriteSpawnZone.SpawnSpecialAttack();
            return;
        }

        if (!_hasAttackedOnce)
        {
            _hasAttackedOnce = true;
            Debug.Log("Second Attack Made");
            DoSecondAttack();
            return;
        }

        bool canRollSecondAttack = Time.time >= _secondAttackReadyTime;

        if (canRollSecondAttack && Random.value <= _orbitData.SecondAttackChance)
            DoSecondAttack();
        else
            FireMeteorites();
    }

    private bool IsBossDead()
    {
        if (BossFightManager.Instance != null && BossFightManager.Instance.IsDead) return true;
        if (_orbitData != null && _orbitData.HealthSystem != null && _orbitData.HealthSystem.IsDead) return true;
        return false;
    }

    private void DoSecondAttack()
    {
        _secondAttack.SpawnEnemies();
        _secondAttackReadyTime = Time.time + _orbitData.SecondAttackCooldown;
    }

    private void FireMeteorites()
    {
        Enemy_MeteoriteSpawnZone zone = _orbitData.EnemyMeteoriteSpawnZone;
        if (zone == null) return;
        zone.SpawnMultiple(_orbitData.MeteoriteCount);
    }

    protected override void OnInitialWaitEntered()
    {
        if (_orbitData.AngelBossVisuals != null)
            _orbitData.AngelBossVisuals.EyeChangePhase();
        _orbitData.HealthSystem.SetInvulnerable(true);
    }

    // --- AQUÍ ESTÁ EL CAMBIO: Ejecución secuencial directa ---
    protected override void OnSecondWaitEntered()
    {
        SwapModels();

        SpawnThrone();

        PlayLaser();
    }

    protected override void OnLookAtPlayerEntered()
    {
        // El jefe entra en la fase de ataque, se vuelve vulnerable
        _orbitData.HealthSystem.SetInvulnerable(false);
    }
    private void SwapModels()
    {
        if (_orbitData.FirstPhaseModel != null) _orbitData.FirstPhaseModel.SetActive(false);
        if (_orbitData.SecondPhaseModel != null) _orbitData.SecondPhaseModel.SetActive(true);
        Debug.Log("Models Swapped");
    }

    private void SpawnThrone()
    {
        if (_orbitData.ThroneVisuals != null) _orbitData.ThroneVisuals.Spawn();
        BossFightManager.Instance.TriggerSwapPhase();
    }

    private void PlayLaser()
    {
        if (_orbitData.LaserBeamEffect != null) _orbitData.LaserBeamEffect.SetActive(true);
    }

    private void HandleSecondPhaseWaveCleared()
    {
        _orbitData.RequestSecondPhaseRespawn();
    }
}