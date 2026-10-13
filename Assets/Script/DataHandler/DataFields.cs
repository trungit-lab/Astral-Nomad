using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct StatData
{
    public StatToUpgradeTypes statType;
    public List<int> upgradePrices;
    public List<int> statValues;
    public int currentLevelIndex;
}

public static class DataFields
{
    public static Dictionary<StatToUpgradeTypes, StatData> upgradeStats = new Dictionary<StatToUpgradeTypes, StatData>();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="statToUpgradeType"></param>
    /// <returns>(Current value, Current Upgrade Price)</returns>
    public static (int, int) GetStatValue(this StatToUpgradeTypes statToUpgradeType)
    {
        if (upgradeStats.TryGetValue(statToUpgradeType, out StatData statData) == false)
        {
            return (-1, -1);
        }

        return (statData.statValues[statData.currentLevelIndex], statData.upgradePrices[statData.currentLevelIndex]);
    }

    public static void IncreaseLevel(this StatToUpgradeTypes statToUpgradeType, int levelBonus)
    {
        if (upgradeStats.TryGetValue(statToUpgradeType, out StatData statData) == false)
        {
            return;
        }

        // Clamp the new level within the valid range of statValues and upgradePrices
        int maxLevelIndex = Mathf.Min(statData.statValues.Count, statData.upgradePrices.Count) - 1;
        statData.currentLevelIndex = Mathf.Clamp(statData.currentLevelIndex + levelBonus, 0, maxLevelIndex);

        upgradeStats[statToUpgradeType] = statData;
    }

}


//public static  Dictionary<StatToUpgradeTypes, Dictionary<int, int>> upgradeStats = new Dictionary<StatToUpgradeTypes, Dictionary<int, int>>();
//public static Dictionary<StatToUpgradeTypes, Dictionary<int, int>> upgradeStatPrices;
// For upgrade panel
// Dict<statType, Dict<level, value>>
