using UnityEngine;
using Solar;

public class QuestPanel : Panel
{
    [Header("===== Setup data")]
    [SerializeField] private GameObject questPrefab;
    [SerializeField] private Transform contain;

    [Header("Big Quest")]
    [SerializeField] private QuestUI bigQuestPrefab;
    private QuestSystem questSystem => QuestSystem.instance;

    protected override void Start()
    {
        base.Start();
        ShowQuests();
        ShowBigQuest("QuestAll"); 
        // ResetAllQuests();
    }

    private void OnDisable()
    {
        HUDSystem.Instance.Show<OpenPanel>();
    }

    private void ShowQuests()
    {
        foreach (Transform child in contain)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < questSystem.configData.listQuests.Count - 1; i++)
        {
            var questDataEntity = questSystem.configData.listQuests[i];
            var questObj = Instantiate(questPrefab, contain);
            var questUI = questObj.GetComponent<QuestUI>();

            if (questUI != null)
            {
                SetupQuestUI(questUI, questDataEntity);
            }
        }

    }

    public void ShowBigQuest(string bigQuestId)
    {
        var bigQuestData = questSystem.configData.listQuests.Find(q => q.questId == bigQuestId);
        SetupQuestUI(bigQuestPrefab, bigQuestData);
    }

    private void SetupQuestUI(QuestUI questUI, QuestDataEntity questDataEntity)
    {
        var (current, total) = questSystem.GetQuestProgress(questDataEntity);
        float progress = (total > 0) ? (float)current / total : 0f;

        string formattedDescription = questDataEntity.questDescription.Replace("X", questDataEntity.requirements[0].requirementAmount.ToString());
        questUI.SetupData(questDataEntity.rewardAmount, formattedDescription, questDataEntity, questSystem);
        questUI.UpdateFill(progress);

        StatusQuest status = questSystem.CanClaimRewards(questDataEntity) ? StatusQuest.Claim : StatusQuest.Begin;
        if (questSystem._questSavedData.lstClaimedQuestIds != null &&
            questSystem._questSavedData.lstClaimedQuestIds.Contains(questDataEntity.questId))
        {
            status = StatusQuest.Claimed;
            questUI.UpdateFill(1f);
        }

        string progressText = $"({current}/{total})";
        questUI.SetStatusBtn(status, progressText);
    }
    public void ResetAllQuests()
    {
        if (questSystem == null)
        {
            Debug.LogWarning("QuestSystem is null!");
            return;
        }
        if (questSystem._questSavedData.lstCounterData != null)
        {
            for (int i = 0; i < questSystem._questSavedData.lstCounterData.Count; i++)
            {
                var questData = questSystem._questSavedData.lstCounterData[i];
                questData.questAmount = 0;
                questData.maximumAmount = 0;
                questSystem._questSavedData.lstCounterData[i] = questData;
            }
        }

        if (questSystem._questSavedData.lstClaimedQuestIds != null)
        {
            questSystem._questSavedData.lstClaimedQuestIds.Clear();
        }
        SaveManager.Instance.save.questSavedData = questSystem._questSavedData;
        SaveManager.Instance.Save();

        ShowQuests();
        ShowBigQuest("QuestAll");
    }
}
