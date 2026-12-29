using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
public class ArrowButtonFeedback : MonoBehaviour,
    IPointerDownHandler
{
    [Header("Scale")]
    [SerializeField] private float _clickScale = 0.8f;
    [SerializeField] private float _scaleSpeed = 15f;

    [Header("SFX")]
    [SerializeField] private bool _enableClickSFX = true;

    private Vector3 _baseScale;
    private Button _button;

    private void Awake()
    {
        _baseScale = transform.localScale;
        _button = GetComponent<Button>();
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            _baseScale,
            Time.unscaledDeltaTime * _scaleSpeed
        );
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!_button.IsInteractable()) return;

        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        transform.localScale = _baseScale * _clickScale;

        if (_enableClickSFX && SFXManager.Instance != null)
        {
            SFXManager.Instance.PlaySFX(
                SFXManager.SFXCategoryType.ClickButton
            );
        }
    }

    private void OnDisable()
    {
        transform.localScale = _baseScale;
    }
}