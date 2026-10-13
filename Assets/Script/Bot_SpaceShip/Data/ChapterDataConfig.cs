using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/MapData", fileName = "ChapterDataConfig")]
public class ChapterDataConfig : ScriptableObject
{
    public List<ChapterData> chapterDataList = new List<ChapterData>(); 
    public CharacterInfo bossDefault;
}
[System.Serializable]
public class ChapterData
{
    public string chapterID;
    public string chapterName;
    public int maxLv;
    public Sprite background;
    public Material cloudMat;
    public GameObject fxStar;
    public Color lineColor;
    public string bossName;
    public SkeletonDataAsset skeletonAnimation;
    public CharacterInfo finalBossData;
    public ChapterPhase[] chapterphase;

}

[System.Serializable]
public class ChapterPhase
{
    public int startLv;
    public int endLv;
    public CharacterInfo bossData;
 
}

