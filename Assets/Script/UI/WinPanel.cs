using DG.Tweening;
using Solar;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinPanel : Panel
{
    [SerializeField] Image titleImage;
    //[SerializeField] Button nextBtn;
    //[SerializeField] Button mainMenuBtn;
    //[SerializeField] Button replayBtn;
    [SerializeField] Button nextchaterBtn;
    [SerializeField] Button onmapBtn;
    [SerializeField] GameObject background;
    [SerializeField] GameObject darkMatterIcon;
    [SerializeField] TextMeshProUGUI darkMatterCount;
    [SerializeField] TextMeshProUGUI currentMapIndexText;
    [SerializeField] TextMeshProUGUI playtimeText;
    [SerializeField] TextMeshProUGUI bestplaytimeText;
    [SerializeField] TextMeshProUGUI newrecord;
    [SerializeField] private RectTransform _content;
    //[SerializeField] Player player;
    private int finalDisplayReward = 0;
    //private RectTransform nextBtnRect;
    //private RectTransform mainMenuBtnRect;
    //private RectTransform replayBtnRect;
    private RectTransform nextchaterBtnRect;
    private RectTransform onmapBtnRect;
    private RectTransform titleImageRect;
    private RectTransform darkMatterIconRect;

    private SaveState saveState;
    private float pointRate = 1;

    protected override void Awake()
    {
        base.Awake();

        //nextBtnRect = nextBtn.GetComponent<RectTransform>();
        //mainMenuBtnRect = mainMenuBtn.GetComponent<RectTransform>();
        //replayBtnRect = replayBtn.GetComponent<RectTransform>();
        nextchaterBtnRect = nextchaterBtn.GetComponent<RectTransform>();
        onmapBtnRect = onmapBtn.GetComponent<RectTransform>();
        titleImageRect = titleImage.GetComponent<RectTransform>();
        darkMatterIconRect = darkMatterIcon.GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        background.SetActive(false);

        StardushSpawner.ins.StopSpawning();// stop spawn star dust ???
        //nextBtnRect.localScale = Vector3.zero;
        //mainMenuBtnRect.localScale = Vector3.zero;
        //replayBtnRect.localScale = Vector3.zero;
        nextchaterBtnRect.localScale = Vector3.zero;
        onmapBtnRect.localScale = Vector3.zero;

        titleImageRect.localScale = Vector3.zero;
        darkMatterIconRect.localScale = Vector3.zero;
        _content.localScale = Vector3.zero;

        // calculate point and save
        saveState = SaveManager.Instance.save;
        finalDisplayReward = GameManager.instance.Player.TotalMass / 10;
        (int statValue, _) = StatToUpgradeTypes.pointRate.GetStatValue();
        if (statValue != -1) pointRate = statValue / 100f;
        
        CollectedResourcesManager.instance.SaveCollectedCurrency(true);
        //darkMatterCount.text = Mathf.RoundToInt(collectedDarkMatter * pointRate).ToString();

        UpdateUI();

        // Lấy mapIndex hiện tại
        var save = SaveManager.Instance.save;
        int currentMapIndex = Mathf.Clamp(save.mapIndex, 0, int.MaxValue);
        StartCoroutine(TweenTitleAndButton());

        var canShowNextChapter = GameData.selectedLvIndex < GetMaxLevelCountForMap(save.mapIndex) - 1
                                    && StageSystem.instance.currentGameStageType != GameStageTypes.Tutorial;
        nextchaterBtn.gameObject.SetActive(canShowNextChapter);

        if (StageSystem.instance.currentGameStageType == GameStageTypes.Tutorial) return;
        //if(save.mapLevelIndices != null && save.mapLevelIndices.Count > 0)
        //{
        //    if (SaveManager.Instance.save.selectedLvIndex < save.mapLevelIndices[currentMapIndex] ||
        //    StageSystem.instance.currentGameStageType == GameStageTypes.Tutorial)
        //        return;
        //}

        // Lấy MapPanel để sử dụng dữ liệu cấu hình và hàm StartGame

        StageSystem.instance.StopGame();

        // 1. XÁC ĐỊNH LEVEL TIẾP THEO
        int currentMapIdx = GameData.selectedMapIndex;
        int nextLvIdx = GameData.selectedLvIndex + 1;
        int maxLevelCount = GetMaxLevelCountForMap(currentMapIdx);

        // Nếu vượt quá số level của Map hiện tại, chuyển sang Map tiếp theo
        if (save.mapLevelIndices == null)
            save.mapLevelIndices = new System.Collections.Generic.List<int>();
        while (save.mapLevelIndices.Count <= currentMapIdx)
            save.mapLevelIndices.Add(0);
        if (nextLvIdx > save.mapLevelIndices[currentMapIdx])
            save.mapLevelIndices[currentMapIdx]++;
        if (nextLvIdx >= maxLevelCount && currentMapIdx < GameManager.instance.chapterDataConfig.chapterDataList.Count && currentMapIdx == save.mapIndex)
        {
            save.mapIndex++;
            nextLvIdx = 0;
        }

        //if (mapPanel != null)
        //{
        //    int currentLevelIndex = mapPanel.GetLevelIndexForMap(currentMapIndex);

        //    int maxLevelCount = mapPanel.GetMaxLevelCountForMap(currentMapIndex);
        //    mapPanel.UnlockNewLevel();            
        //    if (maxLevelCount > 0 && currentLevelIndex >= maxLevelCount - 1)
        //    {
        //        mapPanel.UnlockNewMap();
        //    }
        //}

        if (save.mapLevelIndices == null)
            save.mapLevelIndices = new System.Collections.Generic.List<int>();
        int mapIdx = Mathf.Clamp(save.mapIndex, 0, Mathf.Max(0, save.mapLevelIndices.Count - 1));
        if (save.mapLevelIndices.Count == 0)
            save.mapLevelIndices.Add(0);
        if (mapIdx >= save.mapLevelIndices.Count)
        {

            int toAdd = (mapIdx - save.mapLevelIndices.Count) + 1;
            for (int i = 0; i < toAdd; i++)
                save.mapLevelIndices.Add(0);
        }
        // save.mapLevelIndices[mapIdx]++;
        SaveManager.Instance.Save();
    }

    private void UpdateUI()
    {
        var save = SaveManager.Instance.save;
        var currentMapIndex = save.mapIndex;

        var mapData = GameManager.instance.chapterDataConfig.chapterDataList.FirstOrDefault(i => i.chapterID == currentMapIndex.ToString());

        var levelIndex = GameData.selectedLvIndex + 1;
        currentMapIndexText.text = $"{(levelIndex):D2} / {(mapData.maxLv):D2}";
        if (StageSystem.instance.currentGameStageType == GameStageTypes.Tutorial)
            currentMapIndexText.text = $"{mapData.chapterName}\n01-0";


        float currentTime = StageSystem.instance.playTimer;
        Debug.Log(currentTime + "<color=red>time in win panel!</color>");
        if (playtimeText != null)
        {
            playtimeText.text = FormatTime(currentTime);
        }

       
        string levelKey = $"Galaxy_{save.mapIndex}_Level_{save.selectedLvIndex}";
        float bestTime = save.GetBestTime(levelKey);

        bool isNewRecord = false;

        // Nếu chưa có kỷ lục (bestTime = 0) hoặc thời gian mới nhanh hơn kỷ lục cũ
        if (bestTime <= 0 || currentTime < bestTime)
        {
            isNewRecord = true;
            save.SetBestTime(levelKey, currentTime);
            bestTime = currentTime;
            // Sau khi gọi UpdateUI, hãy nhớ gọi SaveManager.Instance.Save() để lưu vào file
        }


        if (newrecord != null)
        {
            newrecord.gameObject.SetActive(isNewRecord);
        }

        // Hiển thị Best Time
        if (bestplaytimeText != null)
        {
            bestplaytimeText.text = $"Best: {FormatTime(bestTime)}";
        }

  
        int collectedDarkMatter = CollectedResourcesManager.instance.CollectedDarkMatter;
        int totalReward = Mathf.RoundToInt(collectedDarkMatter * pointRate);
        CalculateFinalReward();
        Debug.Log(finalDisplayReward.ToString());
        if (darkMatterCount != null)
        {
            darkMatterCount.text = finalDisplayReward.ToString();
        }
    }

    // Hàm hỗ trợ format thời gian thành 00:00
    private string FormatTime(float timeInSeconds)
    {
        if (timeInSeconds <= 0) return "00:00";
        int minutes = Mathf.FloorToInt(timeInSeconds / 60);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }


  
    private void Start()
    {
        //nextBtn.onClick.AddListener(OnNext);
        //mainMenuBtn.onClick.AddListener(OnMainMenu);
        //replayBtn.onClick.AddListener(OnReplay);
        nextchaterBtn.onClick.AddListener(OnNextChapter);
        onmapBtn.onClick.AddListener(OnMap);

    }

    private IEnumerator TweenTitleAndButton()
    {
        yield return new WaitForSeconds(0.7f);
        background.SetActive(true);
        titleImageRect.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);

        darkMatterIconRect.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);

        //yield return new WaitForSeconds(0.1f);
        //nextBtnRect.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);

        //yield return new WaitForSeconds(0.1f);
        //mainMenuBtnRect.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);

        //yield return new WaitForSeconds(0.1f);
        //replayBtnRect.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
        nextchaterBtnRect.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
        onmapBtnRect.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
        _content.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
    }

    //private void OnNext()
    //{
    //    OnMainMenu();
    //}

    //private void OnMainMenu()
    //{
    //    // music and game state
    //    AudioManager.instance.PlayAlternatingMusic(Tags.IngameBG1, Tags.IngameBG2);
    //    GameManager.instance.ChangeGameState(GameState.Menu);

    //    // open main menu
    //    //HUDSystem.Instance.Show<OpenPanel>();
    //    SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    //    // hide this panel and in game panel
    //    this.Hide();
    //}

    private void OnNextChapter()
    {
        int currentMapIdx = GameData.selectedMapIndex;
        int maxLevelCount = GetMaxLevelCountForMap(currentMapIdx);

        if (GameData.selectedLvIndex < maxLevelCount - 1)
            GameData.selectedLvIndex++;
        else
            GameData.selectedLvIndex = 0;
        AudioManager.instance.PlayAlternatingMusic(Tags.IngameBG1, Tags.IngameBG2);
        GameData.InGame = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        this.Hide();
    }

    public int GetMaxLevelCountForMap(int mapIndex)
    {
        return GameManager.instance.chapterDataConfig.chapterDataList[mapIndex].maxLv;
    }


    private void OnMap()
    {
        AudioManager.instance.PlayAlternatingMusic(Tags.IngameBG1, Tags.IngameBG2);
        GameManager.instance.ChangeGameState(GameState.Menu);
        // open map panel
        // HUDSystem.Instance.Show<MapPanel>();
        gameObject.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        this.Hide();
    }


    private void CalculateFinalReward()
    {

        int rawAmount = StageSystem.instance.finalSessionDarkMatter;


        float multiplier = 1f;
        var stat = StatToUpgradeTypes.pointRate.GetStatValue();

    
        if (stat.Item1 > 0) multiplier = stat.Item1 / 100f;
        else multiplier = 1f; // Mặc định x1 nếu chưa nâng cấp


        //finalDisplayReward = Mathf.RoundToInt(rawAmount * multiplier);


        Debug.Log($"[FIXED REWARD] Gốc: {rawAmount} | Hệ số: {multiplier} | Kết quả: {finalDisplayReward}");


        //if (darkMatterCount != null)
        //{
        //    darkMatterCount.text = finalDisplayReward.ToString();
        //}

       
        //SaveManager.Instance.save.ownedDarkMatter += finalDisplayReward;
        //SaveManager.Instance.Save();
    }
    private void OnReplay()
    {
        //// Reset everything
        //AudioManager.instance.PlayAlternatingMusic(Tags.IngameBG1, Tags.IngameBG2);
        //GameManager.instance.ChangeGameState(GameState.InGame);
        //var a = HUDSystem.Instance.Show<InGamePanel>();
        //a.Init(player);
        //player.UpdateStats();
        //player.joystick = a.joystick;
        //player.TapBt = a.consumeBtn;

        //// Apply Upgrade
        //ApplyUpgrade();

        //this.Hide();
    }

    private void ApplyUpgrade()
    {

    }
}
