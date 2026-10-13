using UnityEngine;
using UnityEngine.UI;

public class AddSatellites : MonoBehaviour
{
    [SerializeField] private Button add1;
    [SerializeField] private Button add2;
    public Player player;

    // private void Start()
    // {
        // add1.onClick.AddListener(AddSatellite1);
        // add2.onClick.AddListener(AddSatellite2);
    // }

    /*
    public void AddSatellite1()
    {
        Time.timeScale = 1f;
        if (GameManager.instance.IsGameState(GameState.InGame))
        {
            if (player.generalityType == GeneralityType.Planet)
            {
                // spawn astoroid

                Character character = PoolingCharacter.instance.GetCharacterFromPool();
                if (character.characterType != CharacterType.Meteoroid)
                    character.isBasicReSpawn = true;
                SpawnPlanets.instance.ActiveCharacter(character, CharacterType.Meteoroid);
                character.tf.position = new Vector2(player.tf.position.x + player.radiusOrbit1, player.tf.position.y + player.radiusOrbit1);
                character.velocity = Vector2.zero;

                character = PoolingCharacter.instance.GetCharacterFromPool();
                if (character.characterType != CharacterType.Asteroid)
                    character.isBasicReSpawn = true;
                SpawnPlanets.instance.ActiveCharacter(character, CharacterType.Asteroid);
                character.tf.position = new Vector2(player.tf.position.x + player.radiusOrbit1, player.tf.position.y - player.radiusOrbit1);
                character.velocity = Vector2.zero;

                character = PoolingCharacter.instance.GetCharacterFromPool();
                if (character.characterType != CharacterType.Meteoroid)
                    character.isBasicReSpawn = true;
                SpawnPlanets.instance.ActiveCharacter(character, CharacterType.Meteoroid);
                character.tf.position = new Vector2(player.tf.position.x - player.radiusOrbit1, player.tf.position.y + player.radiusOrbit1);
                character.velocity = Vector2.zero;

                character = PoolingCharacter.instance.GetCharacterFromPool();
                if (character.characterType != CharacterType.Asteroid)
                    character.isBasicReSpawn = true;
                SpawnPlanets.instance.ActiveCharacter(character, CharacterType.Asteroid);
                character.tf.position = new Vector2(player.tf.position.x - player.radiusOrbit1, player.tf.position.y - player.radiusOrbit1);
                character.velocity = Vector2.zero;


            }
            else if (player.generalityType == GeneralityType.Star)
            {
                Character character = PoolingCharacter.instance.GetCharacterFromPool();
                if (character.characterType != CharacterType.Planet)
                    character.isBasicReSpawn = true;
                SpawnPlanets.instance.ActiveCharacter(character, CharacterType.Planet);
                character.tf.position = new Vector2(player.tf.position.x + player.radiusOrbit1, player.tf.position.y + player.radiusOrbit1);
                character.velocity = Vector2.zero;

                character = PoolingCharacter.instance.GetCharacterFromPool();
                if (character.characterType != CharacterType.LifePlanet)
                    character.isBasicReSpawn = true;
                SpawnPlanets.instance.ActiveCharacter(character, CharacterType.LifePlanet);
                character.tf.position = new Vector2(player.tf.position.x + player.radiusOrbit1, player.tf.position.y - player.radiusOrbit1);
                character.velocity = Vector2.zero;

                character = PoolingCharacter.instance.GetCharacterFromPool();
                if (character.characterType != CharacterType.Planet)
                    character.isBasicReSpawn = true;
                SpawnPlanets.instance.ActiveCharacter(character, CharacterType.Planet);
                character.tf.position = new Vector2(player.tf.position.x - player.radiusOrbit1, player.tf.position.y + player.radiusOrbit1);
                character.velocity = Vector2.zero;

                character = PoolingCharacter.instance.GetCharacterFromPool();
                if (character.characterType != CharacterType.LifePlanet)
                    character.isBasicReSpawn = true;
                SpawnPlanets.instance.ActiveCharacter(character, CharacterType.LifePlanet);
                character.tf.position = new Vector2(player.tf.position.x - player.radiusOrbit1, player.tf.position.y - player.radiusOrbit1);
                character.velocity = Vector2.zero;
            }
        }
    }*/

    /*
    public void AddSatellite2()
    {
        Time.timeScale = 1f;
        if (GameManager.instance.IsGameState(GameState.InGame))
        {
            if (player.generalityType == GeneralityType.Star)
            {
                Character character = PoolingCharacter.instance.GetCharacterFromPool();
                if (character.characterType != CharacterType.LifePlanet)
                    character.isBasicReSpawn = true;
                SpawnPlanets.instance.ActiveCharacter(character, CharacterType.LifePlanet);
                character.tf.position = new Vector2(player.tf.position.x + player.radiusOrbit2, player.tf.position.y + player.radiusOrbit2);
                character.velocity = Vector2.zero;

                character = PoolingCharacter.instance.GetCharacterFromPool();
                if (character.characterType != CharacterType.LifePlanet)
                    character.isBasicReSpawn = true;
                SpawnPlanets.instance.ActiveCharacter(character, CharacterType.Planet);
                character.tf.position = new Vector2(player.tf.position.x + player.radiusOrbit2, player.tf.position.y - player.radiusOrbit2);
                character.velocity = Vector2.zero;

                character = PoolingCharacter.instance.GetCharacterFromPool();
                if (character.characterType != CharacterType.LifePlanet)
                    character.isBasicReSpawn = true;
                SpawnPlanets.instance.ActiveCharacter(character, CharacterType.Planet);
                character.tf.position = new Vector2(player.tf.position.x - player.radiusOrbit2, player.tf.position.y + player.radiusOrbit2);
                character.velocity = Vector2.zero;

                character = PoolingCharacter.instance.GetCharacterFromPool();
                if (character.characterType != CharacterType.LifePlanet)
                    character.isBasicReSpawn = true;
                SpawnPlanets.instance.ActiveCharacter(character, CharacterType.LifePlanet);
                character.tf.position = new Vector2(player.tf.position.x - player.radiusOrbit2, player.tf.position.y - player.radiusOrbit2);
                character.velocity = Vector2.zero;
            }

            else if (player.characterType == CharacterType.GasGiant)
            {
                Character character = PoolingCharacter.instance.GetCharacterFromPool();
                if (character.characterType != CharacterType.Planet)
                    character.isBasicReSpawn = true;
                SpawnPlanets.instance.ActiveCharacter(character, CharacterType.Planet);
                character.tf.position = new Vector2(player.tf.position.x + player.radiusOrbit2, player.tf.position.y + player.radiusOrbit2);
                character.velocity = Vector2.zero;

                character = PoolingCharacter.instance.GetCharacterFromPool();
                if (character.characterType != CharacterType.Planet)
                    character.isBasicReSpawn = true;
                SpawnPlanets.instance.ActiveCharacter(character, CharacterType.LifePlanet);
                character.tf.position = new Vector2(player.tf.position.x - player.radiusOrbit2, player.tf.position.y - player.radiusOrbit2);
                character.velocity = Vector2.zero;
            }
        }

    }*/




}
