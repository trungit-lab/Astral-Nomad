using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialLogic : MonoBehaviour
{
    public static TutorialLogic instance;
    public int countPressSave = 0;
    public bool Set0InOther = false;

    [SerializeField] private GameObject ForceArrow;
    [SerializeField] private GameObject TutorialCanvas;
    [SerializeField] private UIStartGame startGameScript;
    [SerializeField] private Player player;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private TutorialLogic tutorialLogicScript;

    [Space]
    [Header("========= Phase1 =========")]
    [SerializeField] private GameObject Phase1;
    //[SerializeField] private GameObject GameModeUIBG;
    [SerializeField] private GameObject NormalUIBG;
    [SerializeField] private GameObject NewgameUIBG;

    [SerializeField] private Button GameModeBtTT;
    [SerializeField] private Button NormalBtTT;
    [SerializeField] private Button NewGameBtTT;

    [Space]
    [Header("========= Phase2 ==========")]
    [SerializeField] private GameObject Phase2;
    [SerializeField] private Button BlankBt;
    [SerializeField] private TextMeshProUGUI guideText;
    [SerializeField] private GameObject playerImage;
    [SerializeField] private GameObject MassSlider;
    [SerializeField] private GameObject Joystick;
    [SerializeField] private string[] guide;

    [Space]
    [Header("========= Phase3 ===========")]
    [SerializeField] private GameObject Phase3;
    [SerializeField] private GameObject ArrowToPlanet;
    [SerializeField] private Button Blank2Bt;
    public bool Phase3Active = false;
    public bool FindPlanet = false;
    private bool offText = false;

    [Space]
    [Header("========= Phase4 ============")]
    [SerializeField] private Button Blank3Bt;
    [SerializeField] private GameObject Phase4;
    [SerializeField] private GameObject playerClone;
    [SerializeField] private GameObject NumberMassDestroy;
    [SerializeField] private GameObject NumberMass;
    [SerializeField] private GameObject PressConsume;
    [SerializeField] private Button ConsumeBt;
    private bool showGuide = false;

    [Space]
    [Header("========== Phase5 ============")]
    [SerializeField] private Button Blank4Bt;
    [SerializeField] private GameObject Phase5;
    [SerializeField] private GameObject EvolutionImage;
    [SerializeField] private GameObject KillText;
    private int statePhase5 = 0;
    public float elapsedTime;
    private bool isEndPhaseStarted = false;
    private bool phase5Started = false;

    private Vector3 originalScale;

    private void Start()
    {
        instance = this;

        if (!SaveManager.Instance.save.DoneTutor123)
        {
            SaveManager.Instance.save.countPress = 0;
            Phase1.SetActive(true);
            StartCoroutine(AppearArrow(NormalBtTT));
        }

        if (SaveManager.Instance.save.DoneTutor123 && !SaveManager.Instance.save.DoneTutor4)
            SaveManager.Instance.save.countPress = 4;

        if (SaveManager.Instance.save.DoneTutor4 && !SaveManager.Instance.save.DoneTutor5)
            SaveManager.Instance.save.countPress = 10;

        if (!SaveManager.Instance.save.TheFirstTimePlayGame)
            TutorialCanvas.SetActive(true);
        else
            TutorialCanvas.SetActive(false);

        originalScale = transform.localScale;
        //GameModeBtTT.onClick.AddListener(OnGameMode);
        NormalBtTT.onClick.AddListener(OnNormal);
        NewGameBtTT.onClick.AddListener(OnNewGame);
        ConsumeBt.onClick.AddListener(OnConsumeBt);
        BlankBt.onClick.AddListener(() => SaveManager.Instance.save.countPress++);
        Blank2Bt.onClick.AddListener(() => SaveManager.Instance.save.countPress++);
        Blank3Bt.onClick.AddListener(() => SaveManager.Instance.save.countPress++);
        Blank4Bt.onClick.AddListener(() => SaveManager.Instance.save.countPress++);
    }

    private void Update()
    {
        countPressSave = SaveManager.Instance.save.countPress;
        LogicPhase2();
        LogicPhase3();
        LogicPhase4();
        LogicPhase5();

        if (GameManager.instance.gameCurrentState == GameState.InGame && SaveManager.Instance.save.countPress == 0)
            Phase2.SetActive(true);
    }

    private void LogicPhase2()
    {
        if (SaveManager.Instance.save.countPress == 0)
        {
            guideText.text = guide[0];
            playerImage.SetActive(true);
            if (playerImage.activeSelf && Phase2.activeSelf)
            {
                ForceArrow.SetActive(false);
                guideText.gameObject.SetActive(true);
                Time.timeScale = 0;
            }
        } else if (SaveManager.Instance.save.countPress == 1)
        {
            playerImage.SetActive(false);
            guideText.text = guide[1];
            MassSlider.SetActive(true);
        } else if (SaveManager.Instance.save.countPress == 2)
        {
            Time.timeScale = Set0InOther ? 0 : 1;
            // player.canWASD = false;
            Joystick.SetActive(true);
            guideText.text = guide[2];
            MassSlider.SetActive(false);
            Phase2.GetComponent<Image>().raycastTarget = false;
            if (Input.GetMouseButtonDown(0))
                SaveManager.Instance.save.countPress = 3;
        } else if (SaveManager.Instance.save.countPress == 3)
        {
            Phase2.SetActive(false);
            FindPlanet = true;
            // player.canWASD = true;
        }
    }

    private void LogicPhase3()
    {
        if (!Phase2.activeSelf && SaveManager.Instance.save.countPress == 3)
        {
            if (Phase3Active)
            {
                ArrowToPlanet.SetActive(false);
                Phase3.SetActive(true);
                guideText.text = guide[4];
                Time.timeScale = 0f;
            } else
            {
                //guideText.text = guide[3];
                TutorialLogic.instance.Phase3Active = true;
            }
        }

        if (SaveManager.Instance.save.countPress == 4)
        {
            Time.timeScale = Set0InOther ? 0 : 1;
            Phase3.SetActive(false);
            SaveManager.Instance.save.DoneTutor123 = true;
            SaveManager.Instance.Save();
            //guideText.text = guide[5];
            guideText.text = guide[4];
            if (!offText)
                StartCoroutine(TimeShowText());
        }
    }

    private IEnumerator TimeShowText()
    {
        offText = true;
        yield return new WaitForSeconds(10f);
        guideText.gameObject.SetActive(false);
    }

    private void LogicPhase4()
    {
        if (!Phase3.activeSelf && player.characterType == CharacterType.Planet
                               && SaveManager.Instance.save.countPress == 4
                               && !SaveManager.Instance.save.DoneTutor4
                               && GameManager.instance.gameCurrentState == GameState.InGame)
            StartCoroutine(startLogicPhase4());

        if (SaveManager.Instance.save.countPress == 6)
        {
            guideText.text = guide[7];
            playerClone.SetActive(false);
            NumberMassDestroy.SetActive(true);
        } else if (SaveManager.Instance.save.countPress == 7)
        {
            Time.timeScale = Set0InOther ? 0 : 1;
            guideText.text = guide[8];
            Phase4.SetActive(false);
            NumberMassDestroy.SetActive(false);
            if (player.listSatellites.Count > 0 && !showGuide)
                SaveManager.Instance.save.countPress = 8;
        } else if (SaveManager.Instance.save.countPress == 8)
        {
            Time.timeScale = 0f;
            showGuide = true;
            Phase4.SetActive(true);
            NumberMass.SetActive(true);
            guideText.text = guide[9];
            FindPlanet = false;
            ArrowToPlanet.SetActive(false);
        } else if (SaveManager.Instance.save.countPress == 9)
        {
            Blank3Bt.interactable = false;
            Time.timeScale = Set0InOther ? 0 : 1;
            // player.canWASD = false;
            NumberMass.SetActive(false);
            PressConsume.SetActive(true);
            ForceArrow.SetActive(true);
            ForceArrow.transform.position = ConsumeBt.transform.position;
            guideText.text = guide[10];
        }
    }

    private IEnumerator startLogicPhase4()
    {
        SaveManager.Instance.save.countPress = 5;
        yield return new WaitForSeconds(1f);
        guideText.gameObject.SetActive(true);
        guideText.text = guide[6];
        Phase4.SetActive(true);
        playerClone.SetActive(true);
        Time.timeScale = 0f;
        SaveManager.Instance.save.CanShowAd = true;
        SaveManager.Instance.Save();
    }

    private void LogicPhase5()
    {
        if (!Phase4.activeSelf && player.characterType == CharacterType.LifePlanet)
        {
            if (statePhase5 == 0 && !phase5Started)
                StartCoroutine(StartPhase5Timer());
            else if (statePhase5 == 1)
            {
                Time.timeScale = 0f;
                Phase5.SetActive(true);
                EvolutionImage.SetActive(true);
                guideText.gameObject.SetActive(true);
                guideText.text = guide[11];
            }
        }

        if (SaveManager.Instance.save.countPress == 11)
        {
            Phase5.SetActive(false);
            Time.timeScale = Set0InOther ? 0 : 1;
            EvolutionImage.SetActive(false);
            guideText.gameObject.SetActive(false);
        } else if (SaveManager.Instance.save.countPress == 12)
        {
            guideText.gameObject.SetActive(true);
            guideText.text = guide[12];

            if (!isEndPhaseStarted)
            {
                Phase5.SetActive(false);
                isEndPhaseStarted = true;
                StartCoroutine(StartShowEnd());
            }
        } else if (SaveManager.Instance.save.countPress == 13)
        {
            guideText.text = guide[13];
            Time.timeScale = 0f;
            KillText.SetActive(true);
        } else if (SaveManager.Instance.save.countPress == 14)
        {
            Time.timeScale = Set0InOther ? 0 : 1;
            TutorialCanvas.SetActive(false);
            SaveManager.Instance.save.DoneTutor5 = true;
            SaveManager.Instance.save.TheFirstTimePlayGame = true;
            SaveManager.Instance.Save();
            tutorialLogicScript.enabled = false;
        }
    }

    private IEnumerator StartPhase5Timer()
    {
        phase5Started = true;
        elapsedTime = 0f;

        while (elapsedTime < 30f)
        {
            elapsedTime += Time.deltaTime;

            if (elapsedTime >= 15f && elapsedTime < 30f)
            {
                statePhase5 = 1;
            }

            if (elapsedTime >= 30f)
            {
                statePhase5 = 2;
                SaveManager.Instance.save.countPress = 12;
                Phase5.SetActive(true);
                break;
            }

            yield return null;
        }
    }

    private IEnumerator StartShowEnd()
    {
        yield return new WaitForSeconds(5f);
        SaveManager.Instance.save.countPress = 13;
        Phase5.SetActive(true);
    }

    private void OnConsumeBt()
    {
        Time.timeScale = 1f;
        SaveManager.Instance.save.countPress = 10;
        ForceArrow.SetActive(false);
        Phase4.SetActive(false);
        player.OnTapBtClick();
        // player.canWASD = true;
        SaveManager.Instance.save.DoneTutor4 = true;
        SaveManager.Instance.Save();
        guideText.gameObject.SetActive(false);
    }

    private void ActiveArrow()
    {
        ForceArrow.SetActive(true);
    }

    //private void OnGameMode()
    //{
    //    ForceArrow.SetActive(false);
    //    startGameScript.OnGameModeBtClick();
    //    OnButtonPress(GameModeBtTT, () =>
    //    {
    //        GameModeUIBG.SetActive(false);
    //        NormalUIBG.SetActive(true);
    //        StartCoroutine(AppearArrow(NormalBtTT));
    //    });
    //}

    private void OnNormal()
    {
        ForceArrow.SetActive(false);
        startGameScript.NormalBtFeature();
        OnButtonPress(NormalBtTT, () =>
        {
            NormalUIBG.SetActive(false);
            NewgameUIBG.SetActive(true);
            StartCoroutine(AppearArrow(NewGameBtTT));
        });

    }

    private void OnNewGame()
    {
        ForceArrow.SetActive(false);
        OnButtonPress(NewGameBtTT, () =>
        {
            startGameScript.NewGameBtFeature();
            NewgameUIBG.SetActive(false);
        });

    }

    private IEnumerator AppearArrow(Button pos)
    {
        yield return new WaitForSeconds(.5f);
        ForceArrow.SetActive(true);
        ForceArrow.transform.position = pos.transform.position;
    }

    void OnButtonPress(Button button, System.Action onCompleteAction)
    {
        Animator animator = button.gameObject.GetComponent<Animator>();
        animator.SetTrigger(Tags.Press);
        StartCoroutine(WaitForAnimation(.5f, onCompleteAction));
    }

    private IEnumerator WaitForAnimation(float duration, System.Action onCompleteAction)
    {
        yield return new WaitForSeconds(duration);
        onCompleteAction?.Invoke();
    }
}