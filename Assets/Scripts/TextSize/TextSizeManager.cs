using UnityEngine;

public class TextSizeManager : MonoBehaviour
{
    public static TextSizeManager Instance { get; private set; }

    public event System.Action<float> OnTextSizeChanged;
    public event System.Action<int> OnPresetChanged;

    [Header("Scaling Mode")]
    [Tooltip("Automatic: single percentage. Medium = original − %, Small = original − 2×%.\n" +
             "Manual: separate percentages for Medium and Small.")]
    [SerializeField] private bool _automaticMode = true;

    [Header("Automatic Mode (single % subtracted from original)")]
    [Range(0f, 40f)][SerializeField] private float _automaticReductionPercent = 10f;

    [Header("Manual Mode (separate % per preset)")]
    [Range(0f, 40f)][SerializeField] private float _manualMediumReductionPercent = 10f;
    [Range(0f, 40f)][SerializeField] private float _manualSmallReductionPercent = 20f;

    public const int PresetCount = 3; // 0 = Large, 1 = Medium, 2 = Small

    private const string PrefsKey = "TextSize_Preset";

    public float CurrentScale { get; private set; } = 1f;
    public int CurrentPreset { get; private set; } = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        CurrentPreset = Mathf.Clamp(PlayerPrefs.GetInt(PrefsKey, 0), 0, PresetCount - 1);
        CurrentScale = GetScaleForPreset(CurrentPreset);
    }

    public float GetScaleForPreset(int preset)
    {
        if (preset <= 0) return 1f; // Large = original

        float percent;
        if (_automaticMode)
            percent = preset == 1 ? _automaticReductionPercent : _automaticReductionPercent * 2f;
        else
            percent = preset == 1 ? _manualMediumReductionPercent : _manualSmallReductionPercent;

        return 1f - (percent / 100f);
    }

    public void SetPreset(int preset)
    {
        preset = Mathf.Clamp(preset, 0, PresetCount - 1);
        if (preset == CurrentPreset) return;

        CurrentPreset = preset;
        CurrentScale = GetScaleForPreset(preset);

        PlayerPrefs.SetInt(PrefsKey, preset);
        PlayerPrefs.Save();

        OnPresetChanged?.Invoke(preset);
        OnTextSizeChanged?.Invoke(CurrentScale);
    }
}
