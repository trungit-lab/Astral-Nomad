using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BtnClamImage", menuName = "Configs/BtnClamImage")]
public class QuestClaimImage : ScriptableObject
{
    public List<CardSkillIconType> listImage;
    private Dictionary<StatusQuest, Sprite> iconTypeDict;

    public void InitDictionary()
    {
        iconTypeDict = new Dictionary<StatusQuest, Sprite>();
        foreach (var info in listImage)
        {
            if (!iconTypeDict.ContainsKey(info.questStatus))
                iconTypeDict.Add(info.questStatus, info.imageBtn);
        }
    }

    public Sprite GetIconType(StatusQuest iconType)
    {
        if (iconTypeDict == null) InitDictionary();
        return iconTypeDict.TryGetValue(iconType, out var icon) ? icon : null;
    }
}

[System.Serializable]
public class CardSkillIconType
{
    public StatusQuest questStatus;
    public Sprite imageBtn;
}