using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Solar;
using System.Collections;
using System.Linq;

public class UpgradePanel : Panel
{
    [SerializeField] Button backBtn;
    [SerializeField] Button settingBtn;
    [SerializeField] Button cheatCurrencyBtn;
    [SerializeField] Button cheatResetUpgradeBtn;
    [SerializeField] TextMeshProUGUI ownedDarkMatterTxt;
    private List<UpgradeCard> listCard = new List<UpgradeCard>();

    int ownedDarkMatterAmount = 0;

    protected override void Awake()
    {
        base.Awake();
        backBtn.onClick.AddListener(OnBackBtn);
        cheatCurrencyBtn.onClick.AddListener(OnCheatCurrencyBtn);
        cheatResetUpgradeBtn.onClick.AddListener(OnResetUpgrade);
        settingBtn.onClick.AddListener(() => HUDSystem.Instance.Show<SettingPanel>());
    }
    protected override void Start()
    {
        GetUpgradeCard();       
    }

    private void OnEnable()
    {
        Initialize();
    }

    private void Initialize()
    {
        ownedDarkMatterAmount = SaveManager.Instance.save.ownedDarkMatter;
        ownedDarkMatterTxt.text = ownedDarkMatterAmount.ToString();
    }
    public void RefreshOwnedDarkMatter()
    {
        ownedDarkMatterAmount = SaveManager.Instance.save.ownedDarkMatter;
        ownedDarkMatterTxt.text = ownedDarkMatterAmount.ToString();
        foreach(UpgradeCard card in listCard)
            card.UpdateCardInfo();
    }
    private void GetUpgradeCard()
    {
        var cards = GetComponentsInChildren<UpgradeCard>();
        foreach (var card in cards)
        {
            if (!listCard.Contains(card))
                listCard.Add(card);
        }

    }

    private void OnCheatCurrencyBtn()
    {
        SaveManager.Instance.save.ownedDarkMatter += 500;
        ownedDarkMatterAmount = SaveManager.Instance.save.ownedDarkMatter;
        ownedDarkMatterTxt.text = SaveManager.Instance.save.ownedDarkMatter.ToString();
    }

    private void OnResetUpgrade()
    {
        SaveState saveState = SaveManager.Instance.save;
        saveState.speedUpgradeLv = 1;
        saveState.controllabilityUpgradeLv = 1;
        saveState.massGainedUpgradeLv = 1;
        saveState.dmgResistanceUpgradeLv = 1;
        saveState.shieldPowerUpgradeLv = 1;
        saveState.shieldRecoverRateUpgradeLv = 1;
        saveState.technologyBoostUpgradeLv = 1;
        saveState.moreUnitUpgradeLv = 1;
        saveState.pointRateUpgradeLv = 1;

        SaveManager.Instance.Save();
        foreach (var key in DataFields.upgradeStats.Keys.ToList())
        {
            StatData statData = DataFields.upgradeStats[key];
            statData.currentLevelIndex = 0;
            DataFields.upgradeStats[key] = statData;
        }

        OnBackBtn();
    }

    private void OnBackBtn()
    {
        HUDSystem.Instance.Show<OpenPanel>();
        HUDSystem.Instance.Hide<UpgradePanel>();
    }
}
