using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextSizeManagerUI : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown _sizeDropdown;

    [Header("Localization IDs")]
    [SerializeField] private string _largeLabelID = "text_size_large";
    [SerializeField] private string _mediumLabelID = "text_size_medium";
    [SerializeField] private string _smallLabelID = "text_size_small";

    private void Start()
    {
        if (_sizeDropdown == null)
        {
            Debug.LogError("TextSizeManagerUI: assign _sizeDropdown in the Inspector.", this);
            return;
        }
        if (TextSizeManager.Instance == null)
        {
            Debug.LogError("TextSizeManagerUI: no TextSizeManager in scene.", this);
            return;
        }

        RefreshSizeDropdown();

        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged += RefreshSizeDropdown;
    }

    private void OnDestroy()
    {
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged -= RefreshSizeDropdown;

        if (_sizeDropdown != null)
            _sizeDropdown.onValueChanged.RemoveListener(OnSizeChanged);
    }

    private void RefreshSizeDropdown()
    {
        int preset = TextSizeManager.Instance.CurrentPreset;
        string[] labels = GetDropdownLabels();

        _sizeDropdown.ClearOptions();
        _sizeDropdown.AddOptions(new List<string>(labels));
        _sizeDropdown.SetValueWithoutNotify(preset);
        _sizeDropdown.RefreshShownValue();

        _sizeDropdown.onValueChanged.RemoveListener(OnSizeChanged);
        _sizeDropdown.onValueChanged.AddListener(OnSizeChanged);
    }

    private string[] GetDropdownLabels()
    {
        if (LocalizationManager.Instance != null)
        {
            return new[]
            {
                LocalizationManager.Instance.GetTranslate(_largeLabelID),
                LocalizationManager.Instance.GetTranslate(_mediumLabelID),
                LocalizationManager.Instance.GetTranslate(_smallLabelID)
            };
        }
        return new[] { "Large", "Medium", "Small" };
    }

    private void OnSizeChanged(int index) => TextSizeManager.Instance.SetPreset(index);
}