using DG.Tweening;
using TMPro;
using UnityEngine;

public class NotifUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI Info;
    [SerializeField] private GameObject Bg;

    private CanvasGroup bgCanvasGroup;
    private bool fadedIn;
    private bool fadedOut;
    private string lastText;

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
            bool isGameOver = GameManager.instance.gameCurrentState == GameState.GameOver;
            if (!isGameOver)
            {
                fadedOut = false;
                if (!fadedIn)
                {
                    fadedIn = true;
                    BgFadeIn();
                }
            }

            float timeRemaining = GameManager.instance.timePlay;
            int minutes = Mathf.FloorToInt(timeRemaining / 60);
            int seconds = Mathf.FloorToInt(timeRemaining % 60);
            int tickTack = Mathf.FloorToInt((timeRemaining % 1) * 100);

            string newText = $"{minutes}:{seconds}:{tickTack:00}";
            if (newText != lastText)
            {
                lastText = newText;
                Info.text = newText;
            }

            if (isGameOver && !fadedOut)
            {
                fadedOut = true;
                fadedIn = false;
                BgFadeOut();
            }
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
