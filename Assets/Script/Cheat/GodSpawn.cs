using UnityEngine;
using UnityEngine.UI;

public class GodSpawn : MonoBehaviour
{
    [SerializeField] private Button[] bts;
    [SerializeField] private Player player;
    [SerializeField] private GameObject CheatUI;

    private void Start()
    {
        bts[0].onClick.AddListener(() => BasicReSpawnPlayer(CharacterType.Meteoroid));
        bts[1].onClick.AddListener(() => BasicReSpawnPlayer(CharacterType.Asteroid));
        bts[2].onClick.AddListener(() => BasicReSpawnPlayer(CharacterType.Planet));
        bts[3].onClick.AddListener(() => BasicReSpawnPlayer(CharacterType.LifePlanet));
        bts[4].onClick.AddListener(() => BasicReSpawnPlayer(CharacterType.GasGiant));
        bts[5].onClick.AddListener(() => BasicReSpawnPlayer(CharacterType.Star));
        bts[6].onClick.AddListener(() => BasicReSpawnPlayer(CharacterType.NeutronStar));
        bts[7].onClick.AddListener(() => BasicReSpawnPlayer(CharacterType.BlackHole));
    }

    private void BasicReSpawnPlayer(CharacterType characterType)
    {
        if (GameManager.instance.IsGameState(GameState.InGame))
        {
            if (GameManager.instance.IsGameMode(GameMode.Normal))
            {
                //player.isBasicReSpawn = true;
                StartCoroutine(ReSpawnPlayer.Instance.GoTele());
                if (characterType == CharacterType.Meteoroid)
                {
                    player.rb.mass = 2;
                }
                else
                {
                    int currentMass = SpawnPlanets.instance.GetRequiredMass(characterType);
                    int nextMass = SpawnPlanets.instance.GetRequiredMass(characterType + 1);
                    player.rb.mass = currentMass + (nextMass - currentMass) / 2;
                }
            }
            CheatUI.SetActive(false);
            Time.timeScale = 1.0f;
        }
    }
}

