using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CheatEntity : MonoBehaviour
{
    [SerializeField] private Button[] entityBts;
    [SerializeField] private GameObject CheatUI;
    [SerializeField] private Character player;

    private void Start()
    {
        entityBts[0].onClick.AddListener(Entity1);
        entityBts[1].onClick.AddListener(Entity2);
        entityBts[2].onClick.AddListener(Entity3);
    }

    private void Entity1()
    {
        if (LogicSpawnEntity.Instance.canSpawnEntity)
        {
            LogicChangeMassPlayer(CharacterType.LifePlanet);
            StartCoroutine(SetKill(100, player));
        }

    }

    private void Entity2()
    {
        if (LogicSpawnEntity.Instance.canSpawnEntity)
        {
            LogicChangeMassPlayer(CharacterType.GasGiant);
            SpawnKill(200);
        }

    }

    private void Entity3()
    {
        if (LogicSpawnEntity.Instance.canSpawnEntity)
        {
            LogicChangeMassPlayer(CharacterType.NeutronStar);
            SpawnKill(300);
        }

    }

    private void LogicChangeMassPlayer(CharacterType characterType)
    {
        int currentMass = SpawnPlanets.instance.GetRequiredMass(characterType);
        int nextMass = SpawnPlanets.instance.GetRequiredMass(characterType + 1);
        player.rb.mass = currentMass + (nextMass - currentMass) / 2;

        CheatUI.SetActive(false);
        Time.timeScale = 1;
        //SpawnPlanets.instance.AdjustSpawnRates(player.characterType);
    }

    private IEnumerator SetKill(int kill, Character character)
    {
        yield return new WaitForSeconds(1f);
        character.Kill = kill;
    }

    private void SpawnKill(int kill)
    {
        Character character = PoolingCharacter.instance.GetCharacterFromPool();
        if (character.characterType != CharacterType.LifePlanet)
            character.isBasicReSpawn = true;

        character.rb.mass = SpawnPlanets.instance.GetRequiredMass(CharacterType.LifePlanet) + (SpawnPlanets.instance.GetRequiredMass(CharacterType.LifePlanet + 1) - SpawnPlanets.instance.GetRequiredMass(CharacterType.LifePlanet)) / 2;
        character.tf.position = new Vector2(player.tf.position.x - player.radius, player.tf.position.y - player.radius);
        character.velocity = Vector2.zero;
        StartCoroutine(SetKill(kill, character));
    }

}
