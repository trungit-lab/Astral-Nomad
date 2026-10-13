using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIStartGame : MonoBehaviour
{
    [Header("==========GameObject=========")]
    [Header("0:InGame / 1:OpenGameUI / 2: GameModeUI / 3: MoreGameUI / 4:Buttons / 5:Type")]
    [SerializeField] private GameObject[] UIs;

    [Space]
    //[SerializeField] private Button GameModeBt;
    [SerializeField] private Button NormalBt;
    [SerializeField] private Button ContinueBt;
    [SerializeField] private Button CloseSystemBt;
    [SerializeField] private Button AchivemetBt;
    [SerializeField] UpdateStatusCharacter updateStatusCharacter;
    [SerializeField] Button StartBt;

    [Space]
    [Header("====== MoreGameUI")]
    [SerializeField] private Button NewGameBt;
    [SerializeField] private Button LoadSystemBt;
    [SerializeField] private Button MoreUIBt;
    [SerializeField] private Character Player;
    //[SerializeField] private GameObject BG;
    [SerializeField] private Camera _cam;

    [Space]
    [SerializeField] private Button ExitAchiveBt;

    [Space]
    [Header("====== PlayerInfoUI")]
    [SerializeField] private Image ExpFill;
    [SerializeField] private TMP_Text levelText;

    private Vector3 originalScale;

    private void Start()
    {
        //BG.SetActive(false);
        Time.timeScale = 1f;
        OffAllUI();
        UIs[1].SetActive(true);
        UIs[4].SetActive(true);
        UIs[2].SetActive(true);
        originalScale = transform.localScale;
        LogicActiveContinue();
        CloseSystemBt.onClick.AddListener(OnCloseSystemBt);
        //GameModeBt.onClick.AddListener(OnGameModeBtClick);
        NormalBt.onClick.AddListener(NormalBtFeature);
        ContinueBt.onClick.AddListener(OnContinueBt);
        NewGameBt.onClick.AddListener(NewGameBtFeature);
        LoadSystemBt.onClick.AddListener(LoadSystemBtFeature);
        MoreUIBt.onClick.AddListener(OnNormalUIBt);
        AchivemetBt.onClick.AddListener(OnAchivementBt);
        StartBt.onClick.AddListener(() => StartCoroutine(WaitForSetEvo(4f)));
        ExitAchiveBt.onClick.AddListener(OnAChivementExit);
    }
    private void Update()
    {
        OnShowLevelUI();
    }

    //public void OnGameModeBtClick()
    //{
    //    AudioManager.instance.PlaySoundBt(this.gameObject);
    //    OnButtonPress(GameModeBt, () =>
    //    {
    //        UIs[2].SetActive(true);
    //    });
    //}
    private void LogicActiveContinue()
    {
        if (SaveManager.Instance.save.haveData)
            ContinueBt.interactable = true;
        else
            ContinueBt.interactable = false;
    }

    public void LoadSystemBtFeature()
    {
        AudioManager.instance.PlaySoundBt(this.gameObject);
        OnButtonPress(LoadSystemBt, () =>
        {
            UIs[3].SetActive(false);
            UIs[5].SetActive(true);
        });
    }

    public void NormalBtFeature()
    {
        AudioManager.instance.PlaySoundBt(this.gameObject);
        OnButtonPress(NormalBt, () =>
        {
            UIs[4].SetActive(false);
            UIs[2].SetActive(false);
            UIs[3].SetActive(true);
        });
    }

    public void NewGameBtFeature()
    {
        OnButtonPress(NewGameBt, () =>
        {
            LogicNewGame();
        });
        AudioManager.instance.PlaySoundBt(this.gameObject);
    }

    private void LogicNewGame()
    {
        AchivementManager.instance.OnStartAChivement(Player);
        AudioManager.instance.PlayAlternatingMusic(Tags.IngameBG1, Tags.IngameBG2);
        //BG.SetActive(true);
        GameManager.instance.ChangeGameMode(GameMode.Normal);
        OffAllUI();
        UIs[0].SetActive(true);
        GameManager.instance.ChangeGameState(GameState.InGame);
    }

    //public void SurvivalBtFeature()
    //{
    //    OnButtonPress(SurvivalBt, () =>
    //    {
    //        AchivementManager.instance.OnStartAChivement(Player);
    //        AudioManager.instance.PlayAlternatingMusic(Tags.IngameBG1, Tags.IngameBG2);
    //        BG.SetActive(true);
    //        GameManager.instance.ChangeGameMode(GameMode.Survival);
    //        GameManager.instance.timePlay = 1200;
    //        OffAllUI();
    //        UIs[0].SetActive(true);
    //        GameManager.instance.ChangeGameState(GameState.InGame);
    //    });
    //    AudioManager.instance.PlaySoundBt(this.gameObject);
    //}

    public void OnContinueBt()
    {
        OnButtonPress(ContinueBt, () =>
        {
            AudioManager.instance.PlayAlternatingMusic(Tags.IngameBG1, Tags.IngameBG2);
            //BG.SetActive(true);
            LogicNewGame();
            StartCoroutine(WaitForSetEvo(4f));
            SaveManager.Instance.LoadPlayerPosition(Player, _cam);
            SaveManager.Instance.LoadSatellites(Player);
            GameManager.instance.ChangeGameState(GameState.InGame);
        });
        AudioManager.instance.PlaySoundBt(this.gameObject);
    }

    public void OnNormalUIBt()
    {
        AudioManager.instance.PlaySoundBt(this.gameObject);
        OffAllUI();
        UIs[1].SetActive(true);
        UIs[4].SetActive(true);
        UIs[2].SetActive(true);
    }

    public void OnCloseSystemBt()
    {
        AudioManager.instance.PlaySoundBt(this.gameObject);
        OffAllUI();
        UIs[3].SetActive(true);
        UIs[1].SetActive(true);
    }

    public void OnAchivementBt()
    {
        AudioManager.instance.PlaySoundBt(this.gameObject);
        OnButtonPress(AchivemetBt, () =>
        {
            UIs[4].SetActive(false);
            UIs[2].SetActive(false);
            UIs[6].SetActive(true);
            AchivementManager.instance.DisplayallAchive();
        });
    }

    public void OnAChivementExit()
    {
        AudioManager.instance.PlaySoundBt(this.gameObject);
        OffAllUI();
        UIs[1].SetActive(true);
        UIs[2].SetActive(true);
        UIs[4].SetActive(true);
    }

    private void OffAllUI()
    {
        foreach (GameObject c in UIs)
        {
            c.SetActive(false);
        }
    }

    void OnButtonPress(Button button, System.Action onCompleteAction)
    {
        Animator animator = button.gameObject.GetComponent<Animator>();
        animator.SetTrigger(Tags.Press);
        StartCoroutine(WaitForAnimation(.5f, onCompleteAction));
    }

    void OnShowLevelUI()
    {
        // levelText.text = "Level: " + Player.level.ToString();
        // ExpFill.fillAmount =(float)LevelManager.instance.progress / LevelManager.instance.GetCurentLevelGoal();
    }

    private IEnumerator WaitForAnimation(float duration, System.Action onCompleteAction)
    {
        yield return new WaitForSeconds(duration);
        onCompleteAction?.Invoke();
    }

    public IEnumerator WaitForSetEvo(float time)
    {
        updateStatusCharacter.EvoByButton = false;
        yield return new WaitForSeconds(time);
        updateStatusCharacter.EvoByButton = true;
    }
}