using TMPro;
using UnityEngine;
using System.Collections.Generic;
public class UIManager : MonoBehaviour
/*{
     [SerializeField] private TMP_Dropdown _qualityDropdown;

    public IQualitySetter _Quality;
    public ISave _SaveConfig;

    public ILoad _LoadConfig;

    void Awake()
    {
            //interfaces
      _LoadConfig = GetComponent<ILoad>();
      _SaveConfig = GetComponent<ISave>();
      _Quality = GetComponent<IQualitySetter>();
          /////
    }

    void Start()
    {
        _LoadConfig.Load();
         if (!_qualityDropdown)
        {
             Debug.LogError("GraphicsQualitySettings: asigná un TMP_Dropdown en el Inspector.", this);
             return;
        }

          var ListOfQualitys = new List<string>(QualitySettings.names);

         _qualityDropdown.ClearOptions();
         _qualityDropdown.AddOptions(ListOfQualitys);
         _qualityDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
         _qualityDropdown.RefreshShownValue();
         _qualityDropdown.onValueChanged.AddListener(_Quality.QualitySetter);
         _qualityDropdown.onValueChanged.AddListener(_SaveConfig.Save);

    }

    private void OnDestroy()
     {
       if (_qualityDropdown != null) 
       {
         _qualityDropdown.onValueChanged.RemoveListener(_Quality.QualitySetter);
         _qualityDropdown.onValueChanged.RemoveListener(_SaveConfig.Save); 
       }     
     }
}*/
{
    [SerializeField] private TMP_Dropdown _qualityDropdown;

    [Header("Localization")]
    [Tooltip("Prefijo de las claves: quality_level_0, quality_level_1...")]
    [SerializeField] private string _qualityKeyPrefix = "quality_level_";

    private IQualitySetter _quality;

    private void Awake()
    {
        _quality = GetComponent<IQualitySetter>();
    }

    private void Start()
    {
        if (_qualityDropdown == null)
        {
            Debug.LogError("UIManager: Assign a quality dropdown in the Inspector.", this);
            return;
        }
        if (_quality == null)
        {
            Debug.LogError("UIManager: SetQuality must be on the same GameObject.", this);
            return;
        }

        RefreshQualityOptions();

        _qualityDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
        _qualityDropdown.RefreshShownValue();

        _qualityDropdown.onValueChanged.RemoveListener(_quality.QualitySetter);
        _qualityDropdown.onValueChanged.AddListener(_quality.QualitySetter);

        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged += RefreshQualityOptions;
    }

    private void OnDestroy()
    {
        if (_qualityDropdown != null && _quality != null)
            _qualityDropdown.onValueChanged.RemoveListener(_quality.QualitySetter);

        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged -= RefreshQualityOptions;
    }

    /// <summary>
    /// Reconstruye las opciones del dropdown con los nombres traducidos.
    /// Se llama en Start y cada vez que cambia el idioma.
    /// </summary>
    public void RefreshQualityOptions()
    {
        int currentIndex = _qualityDropdown.value;   // guardar selección antes de ClearOptions

        string[] nativeNames = QualitySettings.names;
        List<string> options = new List<string>(nativeNames.Length);

        for (int i = 0; i < nativeNames.Length; i++)
        {
            string key = _qualityKeyPrefix + i;
            string translated = LocalizationManager.Instance.GetTranslate(key);

            // Si la key no existe, GetTranslate devuelve "[Missing ID: quality_level_X]".
            // En ese caso usamos el nombre nativo de Unity como fallback.
            bool missing = translated.StartsWith("[Missing ID") || translated.StartsWith("[No Lang");
            options.Add(missing ? nativeNames[i] : translated);
        }

        _qualityDropdown.ClearOptions();
        _qualityDropdown.AddOptions(options);
        _qualityDropdown.SetValueWithoutNotify(Mathf.Clamp(currentIndex, 0, nativeNames.Length - 1));
        _qualityDropdown.RefreshShownValue();
    }
}

