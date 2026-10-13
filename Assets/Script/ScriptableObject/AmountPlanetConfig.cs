using System;
using UnityEngine;


[CreateAssetMenu(fileName = "AmountPlanet", menuName = "Scriptable Objects/AmountPlanet")]
public class AmountPlanetConfig : ScriptableObject
{
    public AmountPlanetData configs;
}

[Serializable]
public struct AmountPlanetData 
{
    public CharacterType characterType;

    [Header("==============Set amount for group")]
    public int amountAsteroidGroup;
    public int amountGroupPlanet;

    [Header("==============Set amount for alone star")]
    public int amountAsteroid;
    public int amountPlanet;
    public int amountLifePlanet;
    public int amountLifePlanetEvoDone;
    public int amountGasGiant;
    public int amountStar;
    public int amountNeutronStar;
    public int amountBlackHole;

   
}