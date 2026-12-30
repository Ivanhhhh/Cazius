using System;
using UnityEngine;
using UnityEngine.InputSystem;

[Serializable]
public class TutorialActionData
{
    public string localizationId;

    public InputActionReference actionReference;

    [Min(0)]
    public int bindingIndex = 0;
}