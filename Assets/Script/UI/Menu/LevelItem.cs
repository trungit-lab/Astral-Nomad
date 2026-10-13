using System.Collections.Generic;
using Solar;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelItem : MonoBehaviour
{
    private int levelIndex;
    private int starCount = 0;
    private bool isLocked;

    [Header("------- UI -------")]
    [SerializeField] private Button playBtn;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private GameObject lightImage;
    [SerializeField] private GameObject lineConnectVfx;
    [SerializeField] private TextMeshProUGUI levelText;
    [Header("------- Sprite -------")]
    [SerializeField] private Sprite lockedSprite;
    [SerializeField] private Sprite unlockedSprite;
    public bool isBossLv{get;set;}
    void Start()
    {
        playBtn.onClick.AddListener(PlayBtnOnClick);
    }

    public void Init(int index, int stars, bool locked, Color lineColor ,bool isBoss = false)
    {
        levelIndex = index;
        starCount = stars;
        isLocked = locked;
        isBossLv = isBoss;
        playBtn.interactable = !isLocked;
        if(isLocked)
            levelText.color = ColorUtility.TryParseHtmlString("#3CA1FF", out var c) ? c : Color.white;
        else
            levelText.color = Color.white;
        LighConnect lineConnect = this.gameObject.GetComponent<LighConnect>();
        if(lineConnect != null)
        {
            lineConnect.Init(isLocked, lineColor);
        }
        if(!isBossLv)
            UpdateUI();
        else
            lineConnectVfx.SetActive(!isLocked);
    }
    void UpdateUI()
    {
        if (isLocked)
            backgroundImage.sprite = lockedSprite;
        else
            backgroundImage.sprite = unlockedSprite;
        lightImage.SetActive(!isLocked);
        lineConnectVfx.SetActive(!isLocked);
    }
    public void PlayBtnOnClick()
    {
        var mapData = HUDSystem.Instance.GetActivePanel<MapPanel>();
        if(mapData == null)
        {
            Debug.LogWarning("BossData is null");
            return;
        }
        if (isBossLv)
        {
            var bossObj = mapData.chapterDataConfig.chapterDataList[mapData.selectedMapIndex].finalBossData;

            if(bossObj != null)
                SpawnPlanets.instance.SetBossData(bossObj);
            else
                SpawnPlanets.instance.SetBossData(mapData.chapterDataConfig.bossDefault);
        }
        else
        {
            int chapterLenght = mapData.chapterDataConfig.chapterDataList[mapData.selectedMapIndex].chapterphase.Length;
            for(int i = 0; i < chapterLenght; i++)
            {
                var phase = mapData.chapterDataConfig.chapterDataList[mapData.selectedMapIndex].chapterphase[i];
                if(levelIndex >= phase.startLv && levelIndex <= phase.endLv)
                {
                    if(phase.bossData == null)
                    {
                        SpawnPlanets.instance.SetBossData(mapData.chapterDataConfig.bossDefault);
                        break;
                    }
                    SpawnPlanets.instance.SetBossData(phase.bossData);
                    break;
                }
            }
            
        }
        GameData.selectedLvIndex = levelIndex;
        HUDSystem.Instance.GetActivePanel<MapPanel>().StartGame();
    }

    
}
