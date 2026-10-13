using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "QuestConfigData", menuName = "Scriptable Objects/QuestConfigData")]
public class QuestConfigData : ScriptableObject
{
    public List<QuestDataEntity> listQuests = new List<QuestDataEntity>();
}