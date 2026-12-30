using System.Collections.Generic;
using UnityEngine;

public class TutorialTrigger : MonoBehaviour
{
    [Header("Tutorials")]
    [SerializeField] private TutorialData[] _tutorials;

    [Header("Trigger Settings")]
    [SerializeField] private bool _triggerOnce = true;

    private bool _hasTriggered;

    private readonly HashSet<Collider> _playerColliders = new();

    private void OnTriggerEnter(Collider other)
    {
        if (!isActiveAndEnabled)
            return;

        if (_triggerOnce && _hasTriggered)
            return;

        if (!IsPlayer(other))
            return;

        if (!_playerColliders.Add(other))
            return;

        if (_playerColliders.Count > 1)
            return;

        TriggerTutorials();
    }

    private void OnTriggerExit(Collider other)
    {
        _playerColliders.Remove(other);
    }

    private void OnDisable()
    {
        _playerColliders.Clear();
    }

    private void TriggerTutorials()
    {
        if (_tutorials == null || _tutorials.Length == 0)
            return;

        foreach (TutorialData tutorial in _tutorials)
        {
            if (tutorial == null)
                continue;

            TutorialEvents.RequestTutorial(tutorial);

            _hasTriggered = true;
        }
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
}