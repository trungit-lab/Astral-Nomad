using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;

public class SettingUI : FastSingleton<SettingUI>
{
    [SerializeField] private Button SettingBt;
    [SerializeField] private Button ESCBt;
    [SerializeField] private Button SaveQuitBt;
    [SerializeField] private GameObject UISetting;
    [SerializeField] private Camera _cam;
    [SerializeField] private Character Player;
    [SerializeField] private Button TapBt;

    [Space]
    [Header("======== For Victory")]
    [SerializeField] private Button MainBt;

    [Space]
    [Header("======== For Lose")]
    [SerializeField] private Button ReviveADBt;
    [SerializeField] private Button NoBt;
    [SerializeField] private GameObject LoseUI;

    private bool victoried = false;
    private Vector3 originalScale;

    private void Start()
    {
        originalScale = transform.localScale;

        SettingBt.onClick.AddListener(SettingBtFeature);
        ESCBt.onClick.AddListener(BackHomeBtFeature);
        SaveQuitBt.onClick.AddListener(OnSaveClick);
        MainBt.onClick.AddListener(() => OnHomeBt(MainBt));
        ReviveADBt.onClick.AddListener(() => OnReviveADClick(ReviveADBt));
        NoBt.onClick.AddListener(() => OnHomeBt(NoBt));
    }

    private void Update()
    {
        if (Player.characterType == CharacterType.BigBang && !victoried)
            StartCoroutine(WaitForWin());

        //if (Player.generalityType == GeneralityType.Planet || Player.generalityType == GeneralityType.Star)
        //{
        //    if (Player.listSatellites.Count > 0)// || Player.satellites2.Count > 0)
        //        TapBt.gameObject.SetActive(true);
        //}
        else
            TapBt.gameObject.SetActive(false);
    }

    private void OnReviveADClick(Button bt)
    {
        AudioManager.instance.PlaySoundBt(gameObject);
        OnButtonPress(bt, () =>
        {
            Time.timeScale = 1f;
            LoseUI.SetActive(false);
            StartCoroutine(ReSpawnPlayer.Instance.GoTele());
        });
    }

    public void SettingBtFeature()
    {
        AudioManager.instance.PlaySoundBt(gameObject);
        OnButtonPress(SettingBt, () =>
        {
            UISetting.SetActive(true);
            if (TutorialLogic.instance != null) TutorialLogic.instance.Set0InOther = true;
            Time.timeScale = 0;
        });
    }

    public void BackHomeBtFeature()
    {
        AudioManager.instance.PlaySoundBt(gameObject);
        if (TutorialLogic.instance != null) TutorialLogic.instance.Set0InOther = false;
        Time.timeScale = 1;
        UISetting.SetActive(false);
    }

    public void OnSaveClick()
    {
        AudioManager.instance.PlaySoundBt(gameObject);
        AudioManager.instance.StopLoopingSFX(gameObject);
        SaveManager.Instance.SavePlayerPosition(Player, _cam);
        SaveManager.Instance.SaveSatellites(Player);
        SaveManager.Instance.save.haveData = true;
        SceneManager.LoadScene(0);
    }

    //public void OnMainMenuBt()
    //{
    //    AudioManager.instance.PlaySoundBt(gameObject);
    //    OnButtonPress(MainMenuBt, () =>
    //    {
    //        LoseUI.SetActive(false);
    //        Time.timeScale = 1;
    //        StartCoroutine(ReSpawnPlayer.Instance.GoTele());
    //    });
    //}k

    public void OnHomeBt(Button bt)
    {
        AudioManager.instance.PlaySoundBt(gameObject);
        OnButtonPress(bt, () =>
        {
            SaveManager.Instance.save.haveData = false;
            SaveManager.Instance.Save();
            SceneManager.LoadScene(0);
            AudioManager.instance.StopLoopingSFX(gameObject);
            if (GameManager.instance.currentGameMode == GameMode.Survival)
            {
                float playTime = (int)(GameManager.instance.totalTimePlay - GameManager.instance.timePlay);
                AchivementManager.instance.UpdateProgress(AchivementType.TheSurvival, Mathf.FloorToInt(playTime / 60));
                if (GameManager.instance.timePlay > 0)
                {
                    AchivementManager.instance.UpdateProgress(AchivementType.Getlost, 1);
                    Debug.Log("Done GetLostAchivement");
                }
            }
            AchivementManager.instance.UpdateProgress(AchivementType.TheElder, 1);
            AchivementManager.instance.isEneterAchive = false;
        });
    }

    private IEnumerator WaitForWin()
    {
        victoried = true;
        yield return new WaitForSeconds(1f);
        GameManager.instance.ChangeGameState(GameState.Win);
    }

    void OnButtonPress(Button button, System.Action onCompleteAction)
    {
        button.transform.DOScale(originalScale * 0.9f, 0.1f).OnComplete(() =>
        {
            button.transform.DOScale(originalScale, 0.1f).OnComplete(() =>
            {
                onCompleteAction?.Invoke();
            });
        });
    }
}
