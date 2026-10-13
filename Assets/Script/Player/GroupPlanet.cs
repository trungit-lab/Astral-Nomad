using System.Collections.Generic;
using UnityEngine;

public class GroupPlanet : MonoBehaviour
{
    public List<Character> characterChilds = new List<Character>();
    List<CharacterType> characterTypes = new List<CharacterType>();
    [SerializeField] List<Vector3> StartPositions = new List<Vector3>();

    public Character masterStar;
    CharacterType masterStarType;
    Vector3 masterStarPos;

    private void Awake()
    {
        masterStarType = masterStar.characterType;
        masterStarPos = masterStar.tf.localPosition;
        characterTypes.Clear();
        StartPositions.Clear();
        foreach (Character c in characterChilds)
        {
            characterTypes.Add(c.characterType);
            StartPositions.Add(c.tf.localPosition);
        }
    }

    public void OnInit()
    {
        if (!masterStar.gameObject.activeSelf)
        {
            masterStar.tf.SetParent(this.transform);
            if (masterStar.characterType != masterStarType)
            {
                masterStar.isBasicReSpawn = true;
            }
            else
            {
                masterStar.isBasicReSpawn = false;
            }
            masterStar.rb.mass = Random.Range(SpawnPlanets.instance.GetRequiredMass(masterStarType), SpawnPlanets.instance.GetRequiredMass(masterStarType + 1));
            masterStar.tf.localPosition = masterStarPos;
            masterStar.InitVelocity();//.velocity = SpawnPlanets.instance.RandomInitialVelocity(0.5f, 0.75f);
            //masterStar.tf.SetParent(SpawnPlanets.instance.tfPooling);
            masterStar.gameObject.SetActive(true);
        }
        else
        {
            Character character = PoolingCharacter.instance.GetCharacterFromPool();
            if (character.characterType != masterStarType)
            {
                character.isBasicReSpawn = true;
            }
            character.tf.SetParent(this.transform);
            character.rb.mass = Random.Range(SpawnPlanets.instance.GetRequiredMass(masterStarType), SpawnPlanets.instance.GetRequiredMass(masterStarType + 1));
            character.tf.localPosition = masterStarPos;
            character.InitVelocity();//.velocity = SpawnPlanets.instance.RandomInitialVelocity(0.5f, 0.75f, character);
            //character.tf.SetParent(SpawnPlanets.instance.tfPooling);
            masterStar = character;
        }
        if (masterStar.EvolutionDone)
        {
            masterStar.Kill = (int)Random.Range(1, 32);
        }

        List<Character> charactersToRemove = new List<Character>();
        List<Character> charactersToAdd = new List<Character>();
        int randomQuantity = Random.Range(1, characterChilds.Count);
        for (int i = 0; i < characterChilds.Count; i++)
        {
            if (i <= randomQuantity)
            {
                Character c = characterChilds[i];
                if (!c.gameObject.activeSelf)
                {
                    c.tf.SetParent(this.transform);
                    if (i < characterTypes.Count)
                    {
                        if (c.characterType != characterTypes[i])
                        {
                            c.isBasicReSpawn = true;
                        }
                        else
                        {
                            c.isBasicReSpawn = false;
                        }
                        if (characterTypes[i] == CharacterType.Meteoroid)
                        {
                            c.rb.mass = 2;
                        }
                        else
                            c.rb.mass = Random.Range(SpawnPlanets.instance.GetRequiredMass(characterTypes[i]), SpawnPlanets.instance.GetRequiredMass(characterTypes[i] + 1));
                    }
                    c.velocity = Vector2.zero;
                    c.gameObject.SetActive(true);
                    c.tf.SetParent(this.transform);
                    if (i < StartPositions.Count)
                        c.tf.localPosition = StartPositions[i];
                    //c.tf.SetParent(SpawnPlanets.instance.tfPooling);
                }
                else
                {
                    charactersToRemove.Add(c);
                    Character character = PoolingCharacter.instance.GetCharacterFromPool();
                    if (character.characterType != characterTypes[i])
                    {
                        character.isBasicReSpawn = true;
                    }
                    character.tf.SetParent(this.transform);
                    if (characterTypes[i] == CharacterType.Meteoroid)
                    {
                        character.rb.mass = 2;
                    }
                    else
                        character.rb.mass = Random.Range(SpawnPlanets.instance.GetRequiredMass(characterTypes[i]), SpawnPlanets.instance.GetRequiredMass(characterTypes[i] + 1));
                    character.tf.SetParent(this.transform);
                    if (i < StartPositions.Count)
                        character.tf.localPosition = StartPositions[i];
                    //character.tf.SetParent(SpawnPlanets.instance.tfPooling);
                    character.velocity = Vector2.zero;
                    charactersToAdd.Add(character);
                }
            }
        }

        foreach (Character c in charactersToRemove)
        {
            characterChilds.Remove(c);
        }
        foreach (Character c in charactersToAdd)
        {
            characterChilds.Add(c);
        }
    }
}
