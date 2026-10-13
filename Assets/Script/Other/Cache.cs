using System.Collections.Generic;
using UnityEngine;

public class Cache
{
    private static readonly Dictionary<Collider2D, Character> colliderCharacters = new();
    private static readonly Dictionary<Collider2D, ShootTarget> colliderShootTargets = new();
    private static readonly Dictionary<Collider2D, GroupPlanet> colliderGroupPlanets = new();
    private static readonly Dictionary<Collider2D, AsteroidGroup> colliderGroupAsteroids = new();



    public static Character GetCharacterCollider(Collider2D collider)
    {
        if (!colliderCharacters.ContainsKey(collider))
        {
            colliderCharacters.Add(collider, collider.GetComponent<Character>());
        }
        return colliderCharacters[collider];
    }

    public static ShootTarget GetShootTargetCollider(Collider2D collider)
    {
        if (!colliderShootTargets.ContainsKey(collider))
        {
            colliderShootTargets.Add(collider, collider.GetComponent<ShootTarget>());
        }
        return colliderShootTargets[collider];
    }

    public static AsteroidGroup GetAsteroidGroupCollider(Collider2D collider)
    {
        if (!colliderGroupAsteroids.ContainsKey(collider))
        {
            colliderGroupAsteroids.Add(collider, collider.GetComponent<AsteroidGroup>());
        }
        return colliderGroupAsteroids[collider];
    }

    public static GroupPlanet GetGroupPlanetCollider(Collider2D collider)
    {
        if (!colliderGroupPlanets.ContainsKey(collider))
        {
            colliderGroupPlanets.Add(collider, collider.GetComponent<GroupPlanet>());
        }
        return colliderGroupPlanets[collider];
    }
}
