using AYellowpaper.SerializedCollections;
using System;
using UnityEngine;

namespace Solar
{
    [CreateAssetMenu(fileName = "LevelBattleData", menuName = "Game/LevelBattleData")]
    public class LevelBattleData : ScriptableObject
    {
        public LevelBattleDataDict levelExpData = new LevelBattleDataDict();
        public EnemyDefeatRewardDict enemyExpRewardData = new EnemyDefeatRewardDict();
    }

    [Serializable]
    public class LevelBattleDataDict : SerializedDictionary<int, int> { }

    [Serializable]
    public class EnemyDefeatRewardDict : SerializedDictionary<GeneralityType, int> { }

}
