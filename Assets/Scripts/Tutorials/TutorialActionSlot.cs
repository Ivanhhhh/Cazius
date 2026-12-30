using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class TutorialActionSlot : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text _actionLabel;
    [SerializeField] private GameObject _keyboardKey;
    [SerializeField] private TMP_Text _keyText;
    [SerializeField] private Image _inputIcon;
    [SerializeField] private TutorialCompositeKeys _compositeKeys;

    [Header("Mouse Sprites")]
    [SerializeField] private Sprite _leftClickSprite;
    [SerializeField] private Sprite _rightClickSprite;
    [SerializeField] private Sprite _middleClickSprite;
    [SerializeField] private Sprite _mouseMovementSprite;
    [SerializeField] private Sprite _mouseScrollSprite;

    [Header("Tutorial Data")]
    [SerializeField] private string _localizationId;
    [SerializeField] private InputActionReference _actionReference;
    [SerializeField, Min(0)] private int _bindingIndex;

    private LocalizationManager _localization;

    private void OnEnable()
    {
        SubscribeToLocalization();

        InputSystem.onActionChange += OnActionChange;

        Refresh();
    }

    private void Start()
    {
        SubscribeToLocalization();
        Refresh();
    }

    private void OnDisable()
    {
        if (_localization != null)
            _localization.OnLanguageChanged -= RefreshLabel;

        _localization = null;

        InputSystem.onActionChange -= OnActionChange;
    }

    private void SubscribeToLocalization()
    {
        if (_localization != null)
            return;

        _localization = LocalizationManager.Instance;

        if (_localization != null)
            _localization.OnLanguageChanged += RefreshLabel;
    }

    public void Configure(
        string localizationId,
        InputActionReference actionReference,
        int bindingIndex = 0)
    {
        _localizationId = localizationId;
        _actionReference = actionReference;
        _bindingIndex = bindingIndex;

        if (isActiveAndEnabled)
            Refresh();
    }

    public void Refresh()
    {
        RefreshLabel();
        RefreshBinding();
    }

    private void RefreshLabel()
    {
        if (_localization == null)
            return;

        _actionLabel.text =
            _localization.GetTranslate(_localizationId);
    }

    private InputAction GetRuntimeAction()
    {
        if (_actionReference == null ||
            _actionReference.action == null ||
            GameInputManager.Instance == null)
        {
            return null;
        }

        return GameInputManager.Instance.Controls.asset.FindAction(
            _actionReference.action.id.ToString()
        );
    }

    private void RefreshBinding()
    {
        InputAction action = GetRuntimeAction();

        if (action == null ||
            _bindingIndex < 0 ||
            _bindingIndex >= action.bindings.Count)
        {
            ShowKeyboardKey("—");
            return;
        }

        if (_compositeKeys != null &&
            action.bindings[_bindingIndex].isComposite &&
            _compositeKeys.TryDisplay(action, _bindingIndex))
        {
            ShowCompositeKeys();
            return;
        }

        string displayName = action.GetBindingDisplayString(
            _bindingIndex,
            out string deviceLayoutName,
            out string controlPath
        );

        Sprite inputSprite = GetInputSprite(
            deviceLayoutName,
            controlPath
        );

        if (inputSprite != null)
        {
            ShowInputIcon(inputSprite);
        }
        else
        {
            ShowKeyboardKey(
                string.IsNullOrEmpty(displayName)
                    ? "—"
                    : displayName.ToUpperInvariant()
            );
        }
    }

    private Sprite GetInputSprite(string deviceLayoutName, string controlPath)
    {
        if (deviceLayoutName != "Mouse")
            return null;

        switch (controlPath)
        {
            case "leftButton":
                return _leftClickSprite;

            case "rightButton":
                return _rightClickSprite;

            case "middleButton":
                return _middleClickSprite;

            case "delta":
                return _mouseMovementSprite;

            case "scroll":
            case "scroll/y":
                return _mouseScrollSprite;

            default:
                return null;
        }
    }

    private void ShowKeyboardKey(string key)
    {
        if (_compositeKeys != null)
            _compositeKeys.gameObject.SetActive(false);

        _inputIcon.gameObject.SetActive(false);

        _keyText.text = key;
        _keyboardKey.SetActive(true);
    }

    private void ShowInputIcon(Sprite sprite)
    {
        if (_compositeKeys != null)
            _compositeKeys.gameObject.SetActive(false);

        _keyboardKey.SetActive(false);

        _inputIcon.sprite = sprite;
        _inputIcon.gameObject.SetActive(true);
    }

    private void OnActionChange(object changedObject, InputActionChange change)
    {
        if (change == InputActionChange.BoundControlsChanged)
        {
            RefreshBinding();
        }
    }

    private void ShowCompositeKeys()
    {
        _keyboardKey.SetActive(false);
        _inputIcon.gameObject.SetActive(false);

        _compositeKeys.gameObject.SetActive(true);
    }
}