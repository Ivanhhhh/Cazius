using UnityEngine;
using UnityEngine.Audio;

public class VolumeSliders : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioMixer _audioMixer;

    [Header("Selectors")]
    [SerializeField] private SegmentedSelectorUI _masterSelector;
    [SerializeField] private SegmentedSelectorUI _musicSelector;
    [SerializeField] private SegmentedSelectorUI _sfxSelector;

    [Header("Volume Settings")]
    [SerializeField, Range(0f, 1f)]
    private float _defaultVolume = 0.75f;

    private const string MasterKey = "MasterVolume";
    private const string MusicKey = "MusicVolume";
    private const string SFXKey = "SFXVolume";

    private bool _initialized;

    private void Start()
    {
        if (_audioMixer == null)
        {
            Debug.LogError(
                "VolumeSliders: Missing AudioMixer reference.", this);
            return;
        }

        SetMasterVolume(
            PlayerPrefs.GetFloat(MasterKey, _defaultVolume));

        SetMusicVolume(
            PlayerPrefs.GetFloat(MusicKey, _defaultVolume));

        SetSFXVolume(
            PlayerPrefs.GetFloat(SFXKey, _defaultVolume));

        _initialized = true;

        RefreshSelectors();
        Subscribe();
    }

    private void OnEnable()
    {
        if (!_initialized) return;

        RefreshSelectors();
        Subscribe();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void RefreshSelectors()
    {
        if (_masterSelector != null)
        {
            _masterSelector.SetRange(
                0f, 1f,
                PlayerPrefs.GetFloat(MasterKey, _defaultVolume));
        }

        if (_musicSelector != null)
        {
            _musicSelector.SetRange(
                0f, 1f,
                PlayerPrefs.GetFloat(MusicKey, _defaultVolume));
        }

        if (_sfxSelector != null)
        {
            _sfxSelector.SetRange(
                0f, 1f,
                PlayerPrefs.GetFloat(SFXKey, _defaultVolume));
        }
    }

    private void Subscribe()
    {
        if (_masterSelector != null)
        {
            _masterSelector.OnValueChanged.AddListener(
                SetMasterVolume);
        }

        if (_musicSelector != null)
        {
            _musicSelector.OnValueChanged.AddListener(
                SetMusicVolume);
        }

        if (_sfxSelector != null)
        {
            _sfxSelector.OnValueChanged.AddListener(
                SetSFXVolume);
        }
    }

    private void Unsubscribe()
    {
        if (_masterSelector != null)
        {
            _masterSelector.OnValueChanged.RemoveListener(
                SetMasterVolume);
        }

        if (_musicSelector != null)
        {
            _musicSelector.OnValueChanged.RemoveListener(
                SetMusicVolume);
        }

        if (_sfxSelector != null)
        {
            _sfxSelector.OnValueChanged.RemoveListener(
                SetSFXVolume);
        }
    }

    public void SetMasterVolume(float value)
    {
        value = Mathf.Clamp01(value);

        _audioMixer.SetFloat(
            MasterKey, LinearToDecibel(value));

        PlayerPrefs.SetFloat(MasterKey, value);
    }

    public void SetMusicVolume(float value)
    {
        value = Mathf.Clamp01(value);

        _audioMixer.SetFloat(
            MusicKey, LinearToDecibel(value));

        PlayerPrefs.SetFloat(MusicKey, value);
    }

    public void SetSFXVolume(float value)
    {
        value = Mathf.Clamp01(value);

        _audioMixer.SetFloat(
            SFXKey, LinearToDecibel(value));

        PlayerPrefs.SetFloat(SFXKey, value);
    }

    private float LinearToDecibel(float linear)
    {
        return linear <= 0.0001f
            ? -80f
            : Mathf.Log10(linear) * 20f;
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