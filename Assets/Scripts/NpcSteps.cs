using UnityEngine;

[RequireComponent(typeof(NPCController))]
public class NpcSteps : MonoBehaviour
{
    private const float Interval = 0.5f;

    private NPCController _npc;
    private float _timer;

    private void Awake() => _npc = GetComponent<NPCController>();

    private void Update()
    {
        if (_npc.Velocity.magnitude < 0.1f) { _timer = 0f; return; }

        _timer -= Time.deltaTime;
        if (_timer > 0f) return;

        SFXManager.Instance.PlaySFXAtPosition(SFXManager.SFXCategoryType.CrowDeath, transform.position);
        _timer = Interval;

        Debug.LogError(_npc.Velocity.magnitude);
    }
}