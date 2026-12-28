using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class OptionSelectorUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text _valueText;
    [SerializeField] private Button _leftArrow;
    [SerializeField] private Button _rightArrow;

    [Header("Options")]
    [SerializeField] private string[] _options;
    [SerializeField] private int _currentIndex;
    [SerializeField] private bool _loopOptions = false;

    [Header("Events")]
    public UnityEvent<int> OnValueChanged = new UnityEvent<int>();

    public int CurrentIndex => _currentIndex;

    private bool HasOptions =>
        _options != null && _options.Length > 0;

    private void OnEnable()
    {
        RefreshVisuals();
    }

    public void NextOption()
    {
        ChangeOption(1);
    }

    public void PreviousOption()
    {
        ChangeOption(-1);
    }

    private void ChangeOption(int direction)
    {
        if (!HasOptions) return;

        int newIndex = _currentIndex + direction;

        if (_loopOptions)
        {
            newIndex = (newIndex + _options.Length)
                % _options.Length;
        }
        else
        {
            newIndex = Mathf.Clamp(
                newIndex, 0, _options.Length - 1);
        }

        if (newIndex == _currentIndex) return;

        _currentIndex = newIndex;

        RefreshVisuals();

        OnValueChanged.Invoke(_currentIndex);
    }

    public void SetOptions(string[] options, int initialIndex)
    {
        _options = options;

        SetValueWithoutNotify(initialIndex);
    }

    public void SetValueWithoutNotify(int index)
    {
        _currentIndex = HasOptions
            ? Mathf.Clamp(index, 0, _options.Length - 1)
            : 0;

        RefreshVisuals();
    }

    private void RefreshVisuals()
    {
        if (!HasOptions)
        {
            _valueText.text = "";
            _leftArrow.interactable = false;
            _rightArrow.interactable = false;
            return;
        }

        _currentIndex = Mathf.Clamp(
            _currentIndex, 0, _options.Length - 1);

        _valueText.text = _options[_currentIndex];

        _leftArrow.interactable =
            _options.Length > 1 &&
            (_loopOptions || _currentIndex > 0);

        _rightArrow.interactable =
            _options.Length > 1 &&
            (_loopOptions ||
             _currentIndex < _options.Length - 1);
    }
}