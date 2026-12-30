using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TutorialTooltip _tooltip;
    [SerializeField] private TutorialModal _modal;

    [Header("Testing")]
    [SerializeField] private TutorialData[] _testTutorials;

    private readonly Queue<TutorialData> _tutorialQueue = new();

    private readonly HashSet<string> _scheduledTutorials = new();

    private readonly HashSet<string> _completedTutorials = new();

    private bool _isProcessing;

    private readonly HashSet<string> _completedModals = new();
    private bool _isModalPlaying;

    private void OnEnable()
    {
        TutorialEvents.OnTutorialRequested += RequestTutorial;
        TutorialEvents.OnTutorialCompleted += CompleteTutorial;
        TutorialEvents.OnModalRequested += RequestModal;
    }

    private void OnDisable()
    {
        TutorialEvents.OnTutorialRequested -= RequestTutorial;
        TutorialEvents.OnTutorialCompleted -= CompleteTutorial;
        TutorialEvents.OnModalRequested -= RequestModal;

        StopAllCoroutines();

        _tutorialQueue.Clear();
        _scheduledTutorials.Clear();

        _isProcessing = false;

        if (_tooltip != null)
            _tooltip.ResetTooltip();

        if (_isModalPlaying && _modal != null)
            _modal.ResetModal();

        _isModalPlaying = false;
    }

    public void RequestTutorial(TutorialData data)
    {
        if (data == null || _tooltip == null)
            return;

        if (string.IsNullOrWhiteSpace(data.tutorialId))
        {
            Debug.LogWarning("Tutorial has no ID.");
            return;
        }

        if (data.actions == null || data.actions.Count == 0)
        {
            Debug.LogWarning("Tutorial has no actions.");
            return;
        }

        if (data.showOnce &&
            _completedTutorials.Contains(data.tutorialId))
        {
            return;
        }

        if (_scheduledTutorials.Contains(data.tutorialId))
            return;

        _tutorialQueue.Enqueue(data);

        _scheduledTutorials.Add(data.tutorialId);

        if (!_isProcessing)
        {
            _isProcessing = true;
            StartCoroutine(ProcessQueue());
        }
    }

    public void RequestModal(TutorialModalData data)
    {
        if (data == null || _modal == null)
            return;

        if (_isModalPlaying || _modal.IsPlaying)
            return;

        if (string.IsNullOrWhiteSpace(data.tutorialId))
            return;

        if (!_modal.isActiveAndEnabled || PauseManager.Instance == null)
            return;

        if (data.showOnce && _completedModals.Contains(data.tutorialId))
            return;

        _isModalPlaying = true;

        StartCoroutine(PlayModal(data));
    }

    private IEnumerator ProcessQueue()
    {
        while (_tutorialQueue.Count > 0)
        {
            TutorialData data = _tutorialQueue.Dequeue();

            yield return _tooltip.PlayTutorial(data);

            if (data.showOnce)
            {
                _completedTutorials.Add(data.tutorialId);
            }

            _scheduledTutorials.Remove(data.tutorialId);
        }

        _isProcessing = false;
    }

    private IEnumerator PlayModal(TutorialModalData data)
    {
        yield return _modal.PlayTutorial(data);

        if (data.showOnce)
            _completedModals.Add(data.tutorialId);

        _isModalPlaying = false;
    }

    private void CompleteTutorial(string tutorialId)
    {
        if (!_isProcessing)
            return;

        _tooltip.CompleteActionTutorial(tutorialId);
    }

    [ContextMenu("Test Queue")]
    private void TestQueue()
    {
        if (!Application.isPlaying)
            return;

        foreach (TutorialData data in _testTutorials)
        {
            TutorialEvents.RequestTutorial(data);
        }
    }

    [ContextMenu("Test Complete Current Tutorial")]
    private void TestCompleteCurrentTutorial()
    {
        if (!Application.isPlaying)
            return;

        if (_tooltip.CurrentTutorial == null)
            return;

        TutorialEvents.CompleteTutorial(
            _tooltip.CurrentTutorial.tutorialId
        );
    }
}