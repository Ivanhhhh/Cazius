using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "Tutorial_",
    menuName = "Tutorials/Tooltip",
    order = 0
)]
public class TutorialData : ScriptableObject
{
    [Header("General Settings")]
    public string tutorialId;

    public TutorialType tutorialType;

    public bool showOnce = true;

    [Header("Timing")]
    [Min(0.1f)]
    public float duration = 5f;

    [Header("Actions")]
    public List<TutorialActionData> actions = new();
}

public enum TutorialType
{
    Timed,
    ActionBased
}