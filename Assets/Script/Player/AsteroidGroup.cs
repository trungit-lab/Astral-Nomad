using System.Collections.Generic;
using UnityEngine;

public class AsteroidGroup : MonoBehaviour
{
    public int id;
    [SerializeField] List<Vector3> StartPositions = new List<Vector3>();
    public List<Character> characters = new List<Character>();
    int quantityAsteroid;

    private void Start()
    {
        quantityAsteroid = StartPositions.Count;
        for (int i = 0; i < quantityAsteroid; i++)
        {
            Character character = PoolingCharacter.instance.GetCharacterFromPool();
            if (character.characterType != CharacterType.Meteoroid)
                character.isBasicReSpawn = true;

            character.InitVelocity();

            // character.velocity = SpawnPlanets.instance.RandomInitialVelocity(0.5f, 0.75f, character);
            character.rb.mass = 2f;
            character.tf.SetParent(this.transform);
            character.tf.localPosition = StartPositions[i];
            characters.Add(character);
        }
        //foreach (Character c in characters)
        //{
        //    c.tf.SetParent(SpawnPlanets.instance.tfPooling);
        //}
    }

    public void OnInit()
    {
        List<Character> charactersToRemove = new List<Character>();
        List<Character> charactersToAdd = new List<Character>();
        for (int i = 0; i < characters.Count; i++)
        {
            Character c = characters[i];
            if (c.gameObject.activeSelf)
            {
                charactersToRemove.Add(c);
                Character newCharacter = PoolingCharacter.instance.GetCharacterFromPool();
                if (newCharacter.characterType != CharacterType.Meteoroid)
                    newCharacter.isBasicReSpawn = true;
                
                // newCharacter.velocity = SpawnPlanets.instance.RandomInitialVelocity(0.5f, 0.75f,c);
                newCharacter.InitVelocity();
                newCharacter.rb.mass = 2f;
                newCharacter.tf.SetParent(this.transform);
                newCharacter.tf.localPosition = StartPositions[i];
                charactersToAdd.Add(newCharacter);
            }
            else
            {
                if (c.characterType != CharacterType.Meteoroid)
                    c.isBasicReSpawn = true;
                
                // c.velocity = SpawnPlanets.instance.RandomInitialVelocity(0.5f, 0.75f, c);
                c.InitVelocity();
                c.rb.mass = 2f;
                c.tf.SetParent(this.transform);
                c.tf.localPosition = StartPositions[i];
                c.gameObject.SetActive(true);
            }
        }
        foreach (Character c in charactersToRemove)
        {
            characters.Remove(c);
        }
        foreach (Character c in charactersToAdd)
        {
            characters.Add(c);
        }
        //foreach (Character c in characters)
        //{
        //    c.tf.SetParent(SpawnPlanets.instance.tfPooling);
        //}
    }
}
