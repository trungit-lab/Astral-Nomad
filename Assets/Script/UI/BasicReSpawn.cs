using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BasicReSpawn : MonoBehaviour
{
    [Header("0:Meteo / 1:Aster / 2:Planet / 3:Life / 4:Gas / 5:Star / 6:Neu / 7:BlackHole")]
    [SerializeField] private Button[] bts;

    [SerializeField] private TextMeshProUGUI infoText;
    [SerializeField] private Button StartBt;
    [SerializeField] private Player player;
    [SerializeField] private GameObject TypeUI, OpenGameUI, InGameUI, BG;

    private GameObject go;
    private CharacterType selectedCharacterType;
    private Vector3 originalScale;

    private void Start()
    {
        originalScale = transform.localScale;
        SaveManager.Instance.save.PlanetUnlockFlag[5] = 1;
        SaveManager.Instance.Save();
        LogicShowUIBt();
        OffAllImageBg();
        StartBt.onClick.AddListener(OnStartButtonClick);
    }

    private void LogicShowUIBt()
    {
        for (int i = 0; i < bts.Length; i++)
        {
            int Index = i;
            go = bts[i].gameObject;
            go.GetComponent<Button>().onClick.AddListener(() => OnClickPlanet(Index));

            if (SaveManager.Instance.save.PlanetUnlockFlag[i] == 1)
                go.transform.GetChild(1).gameObject.SetActive(false);
        }
    }

    private void OnClickPlanet(int i)
    {
        AudioManager.instance.PlaySFX(Tags.SelectSystem, this.gameObject);
        OffAllImageBg();
        bts[i].GetComponent<Image>().enabled = true;
        bts[i].transform.GetChild(3).gameObject.SetActive(true);

        if (SaveManager.Instance.save.PlanetUnlockFlag[i] == 0)
        {
            infoText.gameObject.SetActive(true);
        }
        else
        {
            infoText.gameObject.SetActive(false);
            selectedCharacterType = (CharacterType)i;
        }
    }

    private void OffAllImageBg()
    {
        foreach (Button c in bts)
        {
            c.GetComponent<Image>().enabled = false;
            c.transform.GetChild(3).gameObject.SetActive(false);
        }
    }

    private void OnStartButtonClick()
    {
        AudioManager.instance.PlaySoundBt(this.gameObject);
        OnButtonPress(StartBt, () =>
        {
            if (infoText.gameObject.activeSelf)
                return;
            else
            {
                BasicReSpawnPlayer(selectedCharacterType);
                AudioManager.instance.PlayAlternatingMusic(Tags.IngameBG1, Tags.IngameBG2);
            }
        });
    }

    public void BasicReSpawnPlayer(CharacterType characterType)
    {
        BG.SetActive(true);
        if (GameManager.instance.IsGameMode(GameMode.Normal))
        {
            if (characterType == CharacterType.Meteoroid)
                player.rb.mass = 2;
            else
                player.rb.mass = SpawnPlanets.instance.GetRequiredMass(characterType);
        }
        TypeUI.SetActive(false);
        OpenGameUI.SetActive(false);
        InGameUI.SetActive(true);
        GameManager.instance.ChangeGameState(GameState.InGame);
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
