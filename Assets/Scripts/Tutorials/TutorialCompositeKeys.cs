using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialCompositeKeys : MonoBehaviour
{
    [Header("Directional Keys")]
    [SerializeField] private TMP_Text _upKey;
    [SerializeField] private TMP_Text _downKey;
    [SerializeField] private TMP_Text _leftKey;
    [SerializeField] private TMP_Text _rightKey;

    public bool TryDisplay(InputAction action, int compositeIndex)
    {
        if (action == null ||
            compositeIndex < 0 ||
            compositeIndex >= action.bindings.Count)
        {
            return false;
        }

        if (!action.bindings[compositeIndex].isComposite)
            return false;

        string up = null;
        string down = null;
        string left = null;
        string right = null;

        for (int i = compositeIndex + 1;
             i < action.bindings.Count;
             i++)
        {
            InputBinding binding = action.bindings[i];

            if (!binding.isPartOfComposite)
                break;

            string keyName = action.GetBindingDisplayString(i);

            keyName = string.IsNullOrEmpty(keyName)
                ? "—"
                : keyName.ToUpperInvariant();

            switch (binding.name.ToLowerInvariant())
            {
                case "up":
                    up ??= keyName;
                    break;

                case "down":
                    down ??= keyName;
                    break;

                case "left":
                    left ??= keyName;
                    break;

                case "right":
                    right ??= keyName;
                    break;
            }
        }

        if (up == null || down == null ||
            left == null || right == null)
        {
            return false;
        }

        _upKey.text = up;
        _downKey.text = down;
        _leftKey.text = left;
        _rightKey.text = right;

        return true;
    }
}