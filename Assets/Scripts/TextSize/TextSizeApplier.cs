using TMPro;
using UnityEngine;

public class TextSizeApplier : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;

    private float _originalSize;
    private bool _captured;
    private bool _subscribed;

    private void Awake()
    {
        if (_text == null) _text = GetComponent<TMP_Text>();
        CaptureOriginal();
    }

    private void OnEnable()
    {
        CaptureOriginal();
        Subscribe();

        if (TextSizeManager.Instance != null)
            ApplyScale(TextSizeManager.Instance.CurrentScale);
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void CaptureOriginal()
    {
        if (_captured || _text == null) return;
        _originalSize = _text.fontSize;
        _captured = true;
    }

    private void Subscribe()
    {
        if (_subscribed || TextSizeManager.Instance == null) return;
        TextSizeManager.Instance.OnTextSizeChanged += ApplyScale;
        _subscribed = true;
    }

    private void Unsubscribe()
    {
        if (!_subscribed || TextSizeManager.Instance == null) return;
        TextSizeManager.Instance.OnTextSizeChanged -= ApplyScale;
        _subscribed = false;
    }

    public void ApplyScale(float scale)
    {
        if (_text == null) return;
        if (!_captured) CaptureOriginal();
        _text.fontSize = _originalSize * scale;
    }
}
