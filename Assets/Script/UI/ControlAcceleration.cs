using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ControlAcceleration : MonoBehaviour
{
    public Player player;
    [SerializeField] TextMeshProUGUI txt;
    [SerializeField] Button bt, VictoryBt;
    [SerializeField] private GameObject UICheat;

    private void Start()
    {
        if (player.isLock)
        {
            txt.text = "Locked";
            txt.color = Color.red;
        }
        else
        {
            txt.text = "Unlocked";
            txt.color = Color.green;
        }
        bt.onClick.AddListener(OnClick);
        VictoryBt.onClick.AddListener(OnVictoryBt);
    }

    public void OnClick()
    {
        player.isLock = !player.isLock;
        if (player.isLock)
        {
            txt.text = "Locked";
            txt.color = Color.red;
        }
        else
        {
            txt.text = "Unlocked";
            txt.color = Color.green;
        }
    }

    private void OnVictoryBt()
    {
        UICheat.SetActive(false);
        Time.timeScale = 1.0f;
        player.rb.mass = 1000000;
    }
}
