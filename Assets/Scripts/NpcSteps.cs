using UnityEngine;
using static SFXManager;

public class NpcSteps : MonoBehaviour
{
    [SerializeField] private SFXManager.SFXCategoryType _sfx;
    [SerializeField] private float _interval = 0.5f;

    private Vector3 _lastPosition;
    private float _timer;

    private void Update()
    {
        bool isMoving = Vector3.Distance(transform.position, _lastPosition) > 0.001f;
        _lastPosition = transform.position;

        if (!isMoving) { _timer = 0f; return; }

        _timer -= Time.deltaTime;
        if (_timer > 0f) return;

        SFXManager.Instance.PlaySFXAtPosition(_sfx, transform.position);
        _timer = _interval;
    }
}