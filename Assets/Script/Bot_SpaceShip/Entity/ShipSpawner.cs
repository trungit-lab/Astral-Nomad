using UnityEngine;
using System.Collections.Generic;

public class ShipSpawner : MonoBehaviour
{
    [Header("===== Alien")]
    [SerializeField] private GameObject alienFighterPrefab;
    [SerializeField] private GameObject missileBoatPrefab;
    [SerializeField] private GameObject cruiserPrefab;

    [Header("===== Other")]
    [SerializeField] private float fireRate = 5f;
    [SerializeField] private int maxFighters;
    [SerializeField] private int maxMissileBoats;
    [SerializeField] private int maxCruisers;

    private List<GameObject> activeFighters = new List<GameObject>();
    private List<GameObject> activeMissileBoats = new List<GameObject>();
    private List<GameObject> activeCruisers = new List<GameObject>();

    public AlienLevel level;

    void Start()
    {
        InvokeRepeating(nameof(CheckAndSpawnShips), 0f, fireRate);
    }

    void CheckAndSpawnShips()
    {
        CleanUpDestroyedShips();

        if (activeFighters.Count < maxFighters)
        {
            SpawnFighter();
        }

        if (level != AlienLevel.Level1 && activeMissileBoats.Count < maxMissileBoats)
        {
            SpawnMissileBoat();
        }

        if (level == AlienLevel.Level3 && activeCruisers.Count < maxCruisers)
        {
            SpawnCruiser();
        }
    }

    void SpawnFighter()
    {
        GameObject fighter = Instantiate(alienFighterPrefab, transform.position, Quaternion.identity);
        activeFighters.Add(fighter);
    }

    void SpawnMissileBoat()
    {
        GameObject missileBoat = Instantiate(missileBoatPrefab, transform.position, Quaternion.identity);
        activeMissileBoats.Add(missileBoat);
    }

    void SpawnCruiser()
    {
        GameObject cruiser = Instantiate(cruiserPrefab, transform.position, Quaternion.identity);
        activeCruisers.Add(cruiser);
    }

    void CleanUpDestroyedShips()
    {
        activeFighters.RemoveAll(item => item == null);
        activeMissileBoats.RemoveAll(item => item == null);
        activeCruisers.RemoveAll(item => item == null);
    }
}
