using UnityEngine;
using UnityEngine.UI;

public class LevelupUI : MonoBehaviour
{
    [SerializeField] Button okButton;
    [SerializeField] GameObject LevelUpUI;

    private void OnEnable()
    {
        Time.timeScale = 0f;
    }

    private void Start()
    {
        //okButton.onClick.AddListener(() => ADManager.instance.ShowInterstitialAd(OnAdClosed));
        okButton.onClick.AddListener(OnAdClosed);
    }

    private void OnAdClosed()
    {
        LevelUpUI.SetActive(false);
        Time.timeScale = 1f;
    }
}
