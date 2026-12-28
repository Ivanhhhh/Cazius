using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private OptionSelectorUI _qualitySelector;
    [SerializeField] private SetQuality _qualitySetter;

    [Header("Localization")]
    [SerializeField] private string _qualityKeyPrefix = "quality_level_";

    private IQualitySetter _quality;
    private LocalizationManager _localizationManager;

    private bool _initialized;

    private void Awake()
    {
        _quality = _qualitySetter != null
            ? _qualitySetter
            : GetComponent<IQualitySetter>();
    }

    private void Start()
    {
        if (_qualitySelector == null || _quality == null)
        {
            Debug.LogError(
                "UIManager: Missing quality references.", this);
            return;
        }

        _initialized = true;

        Subscribe();
        RefreshQualityOptions();
    }

    private void OnEnable()
    {
        if (!_initialized) return;

        Subscribe();
        RefreshQualityOptions();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        _qualitySelector.OnValueChanged.RemoveListener(
            _quality.QualitySetter);

        _qualitySelector.OnValueChanged.AddListener(
            _quality.QualitySetter);

        _localizationManager = LocalizationManager.Instance;

        if (_localizationManager != null)
        {
            _localizationManager.OnLanguageChanged -=
                RefreshQualityOptions;

            _localizationManager.OnLanguageChanged +=
                RefreshQualityOptions;
        }
    }

    private void Unsubscribe()
    {
        if (_qualitySelector != null && _quality != null)
        {
            _qualitySelector.OnValueChanged.RemoveListener(
                _quality.QualitySetter);
        }

        if (_localizationManager != null)
        {
            _localizationManager.OnLanguageChanged -=
                RefreshQualityOptions;
        }

        _localizationManager = null;
    }

    public void RefreshQualityOptions()
    {
        if (_qualitySelector == null) return;

        string[] nativeNames = QualitySettings.names;
        string[] options = new string[nativeNames.Length];

        LocalizationManager localization =
            LocalizationManager.Instance;

        for (int i = 0; i < nativeNames.Length; i++)
        {
            string key = _qualityKeyPrefix + i;

            string translated = localization != null
                ? localization.GetTranslate(key)
                : null;

            bool missing =
                string.IsNullOrEmpty(translated) ||
                translated.StartsWith("[Missing ID") ||
                translated.StartsWith("[No Lang");

            options[i] = missing
                ? nativeNames[i]
                : translated;
        }

        _qualitySelector.SetOptions(
            options,
            QualitySettings.GetQualityLevel()
        );
    }
}