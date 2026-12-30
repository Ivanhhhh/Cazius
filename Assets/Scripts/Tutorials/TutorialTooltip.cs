using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TutorialTooltip : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform _actionsContainer;
    [SerializeField] private TutorialActionSlot _actionSlotPrefab;
    [SerializeField] private CanvasGroup _canvasGroup;

    [Header("Animation Settings")]
    [SerializeField, Min(0f)] private float _fadeInDuration = 0.3f;
    [SerializeField, Min(0f)] private float _fadeOutDuration = 0.4f;

    private readonly List<TutorialActionSlot> _activeSlots = new();

    private bool _acceptsCompletion;
    private bool _completionRequested;

    public TutorialData CurrentTutorial { get; private set; }

    private void Awake()
    {
        _canvasGroup.alpha = 0f;
    }

    public void Configure(TutorialData data)
    {
        if (data == null)
        {
            Debug.LogWarning("TutorialData is null.");
            return;
        }

        ClearSlots();

        CurrentTutorial = data;

        foreach (TutorialActionData actionData in data.actions)
        {
            TutorialActionSlot slot = Instantiate(
                _actionSlotPrefab,
                _actionsContainer
            );

            slot.Configure(
                actionData.localizationId,
                actionData.actionReference,
                actionData.bindingIndex
            );

            _activeSlots.Add(slot);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(
            (RectTransform)transform
        );
    }

    private void ClearSlots()
    {
        foreach (TutorialActionSlot slot in _activeSlots)
        {
            slot.gameObject.SetActive(false);
            Destroy(slot.gameObject);
        }

        _activeSlots.Clear();
    }

    public IEnumerator PlayTutorial(TutorialData data)
    {
        if (data == null)
            yield break;

        _canvasGroup.alpha = 0f;

        _completionRequested = false;

        bool isActionBased =
            data.tutorialType == TutorialType.ActionBased;

        _acceptsCompletion = isActionBased;

        Configure(data);

        yield return FadeIn();

        if (isActionBased)
        {
            yield return new WaitUntil(() => _completionRequested);
        }
        else
        {
            yield return new WaitForSeconds(data.duration);
        }

        _acceptsCompletion = false;

        yield return FadeOut();

        ResetTooltip();
    }

    public void CompleteActionTutorial(string tutorialId)
    {
        if (!_acceptsCompletion)
            return;

        if (CurrentTutorial == null)
            return;

        if (CurrentTutorial.tutorialId != tutorialId)
            return;

        _completionRequested = true;
    }

    public void ResetTooltip()
    {
        _canvasGroup.alpha = 0f;

        _acceptsCompletion = false;
        _completionRequested = false;

        ClearSlots();

        CurrentTutorial = null;
    }

    public IEnumerator FadeIn()
    {
        yield return FadeTo(1f, _fadeInDuration);
    }

    public IEnumerator FadeOut()
    {
        yield return FadeTo(0f, _fadeOutDuration);
    }

    private IEnumerator FadeTo(float targetAlpha, float duration)
    {
        float startAlpha = _canvasGroup.alpha;

        if (duration <= 0f)
        {
            _canvasGroup.alpha = targetAlpha;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            _canvasGroup.alpha = Mathf.SmoothStep(
                startAlpha,
                targetAlpha,
                t
            );

            yield return null;
        }

        _canvasGroup.alpha = targetAlpha;
    }
}