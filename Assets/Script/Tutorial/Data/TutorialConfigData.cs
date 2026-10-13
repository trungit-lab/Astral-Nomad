using System;
using System.Collections.Generic;
using UnityEngine;

public enum TutorialLogicStep : byte
{
    ShowText,
    Movement,
    EatStardust,
    LinkPlanet,
    DestroyMeteorite,
    ConsumePlanet,
    PlantLevelUp,
    NextStage,
    SetStageIndex,
    LinkMorePlanet,
    AttackEnemy,
    BossFighting,
    ShowUpgrade,
    ShowQuest,
    ChooseBuff,
    Spotlight
}

[Serializable]
public struct StepData
{
    public bool activePlayer;
    public bool canConsume;
    // public bool canLink;
    public bool canMove;
    public int satellitesExpPerSecond;
    public int starDustEatenRequired;
    public int destroyMeteoriteRequired;

    public int killSpaceship;

    public int minSatelliteRequired;
    public int minStarLevelIndex;

    public int stageIndex;

    [Multiline(3)]
    public string helpText;
    
    public List<TutorialLogicStep> logicSteps;
}

[CreateAssetMenu(fileName = "TutorialConfigData", menuName = "Scriptable Objects/Tutorial Config Data")]
public class TutorialConfigData : ScriptableObject
{
    public float textCharacterDelay = 0.1f;
    public StepData[] steps = System.Array.Empty<StepData>();
}