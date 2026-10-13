using System.Collections.Generic;
using UnityEngine;
using AYellowpaper.SerializedCollections;

[System.Serializable]
public class UnitSpawnData
{
    public CharacterType characterType;
    public int preSpawnCount;
    public float spawnRate;
    public int maxNumber;
}


// [System.Serializable]
// public struct StageWinConditionData
// {
//     public int stardustCollectedRequired;
//     public int destroyMeteoriteRequired;
//     public int maxLinkPlanetRequired;
//     public int killBossRequired;
// }

[System.Serializable]
public class StateData
{
    public float timeToTrigger;
    // public GameModeState state;
    public SerializedDictionary<StageDataTypes, float> stageWinCondition = new ();
    public List<UnitSpawnData> units = new List<UnitSpawnData>();
    public float damageMultiplier = 1f;
}

// public enum GameModeState
// {
//     Stage1,
//     Stage2,
//     Stage3,
//     Stage4,
//     Stage5,
//     Stage6,
//     Boss
// }

[CreateAssetMenu(fileName = "DataStage", menuName = "Configs/DataStage")]
public class DataForMode : ScriptableObject
{
    public float TimePlay;
    public bool isManualNextStage;
    public CharacterType startPlayerCharacterType = CharacterType.Star;
    public List<StateData> states = new List<StateData>();
}