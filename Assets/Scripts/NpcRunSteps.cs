using UnityEngine;

public class NpcRunSteps : MonoBehaviour
{
    [SerializeField] private SFXManager.SFXCategoryType _sfx;
    [SerializeField] private float _interval = 3.6f;
    [SerializeField] private float volume;

    private Vector3 _lastPosition;
    private float _timer;

    private void Update()
    {
        float moved = Vector3.Distance(transform.position, _lastPosition);
        _lastPosition = transform.position;

        // Not moving, or teleported (respawn)
        if (moved < 0.001f || moved > 1f) { _timer = Random.value; return; }

        _timer -= Time.deltaTime;
        if (_timer > 0f) return;

        SFXManager.Instance.PlaySFXAtPosition(_sfx, transform.position);
        _timer = _interval;
    }
}