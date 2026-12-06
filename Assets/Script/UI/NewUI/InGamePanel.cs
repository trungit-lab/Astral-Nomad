using System;
using System.Collections.Generic;
using DG.Tweening;
using Solar;
using System.Linq;
using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class InGamePanel : Panel
{
    [Header("=== Other")]
    public Button consumeBtn;
    [SerializeField] Button settingBtn;
    [SerializeField] Image highlightBtn;
    [SerializeField] TextMeshProUGUI timeTxt;
    public Joystick joystick;
    [SerializeField] DataForMode data;

    [Header("==== Info Player")]
    [SerializeField] TextMeshProUGUI massTxt;
    [SerializeField] Image fillMass;

    [SerializeField] private GameObject notiShield;
    [SerializeField] TextMeshProUGUI shieldTxt;
    [SerializeField] Image fillShield;
    [SerializeField] TextMeshProUGUI healthTxt;
    [SerializeField] Image fillHealth;

    [SerializeField] Image imagePlayer;
    // public SerializedDictionary<int, GameObject> CharacterInfos = new();

    [SerializeField] TextMeshProUGUI airSpacetxt;
    [SerializeField] TextMeshProUGUI plantTxt;

    [SerializeField] List<ListPlanetUI> _planetUIs = new(2);

    [SerializeField] private SpotlightEffect spotlightEffect;
    public SpotlightEffect SpotlightEffect => spotlightEffect;

    private int currentMass;
    private float currentTime;
    [SerializeField]
    private Player player;

    private float maxTimeInSecond = 3600;
    public TMP_Text tutorialText;
    public GameObject tutorialPanel;
    [Header("==== Boss Warning ====")]
    [SerializeField] private GameObject bossWarning;
    [SerializeField] private Image warningImg;
    [SerializeField] private TextMeshProUGUI bossName;    
    [SerializeField] private RectTransform warningPos;
    [SerializeField] private float borderOffset = 50f; 
    [Header("==== Skill Selected ====")]
    [SerializeField] private Transform skillParent;
    [SerializeField] private SkillUIItem skillPref;
    private List<SkillUIItem> listSkillSelected = new List<SkillUIItem>();
    private BaseBoss currentBoss;
    private Camera mainCamera;
    private Canvas canvas;
    protected override void Awake()
    {
        base.Awake();
        player = GameManager.instance.Player;
    }
    protected override void Start()
    {
        base.Start();

        //currentTime = data.TimePlay;
        currentTime = 0;
        consumeBtn.onClick.AddListener(OnCosumeBtn);
        settingBtn.onClick.AddListener(OnSettingBtn);
        if (player != null)
        {
            player.onSatteliteChange += UpdateListPlanet;
            player.onHpChanged += HealthBarUpdate;
        }
        if(StageSystem.instance.currentGameStageType == GameStageTypes.Tutorial)
        {
            highlightBtn.gameObject.SetActive(true);
            highlightBtn.DOFade(0f, 0.5f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
        }else
        {
            highlightBtn.gameObject.SetActive(false);
        }

        mainCamera = Camera.main;
        canvas = GetComponentInParent<Canvas>();
        if (warningPos != null)
        {
            warningPos.GetComponent<Image>()?.DOFade(0f, 0.4f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
            warningPos.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        SetShieldUI(false);
    }

    private void OnDestroy()
    {
        if (player != null)
        {
            player.onSatteliteChange -= UpdateListPlanet;
            player.onHpChanged -= HealthBarUpdate;
        }
    }


    public void UpdateListPlanet()
    {
        int i = 0;
        var satelliteCount = player.listSatellites.Count;

        for (; i < player.TotalUnit; i++)
        {
            _planetUIs[i].Init(i < satelliteCount ? player.listSatellites[i] : null);
            _planetUIs[i].gameObject.SetActive(true);
        }

        for (; i < _planetUIs.Count; i++)
        {
            _planetUIs[i].gameObject.SetActive(false);
        }

        plantTxt.text = player.listSatellites.Count.ToString() + "/" + player.TotalUnit;
    }


    private void OnCosumeBtn()
    {
        player?.AbsorbCharacterMin();
        highlightBtn?.DOKill();
        highlightBtn.gameObject.SetActive(false);
    }

    private void OnSettingBtn()
    {
        AudioManager.instance?.PlaySoundBt(gameObject);
        HUDSystem.Instance.Show<SettingPanel>();
        GameManager.instance.ChangeGameState(GameState.Pause);
    }

    private void Update()
    {
        SetTimeUI();
        SetNumberAirSpaceUI();
    }
    void FixedUpdate()
    {
        UpdateBossWarningPosition();
        
    }

    internal void SetEvoluSlider(long currentMass, long massNeededEvolution)
    {
        float targetFillAmount = (float)currentMass / massNeededEvolution;
        DOTween.To(() => fillMass.fillAmount, x => fillMass.fillAmount = x, targetFillAmount, 0.5f);
    }

    internal void SetMassTxt(int mass, int nextTypeMass)
    {
        float duration = 0;
        if (mass - currentMass == 1)
            duration = 0;
        else
            duration = 1;
        SetEvoluSlider(mass, nextTypeMass);
        DOTween.To(() => currentMass, x => currentMass = x, mass, duration)
            .OnUpdate(() =>
            {
                massTxt.text = currentMass.ToString() + "/" + nextTypeMass.ToString();
            });
    }

    internal void SetImagePLayer()
    {
        imagePlayer.sprite = player.spriteRenderer.sprite;
    }

    internal void SetNumberAirSpaceUI()
    {
        airSpacetxt.text = player.GetNumberSpace().ToString();
    }

    public void SetShieldUI(bool active)
    {
        notiShield.SetActive(active);
    }

    private void SetTimeUI()
    {
        // COUNT DOWN CODE
        //if (currentTime > 0)
        //{
        //    currentTime -= Time.deltaTime;
        //    if (currentTime < 0) currentTime = 0;

        //    int minutes = Mathf.FloorToInt(currentTime / 60);
        //    int seconds = Mathf.FloorToInt(currentTime % 60);
        //    timeTxt.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        //}

        // COUNT UP CODE
        if (currentTime < maxTimeInSecond)
        {
            currentTime += Time.deltaTime;
            if (currentTime > maxTimeInSecond) currentTime = maxTimeInSecond;

            int minutes = Mathf.FloorToInt(currentTime / 60);
            int seconds = Mathf.FloorToInt(currentTime % 60);
            timeTxt.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    internal void Init()
    {
        // Initialize health bar
        if (player != null && fillHealth != null)
        {
            float initialFillAmount = player.MaxHp > 0 ? player.CurrentHp / player.MaxHp : 1f;
            fillHealth.fillAmount = initialFillAmount;
            HealthBarUpdate(player.CurrentHp, player.MaxHp);
        }

        player.UpdateStats();
        player.joystick = joystick;
        player.TapBt = consumeBtn;
    }

    public void ShiedBarUpdate(float value, string valueTxt)
    {
        fillShield.fillAmount = value;
        shieldTxt.text = valueTxt;
    }

    public void HealthBarUpdate(float currentHp, float maxHp)
    {
        if (fillHealth != null)
        {
            float targetFillAmount = maxHp > 0 ? currentHp / maxHp : 0f;
            DOTween.To(() => fillHealth.fillAmount, x => fillHealth.fillAmount = x, targetFillAmount, 0.5f);
        }

        if (healthTxt != null)
        {
            healthTxt.text = $"{(int)currentHp}/{(int)maxHp}";
        }
    }

    public void UpdatePlanetsUI(int index, float currentHp, float maxHP, float currentXP, float maxXP)
    {
        _planetUIs[index].UpdateUI(currentHp, maxHP, currentXP, maxXP);
    }

    public void StartBossCutScene()
    {
        StartCoroutine(BossCutScene());
    }
    public void AddSkillUI(int lv,BaseBuff baseBuff)
    {
        if (!IsHasBuffType(baseBuff.id))
        {
            var skillItem = Instantiate(skillPref,skillParent);
            var skill = skillItem.GetComponent<SkillUIItem>();
            if(skill != null)
            {
                skill.Init(lv,baseBuff);        
                listSkillSelected.Add(skill);
            }
        }
        else
        {
            SkillUIItem item = GetSkillSelected(listSkillSelected,baseBuff.id);
            if(item != null)
            {
                item.UpdateLvTxt(lv);
            }
        }
    }
    private bool IsHasBuffType(string buffName)
    {
        return listSkillSelected.Any(b => b.skillId == buffName);
    }
    private SkillUIItem GetSkillSelected(List<SkillUIItem> listSkill,string id)
    {
        return listSkill.FirstOrDefault(s => s.skillId == id);
    }


    IEnumerator BossCutScene()
    {
        BaseBoss boss = FindFirstObjectByType<BaseBoss>();
        if (boss == null || player == null)
        {
            yield break;
        }

        var cam = Camera.main;
        if (cam == null)
        {
            yield break;
        }
        CameraFollow cameraFollow = cam.GetComponent<CameraFollow>();
        if (cameraFollow == null)
        {
            yield break;
        }
        //change player to idle
        consumeBtn.gameObject.SetActive(false);
        player.velocity = Vector2.zero;
        player.externalVelocity = Vector2.zero;
        player.rb.linearVelocity = Vector2.zero;
        joystick.ForceReset();
        joystick.gameObject.SetActive(false);
        //get position boss to move cam
        float currentOrthSize = cam.orthographicSize;
        float targetSize = 15;
        Vector3 playerPosition = player.tf.position;
        Vector3 currentCameraPosition = cam.transform.position;
        Vector3 cameraOffset = currentCameraPosition - playerPosition;
        Vector3 targetCameraPosition = playerPosition + cameraOffset;
        cameraFollow.enabled = false;
        float scale = boss.transform.localScale.x; 
        Vector3 bossCameraPosition = boss.transform.position + Vector3.down * 4f * scale;
        bossCameraPosition.z = cam.transform.position.z;
        float moveDuration = 2f;         
        cam.transform.DOMove(bossCameraPosition, moveDuration).SetEase(Ease.InOutQuad);
        cam.DOOrthoSize(targetSize, moveDuration).SetEase(Ease.InOutQuad);

        yield return new WaitForSeconds(moveDuration);
        warningImg.DOFade(0f, 0.3f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
        if (bossWarning != null)
        {
            bossWarning.SetActive(true);
            if (bossName != null && boss.Character != null)
            {
                bossName.text = boss.Character.stats.objectName;
            }
        }
        yield return new WaitForSeconds(3f);
        cam.transform.DOMove(targetCameraPosition, moveDuration).SetEase(Ease.InOutQuad);
        cam.DOOrthoSize(currentOrthSize, moveDuration).SetEase(Ease.InOutQuad);
        yield return new WaitForSeconds(moveDuration/2);
        bossWarning.SetActive(false);
        yield return new WaitForSeconds(moveDuration/2);
        consumeBtn.gameObject.SetActive(true);
        joystick.gameObject.SetActive(true);
        cameraFollow.enabled = true;
    }

    private void UpdateBossWarningPosition()
    {
        if (currentBoss == null || !currentBoss.gameObject.activeInHierarchy)
        {
            currentBoss = FindFirstObjectByType<BaseBoss>();
        }

        if (currentBoss == null || warningPos == null || mainCamera == null || canvas == null)
        {
            if (warningPos != null)
            {
                warningPos.gameObject.SetActive(false);
            }
            return;
        }

        Vector3 bossWorldPos = currentBoss.transform.position;
        Vector3 bossScreenPos = mainCamera.WorldToScreenPoint(bossWorldPos);

        bool isBossOnScreen = bossScreenPos.x >= 0 && bossScreenPos.x <= Screen.width &&
                              bossScreenPos.y >= 0 && bossScreenPos.y <= Screen.height &&
                              bossScreenPos.z > 0;

        if (isBossOnScreen)
        {
            warningPos.gameObject.SetActive(false);
            return;
        }
        warningPos.gameObject.SetActive(true);
        Vector3 cameraWorldPos = mainCamera.transform.position;
        Vector3 directionWorld = (bossWorldPos - cameraWorldPos).normalized;
        Vector3 cameraCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
        Vector3 directionScreen = mainCamera.WorldToScreenPoint(cameraWorldPos + directionWorld) - cameraCenter;
        directionScreen.z = 0; 
        directionScreen.Normalize();
        
        Vector3 direction = directionScreen;
        if (bossScreenPos.z > 0) 
        {
            direction = (bossScreenPos - cameraCenter).normalized;
            direction.z = 0;
        }

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        warningPos.rotation = Quaternion.Euler(0, 0, angle + 90 ); 

        float screenWidth = Screen.width;
        float screenHeight = Screen.height;
        
        Vector3 edgePosition = cameraCenter;
        
        float halfWidth = screenWidth / 2f - borderOffset;
        float halfHeight = screenHeight / 2f - borderOffset;
        
        float t;
        
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            if (direction.x > 0)
            {
                t = halfWidth / direction.x;
            }
            else
            {
                t = -halfWidth / direction.x;
            }
        }
        else
        {
            if (direction.y > 0)
            {
                t = halfHeight / direction.y;
            }
            else
            {
                t = -halfHeight / direction.y;
            }
        }
        
        edgePosition = cameraCenter + direction * t;
        
        edgePosition.x = Mathf.Clamp(edgePosition.x, borderOffset, screenWidth - borderOffset);
        edgePosition.y = Mathf.Clamp(edgePosition.y, borderOffset, screenHeight - borderOffset);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            edgePosition,
            canvas.worldCamera,
            out Vector2 localPoint);

        warningPos.anchoredPosition = localPoint;
    }
}
