using UnityEngine;

[CreateAssetMenu(
    fileName = "TutorialModal_",
    menuName = "Tutorials/Modal",
    order = 1
)]
public class TutorialModalData : ScriptableObject
{
    [Header("General Settings")]
    public string tutorialId;

    public bool showOnce = true;

    [Header("Localization")]
    public string titleLocalizationId;

    public string descriptionLocalizationId;

    [Header("Timing")]
    [Min(0f)]
    public float closeDelay = 2f;
}