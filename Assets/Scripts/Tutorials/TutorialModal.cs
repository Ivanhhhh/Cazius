using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialModal : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private CanvasGroup _modalCanvasGroup;
    [SerializeField] private TMP_Text _title;
    [SerializeField] private TMP_Text _description;

    [Header("Close Button")]
    [SerializeField] private Button _closeButton;
    [SerializeField] private CanvasGroup _closeCanvasGroup;

    [Header("Animation Settings")]
    [SerializeField, Min(0f)] private float _fadeInDuration = 0.3f;
    [SerializeField, Min(0f)] private float _fadeOutDuration = 0.3f;
    [SerializeField, Min(0f)] private float _closeFadeDuration = 0.25f;

    [Header("Testing")]
    [SerializeField] private TutorialModalData _testTutorial;

    private LocalizationManager _localization;
    private PauseManager _pauseManager;

    private bool _canClose;
    private bool _closeRequested;

    private CursorLockMode _previousCursorLockMode;
    private bool _previousCursorVisibility;

    public bool IsPlaying { get; private set; }
    public TutorialModalData CurrentTutorial { get; private set; }

    private void Awake()
    {
        ResetModal();
    }

    private void OnEnable()
    {
        _closeButton.onClick.AddListener(RequestClose);
        SubscribeToLocalization();
    }

    private void Start()
    {
        SubscribeToLocalization();
        RefreshLocalization();
    }

    private void OnDisable()
    {
        _closeButton.onClick.RemoveListener(RequestClose);

        if (_localization != null)
            _localization.OnLanguageChanged -= RefreshLocalization;

        _localization = null;

        StopAllCoroutines();
        ResetModal();
    }

    private void SubscribeToLocalization()
    {
        if (_localization != null)
            return;

        _localization = LocalizationManager.Instance;

        if (_localization != null)
            _localization.OnLanguageChanged += RefreshLocalization;
    }

    private void RefreshLocalization()
    {
        if (_localization == null)
            return;

        if (CurrentTutorial == null)
            return;

        _title.text = _localization.GetTranslate(CurrentTutorial.titleLocalizationId);
        _description.text = _localization.GetTranslate(CurrentTutorial.descriptionLocalizationId);
    }

    public void Configure(TutorialModalData data)
    {
        CurrentTutorial = data;

        SubscribeToLocalization();
        RefreshLocalization();
    }

    public IEnumerator PlayTutorial(TutorialModalData data)
    {
        if (data == null || IsPlaying)
            yield break;

        if (PauseManager.Instance == null)
        {
            Debug.LogWarning("PauseManager instance not found.");
            yield break;
        }

        ResetModal();

        IsPlaying = true;

        Configure(data);

        _modalCanvasGroup.blocksRaycasts = true;
        _modalCanvasGroup.interactable = true;

        _previousCursorLockMode = Cursor.lockState;
        _previousCursorVisibility = Cursor.visible;

        _pauseManager = PauseManager.Instance;
        _pauseManager.AcquirePause(this);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        yield return FadeCanvasGroup(_modalCanvasGroup, 1f, _fadeInDuration);

        yield return new WaitForSecondsRealtime(data.closeDelay);

        yield return FadeCanvasGroup(_closeCanvasGroup, 1f, _closeFadeDuration);

        _canClose = true;

        _closeCanvasGroup.interactable = true;
        _closeCanvasGroup.blocksRaycasts = true;
        _closeButton.interactable = true;

        yield return new WaitUntil(() => _closeRequested);

        _canClose = false;

        _closeButton.interactable = false;
        _closeCanvasGroup.interactable = false;
        _closeCanvasGroup.blocksRaycasts = false;

        yield return FadeCanvasGroup(_modalCanvasGroup, 0f, _fadeOutDuration);

        ResetModal();
    }

    public void RequestClose()
    {
        if (!IsPlaying || !_canClose)
            return;

        _closeRequested = true;
        _canClose = false;
        _closeButton.interactable = false;
    }

    private IEnumerator FadeCanvasGroup(CanvasGroup canvasGroup, float targetAlpha, float duration)
    {
        float startAlpha = canvasGroup.alpha;

        if (duration <= 0f)
        {
            canvasGroup.alpha = targetAlpha;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            canvasGroup.alpha = Mathf.SmoothStep(startAlpha, targetAlpha, t);

            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
    }

    public void ResetModal()
    {
        _modalCanvasGroup.alpha = 0f;
        _modalCanvasGroup.interactable = false;
        _modalCanvasGroup.blocksRaycasts = false;

        _closeCanvasGroup.alpha = 0f;
        _closeCanvasGroup.interactable = false;
        _closeCanvasGroup.blocksRaycasts = false;

        _closeButton.interactable = false;

        _canClose = false;
        _closeRequested = false;

        IsPlaying = false;
        CurrentTutorial = null;

        PauseManager pauseManager = _pauseManager;
        _pauseManager = null;

        if (pauseManager != null)
        {
            Cursor.lockState = _previousCursorLockMode;
            Cursor.visible = _previousCursorVisibility;

            pauseManager.ReleasePause(this);
        }
    }

    [ContextMenu("Test Modal Tutorial")]
    private void TestModalTutorial()
    {
        if (!Application.isPlaying || IsPlaying)
            return;

        StartCoroutine(PlayTutorial(_testTutorial));
    }
}