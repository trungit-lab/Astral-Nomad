using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Localization.Settings;

public class LanguageUI : MonoBehaviour
{
    [SerializeField] private Button EnglishBt;
    [SerializeField] private Button SpainBt;

    //[Header("Dynamic Texts")]
    //[SerializeField] private Player player;
    //[SerializeField] private TextMeshProUGUI NameStage1;
    //[SerializeField] private TextMeshProUGUI NameStage2;
    //[SerializeField] private string[] LocalType;
    //private string phase1, phase2;
    
    //private CharacterType _characterType;

    private void Start()
    {
        int savedLanguageIndex = SaveManager.Instance.save.LanguageCount;
        SetLanguage(savedLanguageIndex);

        EnglishBt.onClick.AddListener(() => SetLanguage(1));
        SpainBt.onClick.AddListener(() => SetLanguage(2));
    }

    //private void Update()
    //{
    //  if(_characterType != player.characterType)
    //      UpdateDynamicTexts();
    //}    
    
    private void SetLanguage(int languageIndex)
    {
        // A damaged save can hold an index with no locale; fall back to the default (1).
        int count = LocalizationSettings.AvailableLocales.Locales.Count;
        if (languageIndex < 0 || languageIndex >= count)
            languageIndex = count > 1 ? 1 : 0;
        if (languageIndex >= count)
            return;

        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[languageIndex];

        SaveManager.Instance.save.LanguageCount = languageIndex;
        SaveManager.Instance.Save();

        //UpdateDynamicTexts();
    }

    //private void UpdateDynamicTexts()
    //{
    //    _characterType = player.characterType;
    //    var index = (int)_characterType;
    //    phase1 = LocalType[index];
    //    phase2 = LocalType[index+1];
        
    //    NameStage1.text = LocalizationSettings.StringDatabase.GetLocalizedString("LocalizationTable", phase1);
    //    NameStage2.text = LocalizationSettings.StringDatabase.GetLocalizedString("LocalizationTable", phase2);
    //}
}
