using DG.Tweening;
using NQTrung;
using Solar;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;


public class StageSystem : FastSingleton<StageSystem>
{
    // [SerializeField] 
    public DataForMode stageData;

    public DataForMode tutorialMap;
    public List<DataForMode> listMaps = new List<DataForMode>();

    public int mapIndex = 0;

    public GameStageTypes currentGameStageType = GameStageTypes.Tutorial;
    [SerializeField] bool isIgnoreTutorial;
    [SerializeField] float spawnRadius = 10f;
    private Player player => GameManager.instance.Player;
    [SerializeField] GameObject arenaPrefab;

    [SerializeField]
    private TutorialStageData tutorialStageData;
    public int finalSessionDarkMatter = 0;
    public float gameTimer = 0f;
    public float playTimer = 0f;
    public int currentStageIndex = 0;
    private List<Coroutine> activeSpawnRoutines = new List<Coroutine>();
    public static bool isGameRunning = false;
    private GameObject currentArena;

    public Dictionary<StageDataTypes, float> currentStageData = new();
    private TutorialStageSystem _tutorialStageSystem;


    protected override void Awake()
    {
        base.Awake();
        StageExt.Init(instance);
    }

    private void Start()
    {
        // GameManager.Start may already have called StartGame (Next / Replay reload).
        if (_tutorialStageSystem != null)
            return;

        EnsureTutorialStageSystem();

        var gameStage = _tutorialStageSystem.IsCompleted ? GameStageTypes.Normal : GameStageTypes.Tutorial;
        InitGame(gameStage, GetTutorialStageIndex());
    }

    // Unity does not order Start() between objects, so StartGame can run before Start.
    private void EnsureTutorialStageSystem()
    {
        if (_tutorialStageSystem != null)
            return;

        tutorialStageData.stageSystem = instance;
        tutorialStageData.player = player;
        _tutorialStageSystem = new TutorialStageSystem(tutorialStageData);
    }

    private int GetTutorialStageIndex()
    {
        if (_tutorialStageSystem == null)
            return 0;
        var currentMapIndex = 0;
        if (SaveManager.Instance.save.mapLevelIndices != null && SaveManager.Instance.save.mapLevelIndices.Count >0)
            currentMapIndex = GameData.selectedLvIndex;

        // Level n plays listMaps[n]; when that stage is missing, fall back to the last one.
        if (listMaps != null && listMaps.Count > 0)
            return Mathf.Clamp(currentMapIndex, 0, listMaps.Count - 1);

        return currentMapIndex;
    }

    [ContextMenu("Clear Tutorial")]
    public void ResetTutorial()
    {
        if(_tutorialStageSystem == null)
        {
            Debug.LogWarning("Play the game first and then reset tutorial");
            return;
        }
        _tutorialStageSystem.ResetTutorial();
        Debug.Log("Tutorial progress has been reset to step 0 .");

    }

    private void Update()
    {
        if (!isGameRunning)
            return;

        if (null == stageData || currentStageIndex >= stageData.states.Count || player.isDead)
        {
            isGameRunning = false;
            return;
        }

        gameTimer += Time.deltaTime;
        playTimer = gameTimer;
        if (false == stageData.isManualNextStage)
            CheckStageProgress();
    }

    private void CheckStageProgress()
    {
        // only check when have next stage
        var c = stageData.states.Count;
        if (currentStageIndex < c)
        {
            if (false == IsWinCurrentStage(out var haveCurrentStage))
                return;

            if (haveCurrentStage)
                NextStage();
            else
                OnWinGame();
        }
    }

    private void OnWinGame()
    {

        isGameRunning = false;

        GameManager.instance.ChangeGameState(GameState.Win);
    }

    private bool IsWinCurrentStage(out bool haveNextStage)
    {
        var currentStage = stageData.states[currentStageIndex];
        var winRequired = currentStage.stageWinCondition;
        haveNextStage = false;


        foreach (var w in winRequired)
            if (currentStageData.GetValueOrDefault(w.Key, 0) <= w.Value)
                return false;

        if (currentStageIndex < stageData.states.Count - 1)
        {
            haveNextStage = true;
            bool isWin = gameTimer >= stageData.states[currentStageIndex + 1].timeToTrigger;

            if (currentStageIndex == stageData.states.Count - 1)
            {
                haveNextStage = false;
                return false;
            }

            return isWin;
        }

        return true;
    }

    /*
    private void CheckStageProgress()
    {
        // only check when have next stage
        if (currentStageIndex < stageData.states.Count - 1)
        {
            if(IsWinCurrentStage())
                NextStage();

        }
    }

    private bool IsWinCurrentStage()
    {
        var nextStage = stageData.states[currentStageIndex + 1];

        if (gameTimer < nextStage.timeToTrigger)
            return false;

        var currentStage = stageData.states[currentStageIndex];



        return false;
    }*/

    public void NextStage()
    {
        currentStageIndex++;
        SetStageIndex(currentStageIndex);
    }

    public void SetStageIndex(int stageIndex)
    {
        if (stageIndex >= stageData.states.Count)
        {
            Logs.Error($"Cant Set Stage:{stageIndex}. Total Stage Count: {stageData.states.Count}");
            return;
        }

        currentStageIndex = stageIndex;
        var stage = stageData.states[currentStageIndex];
        StartStage(stage);
    }

    public void InitGame(GameStageTypes gameStageType, int mapIdx = 0)
    {

        currentGameStageType = gameStageType;
        if(isIgnoreTutorial)
            currentGameStageType = GameStageTypes.Normal;
        mapIndex = mapIdx;

        if (currentGameStageType == GameStageTypes.Tutorial)
        {
            stageData = tutorialMap;
            mapIndex = 0;
            return;
        }

        if (mapIndex < 0 || mapIndex >= listMaps.Count)
        {
            Logs.Info($"Cant Setup Game With Map index: {mapIndex}/ Map Count: {listMaps.Count}");
            return;
        }

        stageData = listMaps[mapIndex];
    }

    public void StartGame()
    {
        EnsureTutorialStageSystem();
        var gameStage = _tutorialStageSystem.IsCompleted ? GameStageTypes.Normal : GameStageTypes.Tutorial;
        InitGame(gameStage, GetTutorialStageIndex());
        gameTimer = 0f;
        currentStageIndex = 0;
        mapIndex = 0;

        ObjectPool.Instance.InitializePools(stageData);

        player.gameObject.SetActive(true);
        player.Init(stageData.startPlayerCharacterType);

        // run the tutorial
        if (currentGameStageType == GameStageTypes.Tutorial)
            _tutorialStageSystem.Start();
        else
        {
            StardushSpawner.ins.StartSpawning();
            QuestSystemExt.OnStartPlay();
        }

        StartStage(stageData.states[currentStageIndex]);
        // currentStageIndex++;
        isGameRunning = true;

    }

    //private void SpawnUnit(CharacterType characterType)
    //{
    //    float randomAngle = Random.Range(0f, 360f);

    //    Vector2 offset = new Vector2(
    //        Mathf.Cos(randomAngle * Mathf.Deg2Rad) * spawnRadius,
    //        Mathf.Sin(randomAngle * Mathf.Deg2Rad) * spawnRadius
    //    );

    //    Vector3 spawnPosition = (Vector2)player.tf.position + offset;
    //    Character c = ObjectPool.Instance.SpawnFromPool(characterType, spawnPosition, Quaternion.identity);
    //    c.Init(characterType);

    //    ActiveChar(c);
    //}

    private void SpawnStardust(float radius = 5, int level = 1, int size = 5)
    {
        var stardustPos = (Vector2)player.tf.position;
        stardustPos += Random.insideUnitCircle.normalized * radius;

        for (int i = 0; i < level; i++)
            StardushSpawner.ins.SpawnStardust(stardustPos, level, default, false);
    }

    private void SpawnUnit(CharacterType characterType)
    {
        float randomAngle = Random.Range(0f, 360f);
        Vector2 offset = new Vector2(
            Mathf.Cos(randomAngle * Mathf.Deg2Rad) * spawnRadius,
            Mathf.Sin(randomAngle * Mathf.Deg2Rad) * spawnRadius
        );

        Vector3 spawnPosition = (Vector2)player.tf.position + offset;
        Character c = ObjectPool.Instance.SpawnFromPool(characterType, spawnPosition, Quaternion.identity);

        if (c == null)
        {
            // The pool is missing or has no prefab (e.g. boss data was set after the pools were built).
            // Report it and rebuild the boss pool once instead of letting the spawn coroutine die silently.
            SpawnPlanets.instance.CharacterInfos.TryGetValue(characterType, out var info);
            Logs.Error($"SpawnUnit: cannot spawn {characterType} (info: {(info ? info.name : "null")}, prefab: {(info && info.characterPrefab ? info.characterPrefab.name : "null")})");

            if (characterType == CharacterType.Boss)
            {
                ObjectPool.Instance.InitializePools(characterType, 1);
                c = ObjectPool.Instance.SpawnFromPool(characterType, spawnPosition, Quaternion.identity);
            }

            if (c == null)
                return;
        }

        c.Init(characterType);

        if (characterType == CharacterType.Boss)
        {
            // Place the battle ring now (centered on the player) and put the boss inside it,
            // before the cut-scene camera looks for the boss.
            PlaceBossInsideArena(c);
            ObjectPool.Instance.DisableAllExcept(CharacterType.Boss);
            HUDSystem.Instance.GetActivePanel<InGamePanel>()?.StartBossCutScene();
            DOVirtual.DelayedCall(6f,HandleBossStage);
        }

        ActiveChar(c);
    }


    private void StartStage(StateData data)
    {
        StopAllSpawnRoutines();

        currentStageData.Clear();

        // var currentState = data.units;
        foreach (UnitSpawnData unitData in data.units)
        {
            if (unitData.spawnRate > 0)
            {
                if (unitData.characterType == CharacterType.Spaceship)
                {
                    var spawnRoutine = StartCoroutine(SpawnAlienRoutine(unitData));
                    activeSpawnRoutines.Add(spawnRoutine);
                } else
                {
                    var spawnRoutine = StartCoroutine(SpawnRoutine(unitData));
                    activeSpawnRoutines.Add(spawnRoutine);
                }
            }
        }
        // }
    }

    private IEnumerator SpawnRoutine(UnitSpawnData unitData)
    {
        float spawnTimer = 0f;
        float spawnInterval = 1f / unitData.spawnRate;

        // pre-spawn first
        for (int i = 0; i < unitData.preSpawnCount && i < unitData.maxNumber; i++)
        {
            if (unitData.characterType == CharacterType.Stardust)
                SpawnStardust(3);
            else
                SpawnUnit(unitData.characterType);
        }

        /*StopAllCoroutines();
        StartCoroutine(SpawnBoss(20f));*/

        while (true)
        {
            yield return null;

            spawnTimer += Time.deltaTime;
            if (spawnTimer >= spawnInterval)
            {
                spawnTimer = 0f;

                if (false == ObjectPool.Instance.CanSpawnMore(unitData.characterType, unitData.maxNumber))
                    continue;

                if (unitData.characterType == CharacterType.Stardust)
                    SpawnStardust(3);
                else
                    SpawnUnit(unitData.characterType);
            }
        }
    }

    private IEnumerator SpawnBoss(float timeDelay)
    {
        yield return new WaitForSeconds(timeDelay);
        SpawnUnit(CharacterType.Boss);
    }

    private void SpawnStardust()
    {

    }

    public void StopAllSpawnRoutines()
    {
        foreach (Coroutine routine in activeSpawnRoutines)
        {
            if (routine != null)
                StopCoroutine(routine);
        }
        activeSpawnRoutines.Clear();
    }

    public void StopGame()
    {
        isGameRunning = false;
        StopAllSpawnRoutines();
        
        gameTimer = 0f;
        currentStageIndex = 0;
    }

    private IEnumerator SpawnAlienRoutine(UnitSpawnData unitData)
    {
        float spawnTimer = 0f;
        float spawnInterval = 1f / unitData.spawnRate;
        var spawner = AlienSpawnManager.Instance;

// pre-spawn first
        for (int i = 0; i < unitData.preSpawnCount && i < unitData.maxNumber; i++)
        {
            Vector3 spawnPosition = spawner.GetRandomSpawnPosition();
            spawner.SpawnAlien(spawnPosition);
        }

        while (true)
        {
            yield return null;

            spawnTimer += Time.deltaTime;

            if (spawnTimer >= spawnInterval)
            {
                spawnTimer = 0f;

                if (false == spawner.CanSpawnMore(unitData.maxNumber))
                    continue;

                Vector3 spawnPosition = spawner.GetRandomSpawnPosition();
                spawner.SpawnAlien(spawnPosition);

            }

        }
    }

    public void ActiveChar(Character character)
    {
        character.InitVelocity(1f, 2f);
        character.externalVelocity = Vector2.zero;

        character.gameObject.SetActive(true);
    }

    private void HandleBossStage()
    {
        StopAllSpawnRoutines();

        // Normally already placed by SpawnUnit when the boss appeared; do not move it here.
        if (currentArena == null)
            EnsureArena(player.transform.position);

        Debug.Log("Boss stage started!");
    }

    // The battle ring of the current boss fight, or null when there is none (or it was destroyed).
    public static TheWorld ActiveArena { get; private set; }

    private TheWorld EnsureArena(Vector2 center)
    {
        if (currentArena == null)
        {
            if (arenaPrefab == null)
                return null;
            currentArena = Instantiate(arenaPrefab, center, Quaternion.identity);
        }
        else
        {
            // A ring left from an earlier boss would be somewhere else: re-center it.
            currentArena.transform.position = center;
            currentArena.SetActive(true);
        }

        ActiveArena = currentArena.GetComponent<TheWorld>();
        return ActiveArena;
    }

    // World radius of a character's body (its collider, scaled by the transform).
    public static float BodyRadius(Character c)
    {
        if (c == null || c.circleCollider2D == null)
            return 0f;
        var scale = c.circleCollider2D.transform.lossyScale;
        return c.circleCollider2D.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
    }

    private void PlaceBossInsideArena(Character boss)
    {
        Vector2 center = player.tf.position;
        var arena = EnsureArena(center);
        if (arena == null)
            return;

        float bossRadius = BodyRadius(boss);
        float playerRadius = BodyRadius(player);
        float maxDistance = Mathf.Max(0f, arena.InnerRadius - bossRadius - 0.5f);
        float minDistance = Mathf.Min(maxDistance, playerRadius + bossRadius + 1f);
        float distance = Mathf.Clamp(spawnRadius, minDistance, maxDistance);

        Vector2 position = center + Random.insideUnitCircle.normalized * distance;
        if (position == center && distance > 0f)
            position = center + Vector2.up * distance;

        var tr = boss.transform;
        tr.position = new Vector3(position.x, position.y, tr.position.z);
        if (boss.rb != null)
        {
            boss.rb.position = position;
            boss.rb.linearVelocity = Vector2.zero;
        }
    }

}