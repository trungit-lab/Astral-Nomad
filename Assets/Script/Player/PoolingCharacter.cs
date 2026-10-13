using System.Collections.Generic;
using UnityEngine;

public class PoolingCharacter : FastSingleton<PoolingCharacter>
{
    public Character asteroidPrefab; 
    public int initialPoolSize = 10; 

    [SerializeField] public List<Character> characterPool; 

    private void Start()
    {
        characterPool = new List<Character>();
        FillPool();
    }

    private void FillPool()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            Character character = Instantiate(asteroidPrefab, this.transform);
            character.circleCollider2D.enabled = true;
            character.gameObject.SetActive(false);
            characterPool.Add(character);
        }
    }

    public Character GetCharacterFromPool()
    {
        foreach (Character character in characterPool)
        {
            if (!character.gameObject.activeSelf)
            {
                character.gameObject.SetActive(true);
                return character;
            }
        }

        Character newCharacter = Instantiate(asteroidPrefab);
        newCharacter.circleCollider2D.enabled = true;
        characterPool.Add(newCharacter);
        return newCharacter;
    }

    public void ReturnCharacterToPool(Character character)
    {
        character.gameObject.SetActive(false);
        character.tf.position = Vector3.zero;
        character.tf.rotation = Quaternion.identity;
    }
}