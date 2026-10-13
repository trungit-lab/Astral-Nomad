using Solar;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NotifyPanel : Panel
{
    [SerializeField] private TextMeshProUGUI des;
    [SerializeField] private Button closeBtn;

    protected override void Awake()
    {
        base.Awake();
        closeBtn.onClick.AddListener(CloseOnClick);
    }
    public void Init(string _des="")
    {
        des.text = _des;
    }
    public void CloseOnClick()
    {
        HUDSystem.Instance.Hide<NotifyPanel>();
    }

}
