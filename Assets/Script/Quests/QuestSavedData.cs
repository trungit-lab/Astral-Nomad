using System;
using System.Collections.Generic;

[Serializable]
public struct QuestSavedData
{
    public List<QuestData> lstCounterData;
    public List<string> lstClaimedQuestIds;
}