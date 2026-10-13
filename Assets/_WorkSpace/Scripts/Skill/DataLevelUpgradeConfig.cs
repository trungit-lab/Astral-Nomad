using AYellowpaper.SerializedCollections;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Solar
{
    [CreateAssetMenu(fileName = "LevelUpgrade", menuName = "Upgrade/LevelUpgrade")]
    public class DataLevelUpgradeConfig : ScriptableObject
    {
        [SerializeField]
        public SerializedDictionary<CharacterType, ListDataLevelUpgrade> levelUpgrades;
    }

    [Serializable]
    public class ListDataLevelUpgrade
    {
        public List<DataLevelUpgrade> infoUpgrades;
    }

    [Serializable]
    public class DataLevelUpgrade
    {
        public int unlockLevel;
        public string skillName;
        public string skillDescription;
        public BuffStatType statType;
        public float statIncrease;
    }


    
}
