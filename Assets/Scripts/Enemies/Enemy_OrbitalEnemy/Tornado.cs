using UnityEngine;
using UnityEngine.VFX;
using System.Collections;
using System.Collections.Generic;

public class Tornado : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform targetToFollow;

    [Header("Visual Effects")]
    [SerializeField] private VisualEffect anticipationVFX;

    [Header("Ataque con Shader _Dissolve")]
    [SerializeField] private GameObject attackVisualObject;
    [SerializeField] private string dissolvePropertyName = "_Dissolve";
    [SerializeField] private float dissolveStartValue = 7f;
    [SerializeField] private float dissolveEndValue = 60f;
    [SerializeField] private float dissolveSpeedIn = 15f;
    [SerializeField] private float dissolveSpeedOut = 10f;

    [Header("Objetos a Activar en el Pico del Ataque")]
    [SerializeField] private GameObject[] objectsToActivateAfterDissolveIn;

    [Header("Colliders del Ataque")]
    [SerializeField] private GameObject[] colliders;

    [Header("Configuración de Tiempos y Movimiento")]
    [SerializeField] private float anticipationTime = 3f;
    [SerializeField] private float followSpeed = 10f;
    [SerializeField] private float followYOffset = 1.5f;

    private bool _isFollowing = false;
    private Renderer _attackRenderer;
    private MaterialPropertyBlock _propertyBlock;
    private float _currentDissolve;
    private bool _isSequenceRunning = false;
    private Coroutine _sequenceCoroutine;
    private readonly List<Enemy_HealthSystem> _activatedEnemies = new List<Enemy_HealthSystem>();
    private bool _subscribedToBossDie = false;

    void Start()
    {
        if (GameManager.Instance != null && GameManager.Instance.Player != null)
            targetToFollow = GameManager.Instance.Player.transform;

        if (attackVisualObject != null)
        {
            _attackRenderer = attackVisualObject.GetComponentInChildren<Renderer>();
            _propertyBlock = new MaterialPropertyBlock();
        }
        else
        {
            Debug.LogWarning("Falta asignar el attackVisualObject en el Inspector.");
        }

        // Suscribirse al evento Die del BossFightManager
        if (BossFightManager.Instance != null)
        {
            BossFightManager.Instance.Die += OnBossDied;
            _subscribedToBossDie = true;
        }
        else
        {
            Debug.LogWarning("[Tornado] BossFightManager.Instance es null en Start. " +
                             "Se intentará suscribir en cuanto esté disponible.");
            StartCoroutine(WaitAndSubscribeBossDie());
        }

        _sequenceCoroutine = StartCoroutine(SequenceRoutine());
    }

    void OnDestroy()
    {
        // Desuscribirse siempre para evitar leaks / callbacks sobre objetos muertos
        if (_subscribedToBossDie && BossFightManager.Instance != null)
            BossFightManager.Instance.Die -= OnBossDied;

        // Por si quedaron enemigos suscriptos por error
        UnsubscribeAllEnemies();
    }

    private IEnumerator WaitAndSubscribeBossDie()
    {
        while (BossFightManager.Instance == null)
            yield return null;

        BossFightManager.Instance.Die += OnBossDied;
        _subscribedToBossDie = true;
    }

    void LateUpdate()
    {
        if (_isFollowing && targetToFollow != null)
        {
            Vector3 targetPosition = targetToFollow.position;
            targetPosition.y += followYOffset;
            transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * followSpeed);
        }
    }

    private IEnumerator SequenceRoutine()
    {
        _isSequenceRunning = true;

        // --- 1. ANTICIPACIÓN ---
        _isFollowing = true;
        if (anticipationVFX != null) anticipationVFX.gameObject.SetActive(true);
        yield return new WaitForSeconds(anticipationTime);

        // --- 2. INICIO DEL ATAQUE ---
        _isFollowing = false;
        if (anticipationVFX != null) anticipationVFX.gameObject.SetActive(false);

        Debug.Log("Iniciando ataque con Dissolve");
        if (attackVisualObject != null) attackVisualObject.SetActive(true);
        SetCollidersState(true);

        // --- 3. SUBIR DISSOLVE (7 → 60) ---
        _currentDissolve = dissolveStartValue;
        SetDissolveValue(_currentDissolve);

        while (_currentDissolve < dissolveEndValue)
        {
            _currentDissolve = Mathf.MoveTowards(_currentDissolve, dissolveEndValue, dissolveSpeedIn * Time.deltaTime);
            SetDissolveValue(_currentDissolve);
            yield return null;
        }

        // --- 4. ACTIVAR OBJETOS Y GUARDAR REFERENCIAS ---
        Debug.Log("Dissolve llegó a 60. Activando objetos secundarios.");
        if (objectsToActivateAfterDissolveIn != null)
        {
            foreach (GameObject obj in objectsToActivateAfterDissolveIn)
            {
                if (obj == null) continue;

                obj.SetActive(true);

                // Guardar referencia para poder forzar su muerte si el boss muere
                var enemyHealth = obj.GetComponent<Enemy_HealthSystem>(); // o Enemy_HealthSystem_Base
                if (enemyHealth != null)
                    _activatedEnemies.Add(enemyHealth);
            }
        }

        // --- 5. ESPERAR A QUE LOS OBJETOS DESAPAREZCAN ---
        // (Flujo normal: mueren por daño del jugador u otra fuente)
        yield return new WaitUntil(() => AllObjectsAreGone());

        // --- 6. BAJAR DISSOLVE (60 → 7) ---
        Debug.Log("Objetos destruidos. Iniciando Dissolve Out.");
        while (_currentDissolve > dissolveStartValue)
        {
            _currentDissolve = Mathf.MoveTowards(_currentDissolve, dissolveStartValue, dissolveSpeedOut * Time.deltaTime);
            SetDissolveValue(_currentDissolve);
            yield return null;
        }

        // --- 7. LIMPIEZA ---
        Cleanup();
    }

    // === NUEVO: Handler del evento Die de BossFightManager ===
    private void OnBossDied()
    {
        if (!_isSequenceRunning) return;

        Debug.Log("[Tornado] BossFightManager.Die disparado. Interrumpiendo secuencia.");

        // 1) Frenar la corrutina de la secuencia (si ya terminó, no pasa nada)
        if (_sequenceCoroutine != null)
        {
            StopCoroutine(_sequenceCoroutine);
            _sequenceCoroutine = null;
        }

        // 2) Matar a todos los enemigos activados que sigan vivos
        foreach (var enemy in _activatedEnemies)
        {
            if (enemy != null && !enemy.IsDead)
                enemy.ForceDie();
        }

        // 3) Limpieza total (colliders, visual, VFX, desactivar Tornado)
        Cleanup();
    }

    // === NUEVO: Limpieza compartida (flujo normal y forzado) ===
    private void Cleanup()
    {
        _isSequenceRunning = false;
        _isFollowing = false;

        UnsubscribeAllEnemies();

        SetCollidersState(false);
        if (attackVisualObject != null) attackVisualObject.SetActive(false);
        if (anticipationVFX != null) anticipationVFX.gameObject.SetActive(false);

        Debug.Log("Ataque terminado. Desactivando Tornado.");
        gameObject.SetActive(false);
    }

    private void UnsubscribeAllEnemies()
    {
        // (Si más adelante decidís suscribirte a OnDeath de cada enemigo,
        //  hacelo acá simétricamente. Hoy no los suscribimos.)
        _activatedEnemies.Clear();
    }

    private void SetDissolveValue(float value)
    {
        if (_attackRenderer != null && _propertyBlock != null)
        {
            _attackRenderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetFloat(dissolvePropertyName, value);
            _attackRenderer.SetPropertyBlock(_propertyBlock);
        }
    }

    private void SetCollidersState(bool state)
    {
        if (colliders == null) return;
        foreach (GameObject col in colliders)
            if (col != null) col.SetActive(state);
    }

    private bool AllObjectsAreGone()
    {
        if (objectsToActivateAfterDissolveIn == null || objectsToActivateAfterDissolveIn.Length == 0)
            return true;

        foreach (GameObject obj in objectsToActivateAfterDissolveIn)
        {
            if (obj != null && obj.activeInHierarchy)
                return false;
        }
        return true;
    }
}