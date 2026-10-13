using System.Collections.Generic;
using Solar;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchivementPanel : Panel
{
    [SerializeField] Button backBtn;
    [SerializeField] Button settingBtn;
    [SerializeField] TextMeshProUGUI whiteCurrencyTxt;
    [SerializeField] TextMeshProUGUI yellowCurrencyTxt;
    [SerializeField] Transform achiveContent;
    private List<AchivementItem> achivementItems;
    int ownedDarkMatterAmount = 0;

    protected override void Awake()
    {
        base.Awake();
        backBtn.onClick.AddListener(OnBackBtn);
        settingBtn.onClick.AddListener(() => HUDSystem.Instance.Show<SettingPanel>());

    }
    private void OnEnable()
    {
        Initialize();
    }
    private void Initialize()
    {
        ownedDarkMatterAmount = SaveManager.Instance.save.ownedDarkMatter;
        whiteCurrencyTxt.text = ownedDarkMatterAmount.ToString();
    }
    private void OnBackBtn()
    {
        HUDSystem.Instance.Show<OpenPanel>();
        HUDSystem.Instance.Hide<AchivementPanel>();
    }


}
