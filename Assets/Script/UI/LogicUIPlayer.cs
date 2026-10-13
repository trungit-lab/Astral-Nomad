using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LogicUIPlayer : MonoBehaviour
{
    public static LogicUIPlayer Instance;

    [Header("======== Stage1 =========")]
    [SerializeField] private Image ImageStage1;
    [SerializeField] private GameObject Ring1;
    [SerializeField] private GameObject Ring2;

    [Header("======== Stage2 =========")]
    [SerializeField] private Image ImageStage2;

    [Header("======== Slide Mass ==========")]
    [SerializeField] private Image EvolutionSlide;
    [SerializeField] private Image SliderFxUnder;
    [SerializeField] private Image SliderFxBG;
    [SerializeField] private GameObject SilderComplete;
    [SerializeField] private TextMeshProUGUI massText;

    [Header("======== Notif LifePlanet =========")]
    [SerializeField] private GameObject State1;
    [SerializeField] private GameObject LifePlanetUI;
    [SerializeField] private GameObject Killbg;
    [SerializeField] private TextMeshProUGUI KillText;
    [SerializeField] private Image shieldSlider;
    [SerializeField] private GameObject ShieldBg;
    [SerializeField] private Image EvoluSlider;
    [SerializeField] private LogicSpawnAirSpace logicSpawnAirSpace;

    [Header("======== Other ==========")]
    [SerializeField] private TextMeshProUGUI ringText1;
    [SerializeField] private TextMeshProUGUI ringText2;
    [SerializeField] private Image[] Life;
    [SerializeField] private Sprite blackLife;

    private CanvasGroup bgCanvasGroup;
    private Character character;
    private Shield Shield;
    private int currentMass;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject Bg;

    private void Awake()
    {
        bgCanvasGroup = Bg.GetComponent<CanvasGroup>();
        if (bgCanvasGroup == null)
        {
            bgCanvasGroup = Bg.AddComponent<CanvasGroup>();
        }
    }

    private void Start()
    {
        Instance = this;
        character = player.GetComponent<Character>();
        Shield = character.GetComponent<Shield>();
        currentMass = (int)character.rb.mass;
        //UpdateInfo(SpawnPlanets.instance.CharacterInfos[CharacterType.Meteoroid], SpawnPlanets.instance.CharacterInfos[CharacterType.Asteroid]);
        SetEvoluSlider((long)character.rb.mass - SpawnPlanets.instance.CharacterInfos[0].requiredMass, SpawnPlanets.instance.CharacterInfos[CharacterType.Asteroid].requiredMass - SpawnPlanets.instance.CharacterInfos[0].requiredMass);
        massText.text = currentMass.ToString() + "/" + SpawnPlanets.instance.GetRequiredMass(character.characterType + 1).ToString();
    }

    private void Update()
    {
        LogicAppearRing();
        ImageStage1.rectTransform.Rotate(Vector3.forward, 60 * Time.deltaTime);
        ImageStage2.rectTransform.Rotate(Vector3.forward, 100 * Time.deltaTime);
        KillText.text = character.GetAllKillAlien().ToString();
        shieldSlider.fillAmount = Shield.ShieldPlanet / Shield.MaxShield;
        LogicUILifePlanet();
        // SetTextRing1(character.listSatellites.Count, SpawnPlanets.instance.GetMaxOrbit1(character.characterType));
        // SetTextRing2(character.satellites2.Count, SpawnPlanets.instance.GetMaxOrbit2(character.characterType));
    }

    public void LogicShowLife()
    {
        ReSpawnPlayer.Instance.lifeCount--;
        for (int i = 0; i < ReSpawnPlayer.Instance.lifeCount; i++)
            Life[i].sprite = blackLife;
    }

    public void UpdateInfo(CharacterInfo state1, CharacterInfo state2)
    {
        //SetState1(state1.sprite);
        //SetState2(state2.sprite);
    }

    private void LogicAppearRing()
    {
        //if (character.characterType >= CharacterType.Planet && character.generalityType != GeneralityType.BlackHole)
        //    Ring1.SetActive(true);
        //else
        //    Ring1.SetActive(false);

        //if (character.generalityType == GeneralityType.Star || character.characterType == CharacterType.GasGiant)
        //    Ring2.SetActive(true);
        //else
        //    Ring2.SetActive(false);
    }

    public void SetMassTxt(int mass, int nextTypeMass)
    {
        float duration = 0;
        if (mass - currentMass == 1)
            duration = 0;
        else
            duration = 1;

        DOTween.To(() => currentMass, x => currentMass = x, mass, duration)
            .OnUpdate(() =>
            {
                massText.text = currentMass.ToString() + "/" + nextTypeMass.ToString();
            });
    }

    public void SetState2(Sprite image)
    {
        ImageStage2.sprite = image;
    }

    public void SetState1(Sprite image)
    {
        ImageStage1.sprite = image;
    }

    public void SetEvoluSlider(long currentMass, long massNeededEvolution)
    {
        float targetFillAmount = (float)currentMass / massNeededEvolution;
        SliderFxUnder.fillAmount = targetFillAmount;
        SliderFxBG.gameObject.SetActive(true);

        DOTween.To(() => EvolutionSlide.fillAmount, x => EvolutionSlide.fillAmount = x, targetFillAmount, 0.5f)
            .OnComplete(() =>
            {
                SliderFxBG.gameObject.SetActive(false);
            });
    }

    public void SetTextRing1(int intOrbit, int maxOrbit)
    {
        ringText1.text = intOrbit + "/" + maxOrbit;
    }

    public void SetTextRing2(int intOrbit, int maxOrbit)
    {
        ringText2.text = intOrbit + "/" + maxOrbit;
    }

    private void LogicUILifePlanet()
    {
        if (character.characterType == CharacterType.LifePlanet)
        {
            LifePlanetUI.SetActive(true);
            if (!character.EvolutionDone)
            {
                State1.SetActive(true);
                ShieldBg.SetActive(false);
                Killbg.SetActive(false);
                EvoluSlider.fillAmount = logicSpawnAirSpace.elapsedTime / logicSpawnAirSpace.TimeEvolutionGO;
            }
            else
            {
                State1.SetActive(false);
                ShieldBg.SetActive(true);
                Killbg.SetActive(true);
            }
        }
        //else if (character.characterType > CharacterType.LifePlanet && character.generalityType != GeneralityType.BlackHole)
        //{
        //    LifePlanetUI.SetActive(true);
        //    Killbg.SetActive(true);
        //    ShieldBg.SetActive(false);
        //}
        else
            LifePlanetUI.SetActive(false);
    }

    // animation
    public void BgFadeIn(float time)
    {
        bgCanvasGroup.alpha = 0f;
        Bg.SetActive(true);
        bgCanvasGroup.DOFade(1, time);
    }

    public void BgFadeOut(float time)
    {
        bgCanvasGroup.DOFade(0, time).OnComplete(() => Bg.SetActive(false));

    }
}
