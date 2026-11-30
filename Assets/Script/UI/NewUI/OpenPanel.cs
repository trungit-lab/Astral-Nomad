using Solar;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class OpenPanel : Panel
{
    [Header("======= btn")]
    [SerializeField] Button questBtn;
    [SerializeField] Button playBtn;
    [SerializeField] Button achieBtn;
    [SerializeField] Button upBtn;

    //[Header("======== Other")]
    //[SerializeField] GameObject vfxBG;

    [Header("======== Other")]
    [SerializeField] private SkeletonGraphic _bossVisual;
    [SerializeField] private TMP_Text _currentMapTxt;

    [SerializeField] private ChapterDataConfig chapterDataConfig;
    public int currentMapIndex = 0;

    private float speedFactor = 1f;

    protected override void Start()
    {
        base.Start();

        questBtn.onClick.AddListener(OnQuestBtn);
        playBtn.onClick.AddListener(OnPlayBtn);
        achieBtn.onClick.AddListener(OnAchieBtn);
        upBtn.onClick.AddListener(OnUpBtn);
    }

    private void OnEnable()
    {
        StartCoroutine(Init());
    }

    private IEnumerator Init()
    {
        yield return null;
        currentMapIndex = SaveManager.Instance.save.mapIndex;
        var mapData = chapterDataConfig.chapterDataList.FirstOrDefault(i => i.chapterID == currentMapIndex.ToString());

        _bossVisual.skeletonDataAsset = mapData.skeletonAnimation;
        _bossVisual.Initialize(true);
        //_bossVisual.AnimationState.SetAnimation(0, "idle", true);
        // if (SaveManager.Instance.save.mapLevelIndices == null)
        // {
        //     SaveManager.Instance.save.mapLevelIndices = new List<int>();
        //     SaveManager.Instance.save.mapLevelIndices.Add(0);
        // }
        // Debug.LogWarning(SaveManager.Instance.save.mapLevelIndices.Count);
        UpdateUpState();
        int levelIndex = GetLevelIndexForMap(currentMapIndex);
        _currentMapTxt.text = $"{mapData.chapterName}\n{(levelIndex + 1):D2} / {(mapData.maxLv):D2}";
        if(StageSystem.instance.currentGameStageType == GameStageTypes.Tutorial)
            _currentMapTxt.text = $"{mapData.chapterName}\n01-0";
        
    }

    private void OnQuestBtn()
    {
        AudioManager.instance?.PlaySoundBt(gameObject);
        gameObject.SetActive(false);
        HUDSystem.Instance.Hide<OpenPanel>();
        HUDSystem.Instance.Show<QuestPanel>();
    }

    public void OnPlayBtn()
    {
        AudioManager.instance?.PlaySoundBt(gameObject);
        gameObject.SetActive(false);
        HUDSystem.Instance.Hide<OpenPanel>();
        if(StageSystem.instance.currentGameStageType != GameStageTypes.Tutorial)
        {
            HUDSystem.Instance.Show<MapPanel>();
            return;
        }
        SpawnPlanets.instance.SetBossData(chapterDataConfig.bossDefault);
        //vfxBG.SetActive(false);
        GameManager.instance.StartGame();
        //LogicNewGame();
    }

    private void OnAchieBtn()
    {
        AudioManager.instance?.PlaySoundBt(gameObject);
        gameObject.SetActive(false);
        HUDSystem.Instance.Hide<OpenPanel>();
        HUDSystem.Instance.Show<AchivementPanel>();

    }
    private void UpdateUpState()
    {
        int levelIndex = GetLevelIndexForMap(0);
        var c = upBtn.image.color;
        if(levelIndex < 3)
            c.a = 150f / 255f;
        else
            c.a = 255f / 255f;
        upBtn.image.color = c;
    }

    private void OnUpBtn()
    {
        AudioManager.instance?.PlaySoundBt(gameObject);
        int levelIndex = GetLevelIndexForMap(0);
        if(levelIndex < 3)
        {
            HUDSystem.Instance.Show<NotifyPanel>();
            string des = "Complete Level 3 in Galaxy 1 to unlock this";
            HUDSystem.Instance.GetActivePanel<NotifyPanel>().Init(des);
            return;
        }
        gameObject.SetActive(false);
        HUDSystem.Instance.Hide<OpenPanel>();
        HUDSystem.Instance.Show<UpgradePanel>();
    }

    //private void LogicNewGame()
    //{
    //    AudioManager.instance.PlayAlternatingMusic(Tags.IngameBG1, Tags.IngameBG2);
    //    GameManager.instance.ChangeGameMode(GameMode.Normal);
    //    GameManager.instance.ChangeGameState(GameState.InGame);
    //    var a = HUDSystem.Instance.Show<InGamePanel>();
    //    a.Init();
    //}

    private int GetLevelIndexForMap(int mapIndex)
    {
        var save = SaveManager.Instance.save;
        if (save.mapLevelIndices == null || mapIndex < 0 || mapIndex >= save.mapLevelIndices.Count)
            return 0;
        return save.mapLevelIndices[mapIndex];
        // return 9;
    }

    public void SetPlayBtnInteratable(bool isInteractable)
    {
        playBtn.interactable = isInteractable;
    }
}
