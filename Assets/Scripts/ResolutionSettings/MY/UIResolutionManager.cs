using System.Collections.Generic;
using UnityEngine;

public class UIResolutionsManager : MonoBehaviour
{
    private ScreenSettingsStorage _storage =
        new ScreenSettingsStorage();

    private ScreenSettingsApplier _applier =
        new ScreenSettingsApplier();

    [Header("Selectors")]
    [SerializeField] private OptionSelectorUI _resolutionSelector;
    [SerializeField] private OptionSelectorUI _screenModeSelector;

    [Header("Localization IDs")]
    [SerializeField]
    private string _fullscreenLabelID =
        "screen_mode_fullscreen_text";

    [SerializeField]
    private string _borderlessLabelID =
        "screen_mode_borderless_text";

    [SerializeField]
    private string _windowedLabelID =
        "screen_mode_windowed_text";

    private List<Resolution> _availableResolutions;

    private LocalizationManager _localizationManager;
    private bool _initialized;


    private void Start()
    {
        if (_resolutionSelector == null ||
            _screenModeSelector == null)
        {
            Debug.LogError(
                "UIResolutionsManager: Missing selector references.",
                this
            );

            return;
        }

        _initialized = true;

        Subscribe();
        RefreshResolutionOptions();
        RefreshScreenModeOptions();
    }

    private void OnEnable()
    {
        if (!_initialized) return;

        Subscribe();
        RefreshResolutionOptions();
        RefreshScreenModeOptions();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        _resolutionSelector.OnValueChanged.AddListener(
            OnResolutionChanged);

        _screenModeSelector.OnValueChanged.AddListener(
            OnFullscreenChanged);

        _localizationManager = LocalizationManager.Instance;

        if (_localizationManager != null)
        {
            _localizationManager.OnLanguageChanged +=
                RefreshScreenModeOptions;
        }
    }

    private void Unsubscribe()
    {
        if (_resolutionSelector != null)
        {
            _resolutionSelector.OnValueChanged.RemoveListener(
                OnResolutionChanged);
        }

        if (_screenModeSelector != null)
        {
            _screenModeSelector.OnValueChanged.RemoveListener(
                OnFullscreenChanged);
        }

        if (_localizationManager != null)
        {
            _localizationManager.OnLanguageChanged -=
                RefreshScreenModeOptions;
        }

        _localizationManager = null;
    }

    private void RefreshResolutionOptions()
    {
        ObtainResolutions provider = new ObtainResolutions();

        _availableResolutions = provider.SetupResolutions();

        _availableResolutions.Sort((a, b) =>
        {
            int widthComparison = a.width.CompareTo(b.width);

            return widthComparison != 0
                ? widthComparison
                : a.height.CompareTo(b.height);
        });

        string[] options =
            new string[_availableResolutions.Count];

        for (int i = 0; i < _availableResolutions.Count; i++)
        {
            Resolution r = _availableResolutions[i];

            options[i] = $"{r.width} x {r.height}";
        }

        int currentIndex = FindResolutionIndex(
            _storage.LoadWidth(),
            _storage.LoadHeight()
        );

        _resolutionSelector.SetOptions(
            options,
            currentIndex
        );
    }

    private int FindResolutionIndex(int width, int height)
    {
        for (int i = 0; i < _availableResolutions.Count; i++)
        {
            Resolution r = _availableResolutions[i];

            if (r.width == width && r.height == height)
                return i;
        }

        for (int i = 0; i < _availableResolutions.Count; i++)
        {
            Resolution r = _availableResolutions[i];

            if (r.width == Screen.width &&
                r.height == Screen.height)
                return i;
        }

        return Mathf.Max(0, _availableResolutions.Count - 1);
    }

    private void OnResolutionChanged(int index)
    {
        if (_availableResolutions == null ||
            index < 0 ||
            index >= _availableResolutions.Count)
            return;

        Resolution resolution = _availableResolutions[index];

        _storage.SaveWidthScreen(resolution.width);
        _storage.SaveHeightScreen(resolution.height);

        _applier.Apply(
            resolution.width,
            resolution.height,
            IndexToScreenMode(
                ScreenModeToIndex(_storage.LoadScreenMode()))
        );
    }

    private void RefreshScreenModeOptions()
    {
        string[] options =
        {
            GetLocalizedText(_fullscreenLabelID, "Fullscreen"),
            GetLocalizedText(_borderlessLabelID, "Borderless"),
            GetLocalizedText(_windowedLabelID, "Windowed")
        };

        int currentIndex =
            ScreenModeToIndex(_storage.LoadScreenMode());

        _screenModeSelector.SetOptions(options, currentIndex);
    }

    private int ScreenModeToIndex(FullScreenMode mode)
    {
        switch (mode)
        {
            case FullScreenMode.ExclusiveFullScreen:
                return 0;

            case FullScreenMode.FullScreenWindow:
                return 1;

            case FullScreenMode.Windowed:
                return 2;

            default:
                return 1;
        }
    }

    private FullScreenMode IndexToScreenMode(int index)
    {
        switch (index)
        {
            case 0:
                return FullScreenMode.ExclusiveFullScreen;

            case 1:
                return FullScreenMode.FullScreenWindow;

            case 2:
                return FullScreenMode.Windowed;

            default:
                return FullScreenMode.FullScreenWindow;
        }
    }

    private void OnFullscreenChanged(int index)
    {
        if (index < 0 || index > 2) return;

        FullScreenMode mode = IndexToScreenMode(index);

        int width = _storage.LoadWidth();
        int height = _storage.LoadHeight();

        int resolutionIndex = _resolutionSelector.CurrentIndex;

        if (_availableResolutions != null &&
            resolutionIndex >= 0 &&
            resolutionIndex < _availableResolutions.Count)
        {
            Resolution r = _availableResolutions[resolutionIndex];

            width = r.width;
            height = r.height;

            if (width != _storage.LoadWidth())
                _storage.SaveWidthScreen(width);

            if (height != _storage.LoadHeight())
                _storage.SaveHeightScreen(height);
        }

        _storage.SaveScreenMode(mode);

        _applier.Apply(width, height, mode);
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