using DG.Tweening;
using Solar;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LosePanel : Panel
{
    [SerializeField] Image titleImage;
    [SerializeField] TextMeshProUGUI currentMapIndexText;
    //[SerializeField] Button mainMenuBtn;
    [SerializeField] GameObject background;
    [SerializeField] GameObject darkMatterIcon;
    [SerializeField] TextMeshProUGUI darkMatterCount;
    [SerializeField] Button replayBtn;
    [SerializeField] Button onmapBtn;
    [SerializeField] private RectTransform _rewardParent;
    private RectTransform onmapBtnRect;
    private RectTransform replayBtnRect;
    private RectTransform mainMenuBtnRect;
    private RectTransform titleImageRect;
    private RectTransform darkMatterIconRect;
    private int finalDisplayReward = 0;
    private float pointRate = 1f;

    protected override void Awake()
    {
        base.Awake();

        //mainMenuBtnRect = mainMenuBtn.GetComponent<RectTransform>();
        replayBtnRect = replayBtn.GetComponent<RectTransform>();
        titleImageRect = titleImage.GetComponent<RectTransform>();
        darkMatterIconRect = darkMatterIcon.GetComponent<RectTransform>();
        onmapBtnRect = onmapBtn.GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        background.SetActive(false);
        //mainMenuBtnRect.localScale = Vector3.zero;
        titleImageRect.localScale = Vector3.zero;
        darkMatterIconRect.localScale = Vector3.zero;
        replayBtnRect.localScale = Vector3.zero;
        onmapBtnRect.localScale = Vector3.zero;
        _rewardParent.localScale = Vector3.zero;
        StardushSpawner.ins.StopSpawning();

        // calculate point and save
        SaveState saveState = SaveManager.Instance.save;
        finalDisplayReward = GameManager.instance.Player.TotalMass / 20;

        //if (DataFields.upgradeStats[StatToUpgradeTypes.pointRate][saveState.pointRateUpgradeLv] != null)
        //    pointRate = DataFields.upgradeStats[StatToUpgradeTypes.pointRate][saveState.pointRateUpgradeLv];
        //if (currentMapIndexText != null)
        //{
        //    currentMapIndexText.text = $"GALAXY {saveState.mapIndex + 1} - {saveState.selectedLvIndex + 1}";
        //}
        //(int statValue, _) = StatToUpgradeTypes.pointRate.GetStatValue();
        //if (statValue != null) pointRate = statValue / 100f;
        UpdateUI();
        // save and show text
        CollectedResourcesManager.instance.SaveCollectedCurrency(false);
        //darkMatterCount.text = Mathf.RoundToInt(collectedDarkMatter * pointRate).ToString();
        //darkMatterCount.text = collectedDarkMatter.ToString();

        StartCoroutine(TweenTitleAndButton());

    }

    protected override void Start()
    {
        base.Start();
        //mainMenuBtn.onClick.AddListener(OnMainMenu);
        replayBtn.onClick.AddListener(OnReplay);
        onmapBtn.onClick.AddListener(OnMainMenu);
    }

    private IEnumerator TweenTitleAndButton()
    {
        yield return new WaitForSeconds(0.7f);
        background.SetActive(true);
        titleImageRect.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);

        darkMatterIconRect.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);

        mainMenuBtnRect.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);

        replayBtnRect.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack); // Hiệu ứng nút Replay

        onmapBtnRect.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack); // Hiệu ứng nút Replay

        _rewardParent.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack); // Hiệu ứng nút Replay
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


        float currentTime = StageSystem.instance.gameTimer;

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

        int collectedDarkMatter = CollectedResourcesManager.instance.CollectedDarkMatter;
        int totalReward = Mathf.RoundToInt(collectedDarkMatter * pointRate);
        CalculateFinalReward();
        Debug.Log(finalDisplayReward.ToString());
        if (darkMatterCount != null)
        {
            darkMatterCount.text = finalDisplayReward.ToString();
        }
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


        // The reward is credited once, by CollectedResourcesManager.SaveCollectedCurrency(false)
        // (TotalMass / 20, the number shown here). Adding it here as well paid it twice.
    }

    private void OnReplay()
    {
        var save = SaveManager.Instance.save;
        GameData.InGame = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        this.Hide();
    }

    private void OnMainMenu()
    {
        // music and game state
        AudioManager.instance.PlayAlternatingMusic(Tags.IngameBG1, Tags.IngameBG2);
        GameManager.instance.ChangeGameState(GameState.Menu);

        // open main menu
        HUDSystem.Instance.Show<OpenPanel>();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        // hide this panel and in game panel
        this.Hide();
    }
}
