using Solar;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeCard : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] Image icon;
    [SerializeField] Sprite unlockedStar;
    [SerializeField] Sprite lockedStar;
    [SerializeField] TextMeshProUGUI description;
    [SerializeField] TextMeshProUGUI oldAdjustAmountTxt;
    [SerializeField] TextMeshProUGUI newAdjustAmountTxt;
    [SerializeField] Button upgradeBtn;
    [SerializeField] TextMeshProUGUI costTxt;
    [SerializeField] List<Image> fillStars = new List<Image>();
    [SerializeField] List<Image> currentLvStars = new List<Image>();
    [SerializeField] List<GameObject> nextLvStars = new List<GameObject>();
    [SerializeField] UpgradeInfo upgradeInfo;
    [SerializeField] GameObject comparisonArrow;

    private StatToUpgradeTypes statType;
    private UpgradeTypes upgradeType;
    UpgradeCard targetedCard;
    private string upgradeDescription;
    private int starAmountCap = 5;
    private int currentLv = 0;
    private int maxLv;
    private void Start()
    {
        upgradeBtn.onClick.AddListener(OnUpgradeButton);
        title.text = upgradeInfo.name.ToUpper();
        icon.sprite = upgradeInfo.icon;
        statType = upgradeInfo.statType;
        upgradeType = upgradeInfo.upgradeType;
        upgradeDescription = upgradeInfo.description;
        description.text = upgradeDescription;
        currentLv = 0;
        // turn off all the fill stars 
        foreach (var star in fillStars) star.sprite = lockedStar;
        // add fill stars based on the level of stats from the save state
        UpdateFillStars();
        UpdateCardInfo();
    }
    private void OnEnable()
    {
        title.text = upgradeInfo.name.ToUpper();
        icon.sprite = upgradeInfo.icon;
        statType = upgradeInfo.statType;
        upgradeType = upgradeInfo.upgradeType;
        upgradeDescription = upgradeInfo.description;
        description.text = upgradeDescription;
        currentLv = 0;
        // turn off all the fill stars 
        foreach (var star in fillStars) star.sprite = lockedStar;
        // add fill stars based on the level of stats from the save state
        UpdateFillStars();
        UpdateCardInfo();
    }

    public void UpdateFillStars()
    {
        currentLv = 0;
        // player stat upgrade start at lv 1 (0 star) -> lv 2 (1 star) -> lv 3 (2 star) ->...
        for (int i = 0; i < starAmountCap; i++)
        {
            switch (statType)
            {
                case StatToUpgradeTypes.speed:
                    if (i < SaveManager.Instance.save.speedUpgradeLv - 1) fillStars[i].sprite = unlockedStar; break;

                case StatToUpgradeTypes.controllability:
                    if (i < SaveManager.Instance.save.controllabilityUpgradeLv - 1) fillStars[i].sprite = unlockedStar; break;

                case StatToUpgradeTypes.massGained:
                    if (i < SaveManager.Instance.save.massGainedUpgradeLv - 1) fillStars[i].sprite = unlockedStar; break;

                case StatToUpgradeTypes.dmgResistance:
                    if (i < SaveManager.Instance.save.dmgResistanceUpgradeLv - 1) fillStars[i].sprite = unlockedStar; break;

                case StatToUpgradeTypes.shieldPower:
                    if (i < SaveManager.Instance.save.shieldPowerUpgradeLv - 1) fillStars[i].sprite = unlockedStar; break;

                case StatToUpgradeTypes.shieldRecoverRate:
                    if (i < SaveManager.Instance.save.shieldRecoverRateUpgradeLv - 1) fillStars[i].sprite = unlockedStar; break;

                case StatToUpgradeTypes.technologyBoost:
                    if (i < SaveManager.Instance.save.technologyBoostUpgradeLv - 1) fillStars[i].sprite = unlockedStar; break;

                case StatToUpgradeTypes.moreUnit:
                    if (i < SaveManager.Instance.save.moreUnitUpgradeLv - 1) fillStars[i].sprite = unlockedStar; break;

                case StatToUpgradeTypes.pointRate:
                    if (i < SaveManager.Instance.save.pointRateUpgradeLv - 1) fillStars[i].sprite = unlockedStar; break;
            }
        }

        // assign current level for UpgradePanel/UpdateComparisionInfo()
        foreach (var star in fillStars) 
            if (star.sprite == unlockedStar && fillStars.IndexOf(star) < maxLv) currentLv++;
        for(int i = 0 ; i < currentLvStars.Count; i++)
        {
            if(i < currentLv)
            {
                currentLvStars[i].sprite = unlockedStar;
                currentLvStars[i].gameObject.SetActive(true);
            }
            else
                currentLvStars[i].gameObject.SetActive(false);
            if(i <= currentLv)
                nextLvStars[i].SetActive(true);
            else
                nextLvStars[i].SetActive(false);
            if(currentLv == 0 && i == currentLv)
            {
                currentLvStars[i].gameObject.SetActive(true);
                currentLvStars[i].sprite = lockedStar;
            }
        }
    }
    private int GetMaxLv(List<int> stats)
    {
        int count = 0;
        foreach(var i in stats)
        {
            if(i >=0 )
                count++;
        }
        return count;
    }

    private void OnUpgradeCardBtn()
    {
        UpdateComparisionInfo(upgradeDescription, currentLv, statType, upgradeType, this);
    }

    public void UpdateCardInfo()
    {
        // UpdateComparisionInfo(upgradeDescription, currentLv, statType, upgradeType, this);
        // Lấy dữ liệu stat
        if (!DataFields.upgradeStats.TryGetValue(statType, out StatData statData))
        {
            oldAdjustAmountTxt.text = "N/A";
            newAdjustAmountTxt.text = "N/A";
            costTxt.text = "N/A";
            upgradeBtn.interactable = false;
            return;
        }
        maxLv = GetMaxLv(statData.upgradePrices);
        // currentLv: số sao đang mở = level - 1
        int unlocked = currentLv;
        int oldIdx = unlocked;              // giá trị hiện tại
        int newIdx = unlocked + 1;          // giá trị sau nâng

        // Old/New
        if (oldIdx >= 0 && oldIdx < maxLv)
            oldAdjustAmountTxt.text = statData.statValues[oldIdx].ToString();
        else
            oldAdjustAmountTxt.text = "N/A";

        if (newIdx >= 0 && newIdx < maxLv)
            newAdjustAmountTxt.text = statData.statValues[newIdx].ToString();
        else
            newAdjustAmountTxt.text = "MAX";

        if (upgradeType == UpgradeTypes.Percentage)
        {
            oldAdjustAmountTxt.text += "%";
            if (!newAdjustAmountTxt.text.Contains("MAX"))
                newAdjustAmountTxt.text += "%";
        }

        // Price
        int price = (unlocked >= 0 && unlocked < statData.upgradePrices.Count)
            ? statData.upgradePrices[unlocked]
            : -1;
        costTxt.text = price >= 0 ? price.ToString() : "N/A";

        int ownedDarkMatter = SaveManager.Instance.save.ownedDarkMatter;
        costTxt.color = price <= ownedDarkMatter ? Color.white : Color.red;
        bool canLevelUp = newIdx <= maxLv && price >= 0;
        bool isMax = price >= 0 && ownedDarkMatter >= price && canLevelUp;
        upgradeBtn.interactable = isMax;
        upgradeBtn.gameObject.SetActive(canLevelUp);
        oldAdjustAmountTxt.gameObject.SetActive(canLevelUp);
        comparisonArrow.SetActive(canLevelUp);
        nextLvStars[0].transform.parent.gameObject.SetActive(canLevelUp);
    }

    private void OnUpgradeButton()
    {
        if (!DataFields.upgradeStats.TryGetValue(statType, out StatData statData))
            return;

        int unlocked = currentLv;
        int price = (unlocked >= 0 && unlocked < statData.upgradePrices.Count)
            ? statData.upgradePrices[unlocked]
            : -1;

        int owned = SaveManager.Instance.save.ownedDarkMatter;
        if (price < 0 || owned < price)
            return;

        SaveState saveState = SaveManager.Instance.save;
        saveState.ownedDarkMatter -= price;
        statType.IncreaseLevel(1);

        switch (statType)
        {
            case StatToUpgradeTypes.speed: saveState.speedUpgradeLv++; break;
            case StatToUpgradeTypes.controllability: saveState.controllabilityUpgradeLv++; break;
            case StatToUpgradeTypes.massGained: saveState.massGainedUpgradeLv++; break;
            case StatToUpgradeTypes.dmgResistance: saveState.dmgResistanceUpgradeLv++; break;
            case StatToUpgradeTypes.shieldPower: saveState.shieldPowerUpgradeLv++; break;
            case StatToUpgradeTypes.shieldRecoverRate: saveState.shieldRecoverRateUpgradeLv++; break;
            case StatToUpgradeTypes.technologyBoost: saveState.technologyBoostUpgradeLv++; break;
            case StatToUpgradeTypes.moreUnit: saveState.moreUnitUpgradeLv++; break;
            case StatToUpgradeTypes.pointRate: saveState.pointRateUpgradeLv++; break;
        }

        SaveManager.Instance.Save();

        UpdateFillStars();
        UpdateCardInfo();

        var panel = HUDSystem.Instance.GetActivePanel<UpgradePanel>();
        panel?.RefreshOwnedDarkMatter();
    }
    public void UpdateComparisionInfo(string _upgradeDescription, int _currentLv, StatToUpgradeTypes _statToUpgrade, UpgradeTypes _upgradeType, UpgradeCard _targetedCard)
    {
        description.text = _upgradeDescription;
        currentLv = _currentLv;
        statType = _statToUpgrade;
        upgradeType = _upgradeType;
        targetedCard = _targetedCard;

        // Update star amount
        foreach (Image star in currentLvStars) star.gameObject.SetActive(false);
        foreach (GameObject star in nextLvStars) star.SetActive(false);

        for (int i = 0; i < currentLv - 1 && i < currentLvStars.Count; i++)
            currentLvStars[i].gameObject.SetActive(true);
        for (int i = 0; i < currentLv && i < nextLvStars.Count; i++)
            nextLvStars[i].SetActive(true);
        comparisonArrow.SetActive(true);
    }
}
