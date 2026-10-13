using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct QuestRequirementData
{
    public QuestCounterIds counterId;
    public int requirementAmount;
}

[Serializable]
public struct QuestDataEntity
{
    public string questId;
    [Multiline]
    public string questDescription;
    public List<QuestRequirementData> requirements;
    public QuestTypes questType;
    public int rewardAmount;
}