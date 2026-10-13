using Solar;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum StatusQuest
{
    Begin,
    Claim,
    Claimed
}

public class QuestUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI rewardTxt;
    [SerializeField] TextMeshProUGUI infoTxt;
    [SerializeField] Image fillProgress;

    [Header("===== Status Button")]
    [SerializeField] Button claimBtn;
    [SerializeField] TextMeshProUGUI btnTxt;
    [SerializeField] Image btnImage;
    [SerializeField] QuestClaimImage data;

    private QuestDataEntity questData;
    private QuestSystem questSystem;

    public void SetupData(int rewardAmount, string infoDes, QuestDataEntity quest, QuestSystem system)
    {
        rewardTxt.text = rewardAmount.ToString();
        infoTxt.text = infoDes;

        this.questData = quest;
        this.questSystem = system;

        claimBtn.onClick.RemoveAllListeners();
        claimBtn.onClick.AddListener(() => ClaimQuest(quest));
    }

    public void UpdateFill(float amount)
    {
        fillProgress.fillAmount =  amount;
    }

    public void SetStatusBtn(StatusQuest statusQuest, string stringInput)
    {
        switch (statusQuest)
        {
            case StatusQuest.Claim:
                btnTxt.text = "Claim";
                claimBtn.interactable = true;
                btnImage.sprite = data.GetIconType(statusQuest);
                break;
            case StatusQuest.Claimed:
                btnTxt.text = "Claimed";
                claimBtn.interactable = false;
                btnImage.sprite = data.GetIconType(statusQuest);
                break;
            default:
                btnTxt.text = stringInput;
                claimBtn.interactable = false;
                btnImage.sprite = data.GetIconType(statusQuest);
                break;
        }
    }

    private void ClaimQuest(QuestDataEntity quest)
    {
        if (questSystem.CanClaimRewards(questData))
        {
            questSystem.SetClaimed(questData);
            SaveManager.Instance.save.ownedDarkMatter += quest.rewardAmount;
            SaveManager.Instance.Save();

            btnTxt.text = "Claimed";
            claimBtn.interactable = false;
            btnImage.sprite = data.GetIconType(StatusQuest.Claimed);
            if(questData.questId != "QuestAll")
            {
                QuestCounterIds.AllDaily.UpdateQuestData(1);
                HUDSystem.Instance.GetActivePanel<QuestPanel>()?.ShowBigQuest("QuestAll");
            }
        }
    }
}
