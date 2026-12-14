using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIQuestEntry : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _statusText;
    [SerializeField] private GameObject _newQuestMark;

    [Header("Colors")]
    [SerializeField] private Color _defaultColor = Color.white;
    [SerializeField] private Color _completedColor = new Color(1f, 0.84f, 0f);

    [Header("Localization IDs")]
    [SerializeField] private string _notAcceptedLabelID = "status_not_accepted_quest";
    [SerializeField] private string _activeLabelID = "status_active_quest";
    [SerializeField] private string _completedLabelID = "status_completed_quest";

    private string _questID;
    private string _questTitleID;
    private string _questTooltipID;
    private bool _seen = false;

    public void Setup(QuestDefinition quest)
    {
        _questID = quest.questID;
        _questTitleID = quest.questTitle;
        _questTooltipID = quest.questTooltip;

        _seen = false;
        _newQuestMark.SetActive(true);

        Refresh();
    }

    public void Refresh()
    {
        QuestStatus status = QuestManager.Instance.GetStatus(_questID);

        _titleText.text = LocalizationManager.Instance.GetTranslate(_questTitleID);

        bool isCompleted = status == QuestStatus.JustCompleted
                        || status == QuestStatus.Completed;

        string statusKey = status switch
        {
            QuestStatus.NotStarted => _notAcceptedLabelID,
            QuestStatus.Active => _activeLabelID,
            QuestStatus.JustCompleted => _completedLabelID,
            QuestStatus.Completed => _completedLabelID,
            _ => string.Empty
        };

        _statusText.text = string.IsNullOrEmpty(statusKey)
            ? string.Empty
            : LocalizationManager.Instance.GetTranslate(statusKey);

        _statusText.color = isCompleted ? _completedColor : _defaultColor;
        _newQuestMark.SetActive(!_seen);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!_seen)
        {
            _seen = true;
            _newQuestMark.SetActive(false);
        }

        string tooltipText = LocalizationManager.Instance.GetTranslate(_questTooltipID);
        UITooltip.Instance.Show(tooltipText, GetComponent<RectTransform>());
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        UITooltip.Instance.Hide();
    }
}
