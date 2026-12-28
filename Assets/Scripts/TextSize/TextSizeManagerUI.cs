using UnityEngine;

public class TextSizeManagerUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private OptionSelectorUI _sizeSelector;

    [Header("Localization IDs")]
    [SerializeField] private string _largeLabelID = "text_size_large";
    [SerializeField] private string _mediumLabelID = "text_size_medium";
    [SerializeField] private string _smallLabelID = "text_size_small";

    private LocalizationManager _localizationManager;
    private bool _initialized;

    private void Start()
    {
        if (_sizeSelector == null)
        {
            Debug.LogError(
                "TextSizeManagerUI: Missing selector reference.", this);
            return;
        }

        if (TextSizeManager.Instance == null)
        {
            Debug.LogError(
                "TextSizeManagerUI: Missing TextSizeManager.", this);
            return;
        }

        _initialized = true;

        Subscribe();
        RefreshSizeOptions();
    }

    private void OnEnable()
    {
        if (!_initialized) return;

        Subscribe();
        RefreshSizeOptions();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        _sizeSelector.OnValueChanged.AddListener(OnSizeChanged);

        _localizationManager = LocalizationManager.Instance;

        if (_localizationManager != null)
        {
            _localizationManager.OnLanguageChanged +=
                RefreshSizeOptions;
        }
    }

    private void Unsubscribe()
    {
        if (_sizeSelector != null)
        {
            _sizeSelector.OnValueChanged.RemoveListener(OnSizeChanged);
        }

        if (_localizationManager != null)
        {
            _localizationManager.OnLanguageChanged -=
                RefreshSizeOptions;
        }

        _localizationManager = null;
    }

    private void RefreshSizeOptions()
    {
        if (TextSizeManager.Instance == null) return;

        string[] options =
        {
        GetLocalizedText(_smallLabelID, "Small"),
        GetLocalizedText(_mediumLabelID, "Medium"),
        GetLocalizedText(_largeLabelID, "Large")
    };

        int selectorIndex = 2 - TextSizeManager.Instance.CurrentPreset;

        _sizeSelector.SetOptions(options, selectorIndex);
    }

    private void OnSizeChanged(int index)
    {
        if (TextSizeManager.Instance == null) return;
        if (index < 0 || index > 2) return;

        int preset = 2 - index;

        TextSizeManager.Instance.SetPreset(preset);

        Debug.Log(
            $"Text Size | Selector: {index} | " +
            $"Preset: {TextSizeManager.Instance.CurrentPreset} | " +
            $"Scale: {TextSizeManager.Instance.CurrentScale}"
        );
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