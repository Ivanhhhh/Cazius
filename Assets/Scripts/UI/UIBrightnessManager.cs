using UnityEngine;

public class UIBrightnessManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SegmentedSelectorUI _brightnessSelector;

    [Header("Brightness Settings")]
    [SerializeField] private float _minBrightness = -0.5f;
    [SerializeField] private float _maxBrightness = 0.5f;

    private const string BrightnessPrefKey = "BrightnessOffset";
    private const float DefaultBrightness = 0f;

    private static readonly int BrightnessID =
        Shader.PropertyToID("_BrightnessOffset");

    private void Awake()
    {
        float brightness = PlayerPrefs.GetFloat(
            BrightnessPrefKey, DefaultBrightness);

        brightness = Mathf.Clamp(
            brightness, _minBrightness, _maxBrightness);

        ApplyBrightness(brightness);
    }

    private void OnEnable()
    {
        if (_brightnessSelector == null) return;

        _brightnessSelector.SetRange(
            _minBrightness,
            _maxBrightness,
            GetBrightness()
        );

        _brightnessSelector.OnValueChanged.AddListener(
            SetBrightness);
    }

    private void OnDisable()
    {
        if (_brightnessSelector != null)
        {
            _brightnessSelector.OnValueChanged.RemoveListener(
                SetBrightness);
        }
    }

    public void SetBrightness(float brightness)
    {
        brightness = Mathf.Clamp(
            brightness, _minBrightness, _maxBrightness);

        ApplyBrightness(brightness);

        PlayerPrefs.SetFloat(
            BrightnessPrefKey, brightness);
    }

    private void ApplyBrightness(float brightness)
    {
        Shader.SetGlobalFloat(BrightnessID, brightness);
    }

    public float GetBrightness()
    {
        return Shader.GetGlobalFloat(BrightnessID);
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            PlayerPrefs.Save();
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}