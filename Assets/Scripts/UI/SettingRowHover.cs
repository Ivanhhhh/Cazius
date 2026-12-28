using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class SettingRowHover : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    [Header("Highlight")]
    [SerializeField] private CanvasGroup _highlight;
    [SerializeField] private float _fadeDuration = 0.12f;

    [Header("Text Brighten")]
    [SerializeField] private TMP_Text[] _texts;
    [SerializeField, Range(0f, 1f)]
    private float _brightenAmount = 0.4f;

    [Header("SFX")]
    [SerializeField] private bool _enableHoverSFX = true;

    private Color[] _baseColors;
    private Color[] _brightenedColors;

    private float _targetAlpha;

    private void Awake()
    {
        _baseColors = new Color[_texts.Length];
        _brightenedColors = new Color[_texts.Length];

        for (int i = 0; i < _texts.Length; i++)
        {
            if (_texts[i] == null) continue;

            Color c = _texts[i].color;

            _baseColors[i] = c;

            _brightenedColors[i] = new Color(
                Mathf.Min(c.r + _brightenAmount, 1f),
                Mathf.Min(c.g + _brightenAmount, 1f),
                Mathf.Min(c.b + _brightenAmount, 1f),
                c.a
            );
        }
    }

    private void OnEnable()
    {
        _targetAlpha = 0f;
        _highlight.alpha = 0f;

        UpdateTextColors(0f);
    }

    private void Update()
    {
        if (_highlight.alpha == _targetAlpha) return;

        _highlight.alpha = Mathf.MoveTowards(
            _highlight.alpha,
            _targetAlpha,
            Time.unscaledDeltaTime /
            Mathf.Max(_fadeDuration, 0.001f)
        );

        UpdateTextColors(_highlight.alpha);
    }

    private void UpdateTextColors(float alpha)
    {
        for (int i = 0; i < _texts.Length; i++)
        {
            if (_texts[i] == null) continue;

            _texts[i].color = Color.Lerp(
                _baseColors[i],
                _brightenedColors[i],
                alpha
            );
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_targetAlpha == 1f) return;

        _targetAlpha = 1f;

        if (_enableHoverSFX && SFXManager.Instance != null)
        {
            SFXManager.Instance.PlaySFX(
                SFXManager.SFXCategoryType.HoverButton
            );
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _targetAlpha = 0f;
    }
}