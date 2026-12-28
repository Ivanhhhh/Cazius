using UnityEngine;

public class UILanguageSelector : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private OptionSelectorUI _languageSelector;

    [Header("Localization IDs")]
    [SerializeField] private string _englishLabelID = "English BTN";
    [SerializeField] private string _spanishLabelID = "Spanish BTN";

    private LocalizationManager _localizationManager;
    private bool _initialized;

    private readonly SystemLanguage[] _languages =
    {
        SystemLanguage.English,
        SystemLanguage.Spanish
    };

    private void Start()
    {
        if (_languageSelector == null)
        {
            Debug.LogError(
                "UILanguageSelector: Missing selector reference.",
                this
            );
            return;
        }

        _initialized = true;

        Subscribe();
        RefreshLanguageOptions();
    }

    private void OnEnable()
    {
        if (!_initialized) return;

        Subscribe();
        RefreshLanguageOptions();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        _languageSelector.OnValueChanged.AddListener(
            OnLanguageChanged);

        _localizationManager = LocalizationManager.Instance;

        if (_localizationManager != null)
        {
            _localizationManager.OnLanguageChanged +=
                RefreshLanguageOptions;
        }
    }

    private void Unsubscribe()
    {
        if (_languageSelector != null)
        {
            _languageSelector.OnValueChanged.RemoveListener(
                OnLanguageChanged);
        }

        if (_localizationManager != null)
        {
            _localizationManager.OnLanguageChanged -=
                RefreshLanguageOptions;
        }

        _localizationManager = null;
    }

    private void RefreshLanguageOptions()
    {
        string[] options =
        {
            GetLocalizedText(_englishLabelID, "English"),
            GetLocalizedText(_spanishLabelID, "Spanish")
        };

        int currentIndex = 0;

        if (LocalizationManager.Instance != null)
        {
            currentIndex = System.Array.IndexOf(
                _languages,
                LocalizationManager.Instance.CurrentLanguage
            );
        }

        _languageSelector.SetOptions(
            options,
            Mathf.Max(0, currentIndex)
        );
    }

    private void OnLanguageChanged(int index)
    {
        if (index < 0 || index >= _languages.Length)
            return;

        if (LocalizationManager.Instance == null)
            return;

        LocalizationManager.Instance.ChangeLanguage(
            _languages[index]);

        Debug.Log($"Language switched to: {_languages[index]}");
    }

    private string GetLocalizedText(string id, string fallback)
    {
        if (LocalizationManager.Instance == null)
            return fallback;

        string translated =
            LocalizationManager.Instance.GetTranslate(id);

        if (string.IsNullOrEmpty(translated) ||
            translated.StartsWith("[Missing ID") ||
            translated.StartsWith("[No Lang"))
        {
            return fallback;
        }

        return translated;
    }
}