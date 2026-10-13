using Solar;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillUIItem : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI skillLv;
    [SerializeField] private Image skillIcon;
    public string skillId{get;private set;}

    public void Init(int lv,BaseBuff buffData)
    {
        skillId = buffData.id;
        skillLv.text = lv.ToString();
        skillIcon.sprite = buffData.skillIcon;
    }
    public void UpdateLvTxt(int lv)
    {
        skillLv.text = lv.ToString();
    }
}
