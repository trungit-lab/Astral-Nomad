using Solar;
using Spine.Unity;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapPanel : Panel
{
    [Header("------- UI -------")]
    [SerializeField] Button settingBtn;
    [SerializeField] Button backBtn;
    [SerializeField] Button nextMapBtn;
    [SerializeField] Button prevMapBtn;
    [SerializeField] List<Button> mapButtons = new List<Button>();
    [SerializeField] Sprite lockedMapSprite;
    [SerializeField] Sprite selectedSprite;
    [SerializeField] Sprite unselectedSprite;   
    [SerializeField] Image BGPanel;
    [SerializeField] Image cloud;
    [SerializeField] GameObject starFx;
    [SerializeField] private SkeletonGraphic bossAnimation;
    [SerializeField] private TextMeshProUGUI bossNameTxt;
    [SerializeField] private TextMeshProUGUI mapNameTxt;

    [Space]
    [Header("------- Systems -------")]
    //[SerializeField] Player player;
    //[SerializeField] GameObject vfxBG;
    [SerializeField] GameObject[] BG;
    [SerializeField] Transform levelParent;
    public List<LevelItem> levelItems = new List<LevelItem>();
    public ChapterDataConfig chapterDataConfig;
    public int currentLevelIndex;
    public int currentMapIndex;
    public int selectedMapIndex{ get; set; }

    protected override void Awake()
    {
        base.Awake();
        settingBtn.onClick.AddListener(() =>
        {
            AudioManager.instance?.PlaySoundBt(gameObject);
            HUDSystem.Instance.Show<SettingPanel>();
        });
        backBtn.onClick.AddListener(OnBackBtn);
        InitializeMapButtonListeners();
        nextMapBtn.onClick.AddListener(OnNextMap);
        prevMapBtn.onClick.AddListener(OnPreviousMap);
        // ResetMapIndex();
    }
    private void OnEnable()
    {
        Initialize();
    }
    void Initialize()
    {
        EnsureMapLevelListSize();
        // Load level index and map index from save state
        currentMapIndex = Mathf.Clamp(SaveManager.Instance.save.mapIndex, 0, chapterDataConfig.chapterDataList.Count - 1);
        if(currentMapIndex >= chapterDataConfig.chapterDataList.Count - 1)
            currentMapIndex = chapterDataConfig.chapterDataList.Count - 1;
        selectedMapIndex = currentMapIndex;
        GameData.selectedMapIndex = selectedMapIndex;
        currentLevelIndex = GetLevelIndexForMap(selectedMapIndex);
        //vfxBG.SetActive(false);
        BuildLevelItemsForSelectedMap();
        UpdateMapButtonStates();
        UpdateBGPanelSprite();
        InitializeBossUI();
    }
    private void OnBackBtn()
    {
        AudioManager.instance?.PlaySoundBt(gameObject);
        //vfxBG.SetActive(true);
        HUDSystem.Instance.Show<OpenPanel>();
        HUDSystem.Instance.Hide<MapPanel>();
    }
    public void StartGame()
    {
        AudioManager.instance?.PlaySoundBt(gameObject);
        gameObject.SetActive(false);
        //vfxBG.SetActive(false);
        //BG[selectedMapIndex].SetActive(true);
        //GameManager.instance.ActiveBGMap(selectedMapIndex);
        GameManager.instance.StartGame();
        HUDSystem.Instance.Hide<MapPanel>();
    }
    public void InitializeBossUI()
    {
        bossAnimation.skeletonDataAsset =  chapterDataConfig.chapterDataList[selectedMapIndex].skeletonAnimation;
        bossAnimation.Initialize(true);
        bossNameTxt.text = chapterDataConfig.chapterDataList[selectedMapIndex].bossName;
        // bossAnimation.AnimationState.SetAnimation(0, AnimationState.Idle, true);
    }
    private void InitializeMapButtonListeners()
    {
        for (int i = 0; i < mapButtons.Count; i++)
        {
            int index = i;
            mapButtons[i].onClick.AddListener(() => OnSelectMap(index));
        }
    }
    private void OnSelectMap(int index)
    {
        if (index > currentMapIndex || index < 0 || index >= chapterDataConfig.chapterDataList.Count)
            return;

        AudioManager.instance?.PlaySFX(Tags.SelectSystem, gameObject);
        selectedMapIndex = index;
        currentLevelIndex = GetLevelIndexForMap(selectedMapIndex);
        SaveManager.Instance.save.mapIndex = Mathf.Max(SaveManager.Instance.save.mapIndex, selectedMapIndex);
        SaveManager.Instance.Save();
        InitializeBossUI();
        BuildLevelItemsForSelectedMap();
        UpdateMapButtonStates();
        UpdateBGPanelSprite();
        GameData.selectedMapIndex = selectedMapIndex;
    }
    private void BuildLevelItemsForSelectedMap()
    {
        if (selectedMapIndex < 0 || selectedMapIndex >= chapterDataConfig.chapterDataList.Count)
            return;
        levelItems.Clear();

        var mapData = chapterDataConfig.chapterDataList.FirstOrDefault(i => i.chapterID == selectedMapIndex.ToString());

        foreach (Transform child in levelParent)
        {
            LevelItem item = child.GetComponent<LevelItem>();
            if (item != null)
                levelItems.Add(item);
        }
        for (int i = 0; i < levelItems.Count; i++)
        {
            bool locked = i > currentLevelIndex;
            levelItems[i].Init(i, 0, locked, mapData.lineColor, i == levelItems.Count - 1);
        }
    }
    private void EnsureMapLevelListSize()
    {
        var save = SaveManager.Instance.save;
        if (save.mapLevelIndices == null)
            save.mapLevelIndices = new List<int>();

        while (save.mapLevelIndices.Count < chapterDataConfig.chapterDataList.Count)
            save.mapLevelIndices.Add(0);

        if (save.mapLevelIndices.Count > chapterDataConfig.chapterDataList.Count)
            save.mapLevelIndices.RemoveRange(chapterDataConfig.chapterDataList.Count, save.mapLevelIndices.Count - chapterDataConfig.chapterDataList.Count);
    }
    public int GetLevelIndexForMap(int mapIndex)
    {
        var save = SaveManager.Instance.save;
        if (save.mapLevelIndices == null || mapIndex < 0 || mapIndex >= save.mapLevelIndices.Count)
            return 0;
        return save.mapLevelIndices[mapIndex];
        // return 9;
    }
    private void SetLevelIndexForMap(int mapIndex, int levelIndex)
    {
        var save = SaveManager.Instance.save;
        EnsureMapLevelListSize();
        if (mapIndex < 0 || mapIndex >= save.mapLevelIndices.Count)
            return;
        save.mapLevelIndices[mapIndex] = Mathf.Max(levelIndex, save.mapLevelIndices[mapIndex]);
    }
    private void UpdateMapButtonStates()
    {
        int maxAvailableIndex = Mathf.Min(currentMapIndex, chapterDataConfig.chapterDataList.Count - 1, mapButtons.Count - 1);

        for (int i = 0; i < mapButtons.Count; i++)
        {
            var button = mapButtons[i];
            var image = button.GetComponent<Image>();
            bool unlocked = i <= maxAvailableIndex;

            button.interactable = unlocked;

            if (image == null)
                continue;

            if (!unlocked)
            {
                image.sprite = lockedMapSprite;
            }
            else
            {
                image.sprite = i == selectedMapIndex ? selectedSprite : unselectedSprite;
            }
        }
    }
    
    private void UpdateBGPanelSprite()
    {
        mapNameTxt.text = chapterDataConfig.chapterDataList[selectedMapIndex].chapterName;
        if (BGPanel == null || chapterDataConfig.chapterDataList == null || chapterDataConfig.chapterDataList.Count == 0)
            return;
        int spriteIndex = Mathf.Clamp(selectedMapIndex, 0, chapterDataConfig.chapterDataList.Count - 1);
        if (spriteIndex < chapterDataConfig.chapterDataList.Count && chapterDataConfig.chapterDataList[spriteIndex].background != null)
        {
            BGPanel.sprite = chapterDataConfig.chapterDataList[spriteIndex].background;
        }
        cloud.material = chapterDataConfig.chapterDataList[spriteIndex].cloudMat;
        if(starFx == null)
            starFx = Instantiate(chapterDataConfig.chapterDataList[spriteIndex].fxStar, cloud.transform.parent);
        else
        {
            Destroy(starFx);
            starFx = Instantiate(chapterDataConfig.chapterDataList[spriteIndex].fxStar, cloud.transform.parent);
        }
    }
    private void OnNextMap()
    {
        int maxSelectableIndex = Mathf.Min(currentMapIndex, chapterDataConfig.chapterDataList.Count - 1, mapButtons.Count - 1);
        if (maxSelectableIndex < 0)
            return;

        selectedMapIndex++;
        if (selectedMapIndex > maxSelectableIndex)
            selectedMapIndex = 0; // wrap around

        currentLevelIndex = GetLevelIndexForMap(selectedMapIndex);
        OnSelectMap(selectedMapIndex);
    }
    private void OnPreviousMap()
    {
        int maxSelectableIndex = Mathf.Min(currentMapIndex, chapterDataConfig.chapterDataList.Count - 1, mapButtons.Count - 1);
        if (maxSelectableIndex < 0)
            return;

        selectedMapIndex--;
        if (selectedMapIndex < 0)
            selectedMapIndex = maxSelectableIndex; 

        currentLevelIndex = GetLevelIndexForMap(selectedMapIndex);
        OnSelectMap(selectedMapIndex);
    }
    
    public void ResetMapIndex()
    {
        currentMapIndex = 0;
        SaveManager.Instance.save.mapIndex = 0;
        
        if (SaveManager.Instance.save.mapLevelIndices != null)
        {
            for (int i = 0; i < SaveManager.Instance.save.mapLevelIndices.Count; i++)
            {
                SaveManager.Instance.save.mapLevelIndices[i] = 0;
            }
        }
        
        SaveManager.Instance.Save();
        Initialize();
    }
    public int GetMaxLevelCountForMap(int mapIndex)
    {
        return chapterDataConfig.chapterDataList[mapIndex].maxLv;
    }
}
