using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlienFleet : MonoBehaviour
{
    [SerializeField] private GameObject[] Aliens;
    [SerializeField] private float TimeSpawn = 2f;
    private List<GameObject> ships = new List<GameObject>();

    public void InitializeFleet(int numFighters, int numMissileBoats, int numCruisers)
    {
        StartCoroutine(SpawnShips(numFighters, numMissileBoats, numCruisers));
    }

    private IEnumerator SpawnShips(int numFighters, int numMissileBoats, int numCruisers)
    {
        int totalShips = numFighters + numMissileBoats + numCruisers;

        for (int i = 0; i < numFighters; i++)
        {
            GameObject fighter = Instantiate(Aliens[0], transform.position, Quaternion.identity);
            ships.Add(fighter);
            StartCoroutine(WaitAndRemoveShip(fighter));
            yield return new WaitForSeconds(TimeSpawn);
        }
        for (int i = 0; i < numMissileBoats; i++)
        {
            GameObject missileBoat = Instantiate(Aliens[1], transform.position, Quaternion.identity);
            ships.Add(missileBoat);
            StartCoroutine(WaitAndRemoveShip(missileBoat));
            yield return new WaitForSeconds(TimeSpawn);
        }
        for (int i = 0; i < numCruisers; i++)
        {
            GameObject cruiser = Instantiate(Aliens[2], transform.position, Quaternion.identity);
            ships.Add(cruiser);
            StartCoroutine(WaitAndRemoveShip(cruiser));
            yield return new WaitForSeconds(TimeSpawn);
        }
    }

    private IEnumerator WaitAndRemoveShip(GameObject ship)
    {
        yield return new WaitUntil(() => ship == null);
        ships.Remove(ship);

        if (ships.Count == 0)
        {
            Destroy(gameObject);
        }
    }
}
