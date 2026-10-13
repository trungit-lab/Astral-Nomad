using UnityEngine;
using System.Collections.Generic;

public class LogicSpawnAlien : MonoBehaviour
{
    [SerializeField] private AlienFleet alienFleetPrefab;
    [SerializeField] private Character player;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float timeToSpawnIfNoMovement = 60f;
    [SerializeField] private float distanceSpawnAlien = 10f;
    private const float cameraBuffer = 2f;

    private CharacterType lastCheckMass;
    private Vector3 lastPlayerPosition, lastPos;
    public float timer;
    public List<AlienFleet> spawnedFleets = new List<AlienFleet>();
    private bool canSpawn = true;

    private void Start()
    {
        lastCheckMass = player.characterType;
        lastPlayerPosition = player.transform.position;
        lastPos = player.transform.position;
        timer = 0f;
    }

    private void Update()
    {
        if (SaveManager.Instance.save.DoneTutor4)
        {
            if (player.characterType != lastCheckMass)
                CheckMass();

            if (GameManager.instance.gameCurrentState == GameState.InGame)
                CheckPlayerMovement();

            if (player.characterType >= CharacterType.Planet)
                CheckPlayerDistance();

            CheckFleetsStatus();
        }
    }

    private void CheckPlayerMovement()
    {
        float distanceMoved = Vector3.Distance(player.transform.position, lastPlayerPosition);

        if (distanceMoved > 3)
        {
            lastPlayerPosition = player.transform.position;
            timer = 0f;
        }
        else
        {
            timer += Time.deltaTime;
            if (timer >= timeToSpawnIfNoMovement && canSpawn)
            {
                SpawnAlienFleet();
                timer = 0f;
            }
        }
    }

    private void CheckMass()
    {
        float requiredMass = SpawnPlanets.instance.GetRequiredMass(player.characterType + 1) - SpawnPlanets.instance.GetRequiredMass(player.characterType);
        float thresholdMass = (0.75f * requiredMass) + SpawnPlanets.instance.GetRequiredMass(player.characterType);

        if (player.rb.mass >= thresholdMass && canSpawn)
        {
            SpawnAlienFleet();
            lastCheckMass = player.characterType;
        }
    }

    private void CheckPlayerDistance()
    {
        if (Vector3.Distance(player.transform.position, lastPos) >= distanceSpawnAlien && canSpawn)
        {
            lastPos = player.transform.position;
            if (Random.value <= 0.2f)
                SpawnAlienFleet();
        }
    }

    private void CheckFleetsStatus()
    {
        spawnedFleets.RemoveAll(fleet => fleet == null || fleet.gameObject == null);

        if (spawnedFleets.Count == 0)
        {
            canSpawn = true;
        }
    }

    private void SpawnAlienFleet()
    {
        if (!canSpawn)
            return;

        canSpawn = false;

        if (player.characterType == CharacterType.Planet)
            SpawnFleet(1, 2, 4, 1, 0);

        if (player.characterType == CharacterType.LifePlanet)
            SpawnFleet(1, 3, 6, 2, 1);

        if (player.characterType >= CharacterType.GasGiant)
            SpawnFleet(1, 4, 8, 3, 2);
    }

    private void SpawnFleet(int minFleet, int minShips, int maxShips, int minFighters, int minMissileBoats)
    {
        int numFleets = Random.Range(minFleet, minFleet + 2);
        for (int i = 0; i < numFleets; i++)
        {
            Vector3 spawnPosition = GetRandomPositionAroundCamera();
            AlienFleet newFleet = Instantiate(alienFleetPrefab, spawnPosition, Quaternion.identity);
            int numShips = Random.Range(minShips, maxShips + 1);
            int numFighters = Random.Range(minFighters, numShips - minMissileBoats + 1);
            int numMissileBoats = Random.Range(minMissileBoats, numShips - numFighters + 1);
            int numCruisers = numShips - numFighters - numMissileBoats;
            newFleet.InitializeFleet(numFighters, numMissileBoats, numCruisers);

            spawnedFleets.Add(newFleet);
        }
    }

    private Vector3 GetRandomPositionAroundCamera()
    {
        Vector3 cameraPos = mainCamera.transform.position;
        float camHeight = mainCamera.orthographicSize;
        float camWidth = camHeight * mainCamera.aspect;

        Vector3 spawnPosition = cameraPos;

        if (Random.value > 0.5f)
        {
            spawnPosition.x += (Random.value > 0.5f ? camWidth + cameraBuffer : -camWidth - cameraBuffer);
            spawnPosition.y += Random.Range(-camHeight, camHeight);
            spawnPosition.z = 0;
        }
        else
        {
            spawnPosition.y += (Random.value > 0.5f ? camHeight + cameraBuffer : -camHeight - cameraBuffer);
            spawnPosition.x += Random.Range(-camWidth, camWidth);
            spawnPosition.z = 0;
        }

        return spawnPosition;
    }
}
