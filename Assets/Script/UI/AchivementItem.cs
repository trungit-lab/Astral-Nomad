using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchivementItem : MonoBehaviour
{
    [SerializeField] private Image iconImg;
    [SerializeField] private TextMeshProUGUI costTxt;
    [SerializeField] private TextMeshProUGUI missionDes;
    [SerializeField] private TextMeshProUGUI claimTxt;
    [SerializeField] private Image progressFill;
    [SerializeField] private Button claimBtn;
    private int totalStage;
    private int currentStage;

    public void Init(int cost, string des)
    {
        costTxt.text = cost.ToString();
        missionDes.text = des;
        claimTxt.text = claimBtn.interactable ? "<color=#00B3FF>Claim</color>" : "<color=#FFFFFF>Claim</color>";

    }
    void UpdateProgressFill()
    {
        progressFill.fillAmount = (float)(currentStage / totalStage);
    }
}
