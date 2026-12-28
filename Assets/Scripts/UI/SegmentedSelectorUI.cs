using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class SegmentedSelectorUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image[] _segments;
    [SerializeField] private Button _leftArrow;
    [SerializeField] private Button _rightArrow;

    [Header("Value Settings")]
    [SerializeField] private float _minValue = 0f;
    [SerializeField] private float _maxValue = 1f;
    [SerializeField] private int _currentStep = 5;

    [Header("Visual Settings")]
    [SerializeField] private Color _activeColor;
    [SerializeField] private Color _inactiveColor;

    [Header("Events")]
    public UnityEvent<float> OnValueChanged =
        new UnityEvent<float>();

    public int StepCount =>
        _segments != null ? _segments.Length : 0;

    public int CurrentStep => _currentStep;

    public float NormalizedValue =>
        StepCount > 0
            ? (float)_currentStep / StepCount
            : 0f;

    public float CurrentValue =>
        Mathf.Lerp(_minValue, _maxValue, NormalizedValue);

    private void OnEnable()
    {
        RefreshVisuals();
    }

    public void IncreaseValue()
    {
        ChangeStep(1);
    }

    public void DecreaseValue()
    {
        ChangeStep(-1);
    }

    private void ChangeStep(int direction)
    {
        int newStep = Mathf.Clamp(
            _currentStep + direction, 0, StepCount);

        if (newStep == _currentStep) return;

        _currentStep = newStep;

        RefreshVisuals();

        OnValueChanged.Invoke(CurrentValue);
    }

    public void SetValueWithoutNotify(float value)
    {
        float normalized = Mathf.InverseLerp(
            _minValue, _maxValue, value);

        _currentStep = Mathf.RoundToInt(
            normalized * StepCount);

        RefreshVisuals();
    }

    public void SetRange(
        float minValue,
        float maxValue,
        float initialValue)
    {
        if (maxValue <= minValue)
        {
            Debug.LogWarning(
                "SegmentedSelectorUI: Invalid value range.",
                this);

            return;
        }

        _minValue = minValue;
        _maxValue = maxValue;

        SetValueWithoutNotify(initialValue);
    }

    private void RefreshVisuals()
    {
        _currentStep = Mathf.Clamp(
            _currentStep, 0, StepCount);

        for (int i = 0; i < StepCount; i++)
        {
            if (_segments[i] == null) continue;

            _segments[i].color = i < _currentStep
                ? _activeColor
                : _inactiveColor;
        }

        _leftArrow.interactable = _currentStep > 0;
        _rightArrow.interactable = _currentStep < StepCount;
    }
}