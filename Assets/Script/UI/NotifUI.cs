using DG.Tweening;
using TMPro;
using UnityEngine;

public class NotifUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI Info;
    [SerializeField] private GameObject Bg;

    private CanvasGroup bgCanvasGroup;

    private void Awake()
    {
        bgCanvasGroup = Bg.GetComponent<CanvasGroup>();
        if (bgCanvasGroup == null)
        {
            bgCanvasGroup = Bg.AddComponent<CanvasGroup>();
        }
    }

    private void Update()
    {
        if (GameManager.instance.currentGameMode == GameMode.Survival)
        {
            BgFadeIn();

            float timeRemaining = GameManager.instance.timePlay;
            int minutes = Mathf.FloorToInt(timeRemaining / 60);
            int seconds = Mathf.FloorToInt(timeRemaining % 60);
            int tickTack = Mathf.FloorToInt((timeRemaining % 1) * 100);

            Info.text = $"{minutes}:{seconds}:{tickTack:00}";

            if (GameManager.instance.gameCurrentState == GameState.GameOver)
                BgFadeOut();
        }
    }


    private void BgFadeIn()
    {
        Bg.SetActive(true);
        bgCanvasGroup.DOFade(1, 2f); 
    }

    private void BgFadeOut()
    {
        bgCanvasGroup.DOFade(0, 2f).OnComplete(() => Bg.SetActive(false)); 
    }
}
