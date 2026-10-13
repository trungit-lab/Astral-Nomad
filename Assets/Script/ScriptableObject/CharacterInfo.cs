using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Character", menuName = "Scriptable Objects/Characters")]
public class CharacterInfo : ScriptableObject
{
    public int id;
    public CharacterType characterType;
    public GeneralityType generalityType;
    public string namePlanet;
    public int requiredMass;
    //public Sprite sprite;
    public Character characterPrefab;
    // public float collisionCoefficient;
    public Vector3 scale;
    // public int spawnRate;
    // public int maxOrbit1;
    // public int maxOrbit2;

    [Header("Level Stats")]
    public List<CharStats> statLevels = new List<CharStats>();

    // [Header("R of collider")]
    // public float RMain;
    // public float ROrbit1;
    // public float ROrbit2;
    // public float RAttractor;
}
