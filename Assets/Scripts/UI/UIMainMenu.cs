using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Samples.RebindUI;

public class UIMainMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject _mainPanel;
    [SerializeField] private GameObject _optionsPanel;

    [Header("Sub Panels")]
    [SerializeField] private GameObject _controlsPanel;
    [SerializeField] private GameObject _soundPanel;
    [SerializeField] private GameObject _languagePanel;
    [SerializeField] private GameObject _graphicsPanel;

    [Header("Main Panel - Buttons")]
    [SerializeField]
    private string _startGameScene =
        "LoadToGameFromMenu";

    [SerializeField] private Button _startGameButton;
    [SerializeField] private Button _optionsButton;
    [SerializeField] private Button _exitButton;

    [Header("Options Panel - Buttons")]
    [SerializeField] private Button _controlsButton;
    [SerializeField] private Button _soundConfigButton;
    [SerializeField] private Button _languageButton;
    [SerializeField] private Button _GraphicsButton;
    [SerializeField] private Button _backToMainButton;

    private GameObject _currentPanel;
    private GameObject _currentSubPanel;

    private RebindActionUI[] _rebindRows;
    private bool _wasRebinding;

    private void Start()
    {
        _startGameButton.onClick.AddListener(OnStartGame);
        _optionsButton.onClick.AddListener(OnOpenOptions);
        _exitButton.onClick.AddListener(ShowConfirmationPopup);

        _controlsButton.onClick.AddListener(OnOpenControls);
        _soundConfigButton.onClick.AddListener(OnOpenSoundConfig);
        _languageButton.onClick.AddListener(OnOpenLanguage);
        _GraphicsButton.onClick.AddListener(OnOpenGraphics);
        _backToMainButton.onClick.AddListener(OnBackToMain);

        _rebindRows =
            _optionsPanel.GetComponentsInChildren<RebindActionUI>(true);

        _mainPanel.SetActive(false);
        _optionsPanel.SetActive(false);

        CloseAllSubPanels();

        ShowPanel(_mainPanel);
    }

    private void Update()
    {
        bool isRebinding = IsRebinding();

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (_currentPanel == _optionsPanel &&
                !isRebinding &&
                !_wasRebinding)
            {
                OnBackToMain();
            }
        }

        _wasRebinding = isRebinding;
    }

    #region Panel Navigation

    private void ShowPanel(GameObject panel)
    {
        if (panel == null || _currentPanel == panel)
            return;

        if (_currentPanel != null)
            _currentPanel.SetActive(false);

        _currentPanel = panel;
        _currentPanel.SetActive(true);
    }

    private void ShowSubPanel(GameObject subPanel)
    {
        if (subPanel == null) return;

        if (_currentSubPanel == subPanel &&
            subPanel.activeSelf)
            return;

        CloseAllSubPanels();

        _currentSubPanel = subPanel;
        _currentSubPanel.SetActive(true);
    }

    private void CloseAllSubPanels()
    {
        _controlsPanel.SetActive(false);
        _soundPanel.SetActive(false);
        _languagePanel.SetActive(false);
        _graphicsPanel.SetActive(false);

        _currentSubPanel = null;
    }

    #endregion

    #region Main Panel

    private void OnStartGame()
    {
        SceneManager.LoadScene(_startGameScene);

        MusicManager.Instance.PlayTrack(
            MusicManager.MusicTrack.Eden1);
    }

    private void OnOpenOptions()
    {
        ShowSubPanel(_languagePanel);

        ShowPanel(_optionsPanel);
    }

    private void OnBackToMain()
    {
        ShowPanel(_mainPanel);

        CloseAllSubPanels();
    }

    #endregion

    #region Options Panel

    private void OnOpenControls()
    {
        ShowSubPanel(_controlsPanel);
    }

    private void OnOpenSoundConfig()
    {
        ShowSubPanel(_soundPanel);
    }

    private void OnOpenLanguage()
    {
        ShowSubPanel(_languagePanel);
    }

    private void OnOpenGraphics()
    {
        ShowSubPanel(_graphicsPanel);
    }

    public void RebindPanelMethod()
    {
        OnOpenControls();
    }

    #endregion

    #region Rebinding

    private bool IsRebinding()
    {
        if (_rebindRows == null) return false;

        foreach (RebindActionUI row in _rebindRows)
        {
            if (row != null && row.ongoingRebind != null)
                return true;
        }

        return false;
    }

    #endregion

    #region Exit Game

    public void ShowConfirmationPopup()
    {
        if (ConfirmationPopup.Instance != null)
        {
            ConfirmationPopup.Instance.Show(
                yesAction: OnExit,
                message: "",
                noAction: null,
                yes: "",
                no: ""
            );
        }
        else
        {
            Debug.LogError("ConfirmationPopup Not Found");
            OnExit();
        }
    }

    private void OnExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    #endregion
}