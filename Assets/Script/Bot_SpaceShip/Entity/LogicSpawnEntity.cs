using System.Collections;
using UnityEngine;

public class LogicSpawnEntity : MonoBehaviour
{
    public static LogicSpawnEntity Instance;

    [SerializeField] private Character player;
    [SerializeField] private GameObject[] entities;
    [SerializeField] private float spawnOffset = 5.0f;
    [SerializeField] private LogicSpawnAlien logicSpawnAlien;
    [SerializeField] DataForMode data;

    [Space]
    [Header("======= Conditions for summoning Entity1")]
    [SerializeField] private int kill1 = 100;
    [SerializeField] private int numPlanetDestroy1 = 1;

    [Space]
    [Header("======= Conditions for summoning Entity2")]
    [SerializeField] private int kill2 = 200;
    [SerializeField] private int numPlanetDestroy2 = 2;

    [Space]
    [Header("======= Conditions for summoning Entity3")]
    [SerializeField] private int kill3 = 300;
    [SerializeField] private int numPlanetDestroy3 = 3;

    public bool canSpawnEntity = true;
    private Vector3 spawnPosition;
    private float offsetX, offsetY, offsetZ;
    private GameObject entityInstance;
    private AlienEntity alienEntity;
    public int typeEntity = 2;

    private void Start()
    {
        Instance = this;
    }

    private void Update()
    {
        LogicSpawnEntity1();
        LogicSpawnEntity2();
        LogicSpawnEntity3();
    }

    private void LogicSpawnEntity1()
    {
        if (player.characterType == CharacterType.LifePlanet && canSpawnEntity)
        {
            if (player.GetAllKillAlien() == kill1 || player.GetAllKillPlanet() == numPlanetDestroy1)
            {
                logicSpawnAlien.enabled = false;
                canSpawnEntity = false;
                SpawnEntity(entities[0]);
                typeEntity = 0;
            }
        }
    }

    private void LogicSpawnEntity2()
    {
        if (player.characterType == CharacterType.GasGiant && canSpawnEntity)
        {
            if (player.GetAllKillAlien() == kill2 || player.GetAllKillPlanet() == numPlanetDestroy2)
            {
                logicSpawnAlien.enabled = false;
                canSpawnEntity = false;
                SpawnEntity(entities[1]);
                typeEntity = 0;
            }
        }
    }

    private void LogicSpawnEntity3()
    {
        if (player.characterType == CharacterType.NeutronStar && canSpawnEntity)
        {
            if (player.GetAllKillAlien() == kill3 || player.GetAllKillPlanet() == numPlanetDestroy3)
            {
                logicSpawnAlien.enabled = false;
                canSpawnEntity = false;
                SpawnEntity(entities[2]);
                typeEntity = 1;
            }
        }
    }

    private void SpawnEntity(GameObject entityPrefab)
    {
        spawnPosition = player.transform.position + GetRandomOffset();
        entityInstance = Instantiate(entityPrefab, spawnPosition, Quaternion.identity);
        alienEntity = entityInstance.GetComponent<AlienEntity>();
        alienEntity.SetPlayer(player.transform);
        AudioManager.instance.PlayMusic(Tags.EntityBattle, entityInstance);
    }

    private Vector3 GetRandomOffset()
    {
        offsetX = Random.Range(-spawnOffset, spawnOffset);
        offsetY = Random.Range(-spawnOffset, spawnOffset);
        offsetZ = Random.Range(-spawnOffset, spawnOffset);
        return new Vector3(offsetX, offsetY, offsetZ);
    }

    public void SetEntityDie()
    {
        if (entityInstance != null)
        {
            canSpawnEntity = true;
            Destroy(entityInstance);
            Destroy(alienEntity.hpbarInstance);
            Destroy(alienEntity.WorldClone);
            AudioManager.instance.StopMusic(Tags.EntityBattle, entityInstance);
            AudioManager.instance.StopLoopingSFX(entityInstance);
            AudioManager.instance.PlaySFX(Tags.EntityDestroy, this.gameObject);
            GameManager.instance.ChangeGameState(GameState.InGame);
            //VfxManager.instance.EntityDestroyVfx(entityInstance.transform.position, entityInstance.transform.rotation, typeEntity);
            StartCoroutine(WaitForSetlogicSpawnTrue());
        }
    }

    private IEnumerator WaitForSetlogicSpawnTrue()
    {
        yield return new WaitForSeconds(1f);
        logicSpawnAlien.enabled = true;
        //SpawnPlanets.instance.ActiveAllCharacter();
    }
}
