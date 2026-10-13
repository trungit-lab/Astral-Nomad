using Solar;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelPlanet : MonoBehaviour
{
    [SerializeField] private Character character;
    public int currentExp = 0;
    public int maxExp = 0;
    // private int _expForSecond;
    public bool isLinked = false;

    private Coroutine _coroutine;
    private SpawnAirSpace _airSpaceSpawner;

    void Start()
    {
        _airSpaceSpawner = GetComponent<SpawnAirSpace>();
    }

    // private void Start()
    // {
    //     InitData();
    // }

    // private void InitData()
    // {
    //     currentExp = 0;
    //     maxExp = character.stats.maxExp;
    // }

    private void StartLevelUp()
    {
        StopLevelUp();

        if (!isLinked || !character.gameObject.activeSelf)
            return;

        _coroutine = StartCoroutine(GainExpOverTime());
    }

    public void StopLevelUp()
    {
        if (null != _coroutine)
            StopCoroutine(_coroutine);
    }

    private IEnumerator GainExpOverTime()
    {
        var listLevelStats = SpawnPlanets.instance.CharacterInfos[CharacterType.Planet].statLevels;

        if (character.LevelStatIndex < 0 || listLevelStats.Count < 0)
            yield break;

        var maxLevel = listLevelStats.Count - 1;
        maxExp = character.stats.maxExp;

        currentExp = 0;

        //while (maxLevel > character.LevelStatIndex)
        //{
        //    yield return new WaitForSeconds(1f);

        //    currentExp += character.stats.gainExpPerSecond;

        //    if (currentExp < maxExp)
        //        continue;

        //    //LevelBattleSystem.instance.ShowNextLevelUp();
        //    LevelUp(listLevelStats);
        //}

        while (maxLevel > character.LevelStatIndex)
        {
            yield return null;

            if (currentExp < maxExp)
                continue;

            //LevelBattleSystem.instance.ShowNextLevelUp();
            LevelUp(listLevelStats);
        }
    }

    private void LevelUp(List<CharStats> listLevelStats)
    {
        var currentLevel = character.LevelStatIndex;
        int newLevel = Mathf.Min(listLevelStats.Count - 1, currentLevel + 1);
        currentExp = 0;

        maxExp = listLevelStats[newLevel].maxExp;
        // _expForSecond = listLevelStats[newLevel].gainExpPerSecond;

        if (newLevel != character.LevelStatIndex)
        {
            character.UpdateSprite(listLevelStats[newLevel]);
            character.UpdateNewStat(newLevel, listLevelStats[newLevel]);
        }

        character.SetLevelStatIndex(newLevel);
        HUDSystem.Instance.GetActivePanel<InGamePanel>().UpdateListPlanet();

        _airSpaceSpawner.Init(character);

        // For shield
        //if (character.host.isPlayer)
        //    character.host.GetComponent<Shield>().MaxShieldUpdate();
    }

    public void AddExp(int newExp)
    {
        currentExp += newExp;
    }

    public void LinkPlanet()
    {
        isLinked = true;
        StartLevelUp();
    }

    public void UnlinkPlanet()
    {
        isLinked = false;
        StopLevelUp();
        
        
    }
}