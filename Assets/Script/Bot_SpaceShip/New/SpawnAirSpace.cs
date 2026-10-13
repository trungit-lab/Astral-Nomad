using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class SpawnAirSpace : MonoBehaviour
{
    private Character _character;

    public List<GameObject> spawnedAirSpaces = new List<GameObject>();

    private int _inSpawnedQueue = 0;

    private int _maxNumberOfSpawnedAirSpaces;
    
    private readonly WaitForSeconds _waitForSeconds = new WaitForSeconds(0.2f);
    

    public void Init(Character character)
    {
        _character = character;
        StartCoroutine(SpawnAirSpaceLoop());
    }

    IEnumerator SpawnAirSpaceLoop()
    {
        while (true)
        {
            yield return _waitForSeconds;

            SpawnAirplanes();
        }
    }

    private void SpawnAirplanes()
    {
        for (int i = spawnedAirSpaces.Count - 1; i >= 0; i--)
            if (!spawnedAirSpaces[i] || !spawnedAirSpaces[i].activeSelf)
                spawnedAirSpaces.RemoveAt(i);

        int extraUnit = 0;
        (int upgradeValue, _) = StatToUpgradeTypes.moreUnit.GetStatValue();
        if (upgradeValue != -1) extraUnit = upgradeValue;

        _maxNumberOfSpawnedAirSpaces = _character.host.isPlayer ? _character.stats.spaceCount + extraUnit
            : _character.stats.spaceCount;

        var inSpawnedQueue = _maxNumberOfSpawnedAirSpaces - spawnedAirSpaces.Count - _inSpawnedQueue;

        // get upgrade value
        if (!gameObject.activeSelf || inSpawnedQueue < 1)
            return;

        _inSpawnedQueue += inSpawnedQueue;
        StartCoroutine(SpawnAirPlaneInQueue(inSpawnedQueue));
    }

    private void OnDisable()
    {
        if (!gameObject)
            return;

        foreach (var airSpace in spawnedAirSpaces)
        {
            if (airSpace)
                AirSpacePool.Instance.ReturnToPool(airSpace);
        }

        spawnedAirSpaces.Clear();
    }


    private IEnumerator SpawnAirPlaneInQueue(int spawnInQueue)
    {
        yield return new WaitForSeconds(_character.stats.spaceRespawnTime);

        for (int i = 0; i < spawnInQueue; i++)
        {
            var spawnPos = (Vector2)transform.position + Random.insideUnitCircle * 3;
            GameObject airInstance = AirSpacePool.Instance.GetAirSpace(spawnPos);

            var randomMovement = airInstance.GetComponent<RandomMovement>();
            if (randomMovement)
            {
                randomMovement.SetCenterPoint(transform);
            }

            ShootTarget shootTarget = airInstance.GetComponent<ShootTarget>();
            if (shootTarget)
            {
                shootTarget.SetIgnoredTargets(spawnedAirSpaces, _character);
            }

            spawnedAirSpaces.Add(airInstance);
        }

        _inSpawnedQueue -= spawnInQueue;
    }

    public void RemoveAirplane(GameObject air)
    {
        if (spawnedAirSpaces.Contains(air))
        {
            spawnedAirSpaces.Remove(air);
            AirSpacePool.Instance.ReturnToPool(air);
        }
    }



    // public void ClearAllAirspaces()
    // {
    //     foreach (var air in spawnedAirSpaces)
    //     {
    //         AirSpacePool.Instance.ReturnToPool(air);
    //     }
    //     spawnedAirSpaces.Clear();
    // }
}