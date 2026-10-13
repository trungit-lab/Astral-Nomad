using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct OrbitData
{
    public float radiusLink;
    public float rotationSpeed;
}

[CreateAssetMenu(fileName = "CharStats", menuName = "Scriptable Objects/CharStats")]
public class CharStats : ScriptableObject
{
    public string objectName;

    [Header("Base Stats")]
    public float baseHp;
    public float baseCollisionDamage;
    public float hardness;
    public float massRequired;
    public float exposionMass;
    // public int satelliteCount;
    public float beginSize = 1;
    public float maxSize =1.5f;
    public float moveSpeed;
    public Sprite sprite;
    
    public float rotationSpeed;

    /// <summary>
    /// Collision
    /// </summary>
    public float collisionRadius = 1.09f;

    [Header("Bullet Properties")]
    public int bulletDamage;
    public float bulletRate;
    public float bulletRange;
    public float bulletSpeed;
    public float bulletTime;
    public string specialEffect;

    [Header("Orbit Properties")]
    public bool canBeAbsorbed;
    public bool canAbsorbOthers;

    /// <summary>
    /// For Attractor
    /// </summary>
    public float absorbRadius;

    // public float orbitRotationSpeed = 1.5f;
    // public List<float> radiusLinks = new List<float>();

    public List<OrbitData> orbitConfigs = new List<OrbitData>();

    [Header("Special Stats")]
    public int darkMatterGiveAmount = 0;
    // public int towerCount;
    public int spaceCount;
    // public int PlanetEnergyShield;
    // public int StarEnergyShield;
    public int spaceRespawnTime = 5;

    [Header("Expertise Properties")]
    public int gainExpPerSecond = 0;
    public int maxExp = 50;

}