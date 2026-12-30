using UnityEngine;

public class TutorialModalTrigger : MonoBehaviour
{
    [Header("Tutorial")]
    [SerializeField] private TutorialModalData _tutorial;

    [Header("Trigger Settings")]
    [SerializeField] private bool _triggerOnce = true;

    private bool _hasTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (!isActiveAndEnabled)
            return;

        if (_triggerOnce && _hasTriggered)
            return;

        if (_tutorial == null || !IsPlayer(other))
            return;

        _hasTriggered = true;

        TutorialEvents.RequestModal(_tutorial);
    }

    private bool IsPlayer(Collider other)
    {
        Transform current = other.transform;

        while (current != null)
        {
            if (current.CompareTag("Player"))
                return true;

            current = current.parent;
        }

        return false;
    }

    [ContextMenu("Test")]
    private void TestQueue()
    {
        if (!Application.isPlaying)
            return;

        TutorialEvents.RequestModal(_tutorial);
    }
}