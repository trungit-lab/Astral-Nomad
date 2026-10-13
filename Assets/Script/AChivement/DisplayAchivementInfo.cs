using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DisplayAchivementInfo : MonoBehaviour
{
    [SerializeField] private Achievemnet achivement;
    [SerializeField] private Image Image;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text infoText;
    [SerializeField] private TMP_Text progressText;
    public AchivementType type;

    public void DisplayInfo(Achievemnet achive)
    {
        achivement = achive;
        this.gameObject.name = achivement.type.ToString();
        titleText.text = achivement.name;
        infoText.text = achivement.Info;
        progressText.text = achivement.progress.ToString() + "/" + achivement.goal.ToString();
        type = achivement.type;
    }
}
