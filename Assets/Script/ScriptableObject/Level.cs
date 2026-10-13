using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData",menuName = "Scriptable Objects/LevelData")]
public class Level : ScriptableObject
{
    public int maxlevel = 100;
    public List<LevelData> levelList = new List<LevelData>();

    public void AddLevel(LevelData data)
    {
        levelList.Add(data);
    }

    public void GenerateLevels()
    {
        levelList.Clear();
        for (int i = 1; i <= maxlevel; i++)
        {
            LevelData leveldata = new LevelData
            {
                level = i,
                expRequire = (i - 1) * (i - 1) * 10
            };
            levelList.Add(leveldata);
        }
    }
}

[System.Serializable]
public class LevelData
{
    public int level;
    public int expRequire;
}
