using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NQTrung;
using UnityEngine;

public class QuestSystem : SingletonMono< QuestSystem>
{
    public QuestConfigData configData;
    public QuestSavedData _questSavedData;

    private readonly WaitForSeconds _waitForSeconds = new WaitForSeconds(60f);

    private Player _player => GameManager.instance.Player;

    void Start() => Init();

    private void Init()
    {
        var loginDay = SaveManager.Instance.save.loginDay;
        var n = DateTime.Today;
        _questSavedData = SaveManager.Instance.save.questSavedData;

        var isNewDay = n.DayOfYear != loginDay.DayOfYear || n.Year != loginDay.Year;

        if (_questSavedData.lstCounterData == null)
            _questSavedData.lstCounterData = new List<QuestData>();

        if (_questSavedData.lstClaimedQuestIds == null)
            _questSavedData.lstClaimedQuestIds = new List<string>();

        if(isNewDay)
            InitDailyQuestData();

        SaveManager.Instance.save.questSavedData = _questSavedData;

        Logs.Info($"IsNew Day: {isNewDay}");

        SaveManager.Instance.save.loginDay = n;
        SaveManager.Instance.Save();
    }
    void InitDailyQuestData()
    {
        foreach (var questDataEntity in configData.listQuests)
        {
            if (questDataEntity.questType.IsDailyQuest() == false)
                continue;

            // A new day also makes the daily quest claimable again.
            _questSavedData.lstClaimedQuestIds.RemoveAll(id => id == questDataEntity.questId);

            foreach (var r in questDataEntity.requirements)
            {
                // Reset daily quest 
                var questData = new QuestData();
                questData.counterId = r.counterId;
                questData.questAmount = 0;
                questData.maximumAmount = 0;

                InitQuestData(questData, true); 
            }
        }
    }

    private void SaveQuestData()
    {
        SaveManager.Instance.save.questSavedData = _questSavedData;
        SaveManager.Instance.Save();
    }

    private void InitQuestData(QuestData questData, bool forceReset = false)
    {
        var index = _questSavedData.lstCounterData.FindIndex(q => q.counterId == questData.counterId);

        if (-1 != index)
        {
            if (forceReset)
            {
                _questSavedData.lstCounterData[index] = questData;
            }
        }
        else
            _questSavedData.lstCounterData.Add(questData);
    }

    public void OnStartPlay()
    {
        foreach (var questDataEntity in configData.listQuests)
        {
            if ((questDataEntity.questType & QuestTypes.SingleGame) == QuestTypes.None)
                continue;
            if (questDataEntity.questType.IsDailyQuest())
                continue;
            foreach (var r in questDataEntity.requirements)
            {
                ResetQuestAmountData(r.counterId);
            }
        }
        ResetQuestAmountData(QuestCounterIds.SurviveTime);
        var surviveTimeData = GetQuestData(QuestCounterIds.SurviveTime);
        if (surviveTimeData.counterId != QuestCounterIds.SurviveTime)
        {
            InitQuestData(new QuestData() { counterId = QuestCounterIds.SurviveTime, questAmount = 0, maximumAmount = 0 });
        }

        StartCoroutine(StartTiming());
    }

    IEnumerator StartTiming()
    {
        while (_player.isDead == false)
        {
            yield return _waitForSeconds;

            if (_player.isDead == false)
                UpdateQuestData(new QuestData() { counterId = QuestCounterIds.SurviveTime, questAmount = 1 });
        }

        ResetQuestAmountData(QuestCounterIds.SurviveTime);
    }

    public void UpdateQuestData(QuestData questData)
    {
        var index = _questSavedData.lstCounterData.FindIndex(q => q.counterId == questData.counterId);

        if (index >= 0)
        {
            var playQuestData = _questSavedData.lstCounterData[index];

            questData.questAmount += playQuestData.questAmount;
            questData.maximumAmount = Mathf.Max(playQuestData.maximumAmount, questData.questAmount);

            _questSavedData.lstCounterData[index] = questData;

        } else
            _questSavedData.lstCounterData.Add(questData);

        SaveQuestData();
    }

    public void ResetQuestAmountData(QuestCounterIds questCounterId)
    {
        var index = _questSavedData.lstCounterData.FindIndex(q => q.counterId == questCounterId);

        if (index < 0)
            return;

        var playQuestData = _questSavedData.lstCounterData[index];
        playQuestData.questAmount = 0;

        _questSavedData.lstCounterData[index] = playQuestData;

        SaveQuestData();
    }

    public QuestData GetQuestData(QuestCounterIds questCounterId)
    {
        var index = _questSavedData.lstCounterData.FindIndex(q => q.counterId == questCounterId);

        if (index < 0)
            return default;

        return _questSavedData.lstCounterData[index];
    }

    public (int, int) GetQuestProgress(QuestDataEntity questDataEntity)
    {
        var (current, total) = (0, 0);
        foreach (var data in questDataEntity.requirements)
        {
            total += data.requirementAmount;

            var currentData = GetQuestData(data.counterId);

            current += (questDataEntity.questType & QuestTypes.SingleGame) != QuestTypes.None ? currentData.maximumAmount : currentData.questAmount;
            // if(questDataEntity.questId == "QuestAll")
            //     current = _questSavedData.lstClaimedQuestIds.Count;
        }
        return (current, total);
    }

    public bool IsQuestCompleted(QuestDataEntity questDataEntity)
    {
        var (c, total) = GetQuestProgress(questDataEntity);

        return c >= total;
    }
    
    public bool CanClaimRewards(QuestDataEntity questDataEntity)
    {
        if (_questSavedData.lstClaimedQuestIds != null && _questSavedData.lstClaimedQuestIds.Contains(questDataEntity.questId))
            return false;

        return IsQuestCompleted(questDataEntity);
    }

    public void SetClaimed(QuestDataEntity questDataEntity)
    {
        if (null == _questSavedData.lstClaimedQuestIds)
            _questSavedData.lstClaimedQuestIds = new List<string>();

        _questSavedData.lstClaimedQuestIds.Add(questDataEntity.questId);

        SaveQuestData();
    }


    public bool IsAllDailyQuestCompleted()
    {
        foreach (var quest in configData.listQuests)
        {
            if(quest.questType.IsDailyQuest() == false)
                continue;

            if (false == IsQuestCompleted(quest))
                return false;
        }
        
        return true;
    }

    protected override void OnAwake()
    {
        this.InitExt();
    }

    public override void PreLoad()
    {
        base.PreLoad();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}