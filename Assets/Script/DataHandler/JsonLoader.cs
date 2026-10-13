using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class JsonLoader : FastSingleton<JsonLoader>
{
    [SerializeField] private TextAsset upgradeJsonData;

    private void Start()
    {
        LoadUpgradeStats();
    }

    public void LoadUpgradeStats()
    {
        if (upgradeJsonData == null || string.IsNullOrEmpty(upgradeJsonData.text))
        {
            Debug.LogError("Upgrade stats JSON file not assigned or empty!");
            return;
        }

        string jsonData = upgradeJsonData.text;
        UpgradeStatsData loadedData = JsonUtility.FromJson<UpgradeStatsData>(jsonData);

        DataFields.upgradeStats = new Dictionary<StatToUpgradeTypes, StatData>();

        SaveState saveState = SaveManager.Instance.save;

        foreach (var stat in loadedData.Stats)
        {
            if (System.Enum.TryParse(stat.Stat, out StatToUpgradeTypes statType))
            {
                StatData statData = new StatData
                {
                    statType = statType,
                    statValues = stat.StatValues,
                    upgradePrices = stat.UpgradePrices,
                    currentLevelIndex = 0
                };

                switch (statType)
                {
                    case StatToUpgradeTypes.speed:
                        statData.currentLevelIndex = saveState.speedUpgradeLv - 1;
                        break;
                    case StatToUpgradeTypes.controllability:
                        statData.currentLevelIndex = saveState.controllabilityUpgradeLv - 1;
                        break;
                    case StatToUpgradeTypes.massGained:
                        statData.currentLevelIndex = saveState.massGainedUpgradeLv - 1;
                        break;
                    case StatToUpgradeTypes.dmgResistance:
                        statData.currentLevelIndex = saveState.dmgResistanceUpgradeLv - 1;
                        break;
                    case StatToUpgradeTypes.shieldPower:
                        statData.currentLevelIndex = saveState.shieldPowerUpgradeLv - 1;
                        break;
                    case StatToUpgradeTypes.shieldRecoverRate:
                        statData.currentLevelIndex = saveState.shieldRecoverRateUpgradeLv - 1;
                        break;
                    case StatToUpgradeTypes.technologyBoost:
                        statData.currentLevelIndex = saveState.technologyBoostUpgradeLv - 1;
                        break;
                    case StatToUpgradeTypes.moreUnit:
                        statData.currentLevelIndex = saveState.moreUnitUpgradeLv - 1;
                        break;
                    case StatToUpgradeTypes.pointRate:
                        statData.currentLevelIndex = saveState.pointRateUpgradeLv - 1;
                        break;
                }

                DataFields.upgradeStats[statType] = statData;
            }
        }
    }
}

// upgarde data info
[System.Serializable]
public class UpgradeStatsData
{
    public List<UpgradeStatEntry> Stats;
}

[System.Serializable]
public class UpgradeStatEntry
{
    public string Stat;
    public List<int> StatValues;
    public List<int> UpgradePrices;
}
