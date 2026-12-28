using System;
using UnityEngine;

[DefaultExecutionOrder(-50)]
public class UISensitivityManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SegmentedSelectorUI _sensSelector;

    [Header("Sensitivity Settings")]
    [SerializeField] private float _minSensitivity = 0.1f;
    [SerializeField] private float _maxSensitivity = 2f;

    private const string SensPrefKey = "SensitivityMultiplier";
    private const float DefaultSensitivity = 1f;

    public static event Action<float> OnSensitivityChanged;

    private bool _initialized;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.sensitivityManager = this;
        }
        else
        {
            Debug.LogWarning(
                "UISensitivityManager: GameManager not found.", this);
        }

        _initialized = true;

        RefreshSelector();
        Subscribe();
    }

    private void OnEnable()
    {
        if (!_initialized) return;

        RefreshSelector();
        Subscribe();
    }

    private void OnDisable()
    {
        if (_sensSelector != null)
        {
            _sensSelector.OnValueChanged.RemoveListener(
                SetSensitivityMult);
        }
    }

    private void Subscribe()
    {
        if (_sensSelector == null)
        {
            Debug.LogWarning(
                "UISensitivityManager: Missing selector reference.", this);

            return;
        }

        _sensSelector.OnValueChanged.RemoveListener(
            SetSensitivityMult);

        _sensSelector.OnValueChanged.AddListener(
            SetSensitivityMult);
    }

    private void RefreshSelector()
    {
        if (_sensSelector == null) return;

        _sensSelector.SetRange(
            _minSensitivity,
            _maxSensitivity,
            GetSensitivityMult()
        );
    }

    public static float GetSensitivityMult()
    {
        return PlayerPrefs.GetFloat(
            SensPrefKey, DefaultSensitivity);
    }

    public void SetSensitivityMult(float mult)
    {
        mult = Mathf.Clamp(
            mult, _minSensitivity, _maxSensitivity);

        PlayerPrefs.SetFloat(SensPrefKey, mult);

        OnSensitivityChanged?.Invoke(mult);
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