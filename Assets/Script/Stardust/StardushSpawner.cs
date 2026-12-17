using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public class StardushSpawner : MonoBehaviour
{
    #region instance

    public static StardushSpawner ins;

    private void Awake()
    {
        if (ins == null)
        {
            ins = this;
        }
    }

    #endregion
    [SerializeField] int poolSize = 40;
    [SerializeField] GameObject Mass;
    private Player player => GameManager.instance.Player;
    public List<GameObject> CreatedMasses = new List<GameObject>();
    public bool canSpawn = false;
    [SerializeField] int MaxMass = 20;
    [SerializeField] float Time_To_Instantiate = 0.5f;
    [SerializeField] Transform placePool;
    [SerializeField] Vector2 pos;
    [SerializeField] Vector2 innerPos;

    private List<GameObject> stardushPool = new List<GameObject>();

    public readonly List<GameObject> explosionStarDushes = new List<GameObject>();
    [SerializeField]
    private int maxStardustExplosions = 50;

    public readonly List<GameObject> tutorialStarDushes = new List<GameObject>();

    private Coroutine _coroutine;

    private void Start()
    {
        InitializePool();
    }

    private void InitializePool()
    {
        if (stardushPool.Count > 0)
            return;
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(Mass, placePool);
            obj.SetActive(false);
            stardushPool.Add(obj);
        }
    }

    public void StartSpawning()
    {
        if (!canSpawn)
        {
            canSpawn = true;

            if (null != _coroutine)
                StopCoroutine(_coroutine);

            _coroutine = StartCoroutine(CreateMass());
        }
    }

    public void StopSpawning()
    {
        canSpawn = false;
        if (null != _coroutine)
            StopCoroutine(_coroutine);

        for (int i = CreatedMasses.Count - 1; i >= 0; i--)
        {
            GameObject mass = CreatedMasses[i];
            if (mass.activeSelf)
            {
                ReturnToPool(mass);
            }
        }

        CreatedMasses.Clear();
    }

    public void ClearTutorialStardust()
    {
        for (int i = tutorialStarDushes.Count - 1; i >= 0; i--)
        {
            GameObject mass = tutorialStarDushes[i];
            if (mass != null && mass.activeSelf)
            {
                ReturnToPool(mass);
            }
        }
        tutorialStarDushes.Clear();
    }

    public IEnumerator CreateMass()
    {
        while (player.gameObject.activeSelf && player.isDead == false)
        {
            yield return new WaitForSecondsRealtime(Time_To_Instantiate);

            if (CreatedMasses.Count <= MaxMass)
            {
                //Vector2 spawnCenter = (Vector2)transform.position;
                //Vector2 Position = spawnCenter + new Vector2(Random.Range(-pos.x, pos.x), Random.Range(-pos.y, pos.y));


                // GameObject m = GetStardushFromPool(Vector2.zero);
                // if (m)
                // {
                //     AddMass(m);
                //     m.GetComponent<Stardust>().Init(1, default);
                // }

                SpawnStardust(Vector2.zero);
            }

        }
        // StartCoroutine(CreateMass());
    }

    public Stardust SpawnStardust(Vector2 p, int level = 1, CharStats stats = null, bool isAutoPosition = true)
    {
        GameObject m = GetStardushFromPool(p, isAutoPosition);
        Stardust s = null;

        if (m)
        {
            AddMass(m);
            s = m.GetComponent<Stardust>();
            s.Init(1, stats);
        }

        return s;
    }

    public Stardust SpawnTutorialStardust(Vector2 p, int level = 1, CharStats stats = null)
    {
        GameObject m = GetStardushFromPool(p, false);
        Stardust s = null;

        if (m)
        {
            if (!tutorialStarDushes.Contains(m))
            {
                tutorialStarDushes.Add(m);
            }
            s = m.GetComponent<Stardust>();
            s.Init(level, stats);
        }

        return s;
    }

    private GameObject GetStardushFromPool(Vector2 spawnPosition, bool isAutoPosition = true)
    {
        if (stardushPool.Count == 0)
        {
            InitializePool();
        }

        // Take the first inactive piece; if every piece is on screen, grow the pool instead of moving a visible one.
        int index = stardushPool.FindIndex(g => g != null && !g.activeSelf);
        GameObject obj;
        if (index >= 0)
        {
            obj = stardushPool[index];
            stardushPool.RemoveAt(index);
        }
        else
        {
            obj = Instantiate(Mass, placePool);
            obj.SetActive(false);
        }
        stardushPool.Add(obj);

        if (isAutoPosition)
        {
            int side = Random.Range(0, 4);
            switch (side)
            {
                case 0:
                    spawnPosition.x = Random.Range(player.transform.position.x - pos.x, player.transform.position.x + pos.x);
                    spawnPosition.y = player.transform.position.y + Random.Range(innerPos.y, pos.y);
                    break;
                case 1:
                    spawnPosition.x = Random.Range(player.transform.position.x - pos.x, player.transform.position.x + pos.x);
                    spawnPosition.y = player.transform.position.y - Random.Range(innerPos.y, pos.y);
                    break;
                case 2:
                    spawnPosition.x = player.transform.position.x - Random.Range(innerPos.x, pos.x);
                    spawnPosition.y = Random.Range(player.transform.position.y - pos.y, player.transform.position.y + pos.y);
                    break;
                case 3:
                    spawnPosition.x = player.transform.position.x + Random.Range(innerPos.x, pos.x);
                    spawnPosition.y = Random.Range(player.transform.position.y - pos.y, player.transform.position.y + pos.y);
                    break;
            }

            spawnPosition = (Vector2)player.transform.position + (spawnPosition - (Vector2)player.transform.position);
        }



        obj.transform.position = spawnPosition;
        obj.transform.rotation = Quaternion.identity;
        obj.SetActive(true);
        return obj;
    }


    public void AddMass(GameObject m)
    {
        if (!CreatedMasses.Contains(m))
        {
            CreatedMasses.Add(m);
        }
    }

    public void RemoveMass(GameObject m)
    {
        if (CreatedMasses.Contains(m))
        {
            CreatedMasses.Remove(m);
        }
    }

    public void ReturnToPool(GameObject obj)
    {
        obj.SetActive(false);
    }

    private void Update()
    {
        //transform.position = player.position;
        CheckAndDisableOutOfBoundsMass();
    }

    private void CheckAndDisableOutOfBoundsMass()
    {
        Vector2 center = player.transform.position;

        for (int i = CreatedMasses.Count - 1; i >= 0; i--)
        {
            GameObject mass = CreatedMasses[i];
            // Bỏ qua tutorial stardust
            if (tutorialStarDushes.Contains(mass))
                continue;
                
            if (mass.activeSelf)
            {
                Vector2 massPos = mass.transform.position;
                if (Mathf.Abs(massPos.x - center.x) > pos.x || Mathf.Abs(massPos.y - center.y) > pos.y)
                {
                    ReturnToPool(mass);
                    CreatedMasses.RemoveAt(i);
                }
            }
        }

        for (int i = explosionStarDushes.Count - 1; i >= 0; i--)
        {
            GameObject mass = explosionStarDushes[i];
            if (mass.activeSelf)
            {
                Vector2 massPos = mass.transform.position;
                if (Mathf.Abs(massPos.x - center.x) > pos.x || Mathf.Abs(massPos.y - center.y) > pos.y)
                {
                    ReturnToPool(mass);
                    explosionStarDushes.RemoveAt(i);
                }

                continue;
            }

            explosionStarDushes.RemoveAt(i);
        }
    }


    public void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(transform.position, pos);
        Gizmos.DrawWireCube(transform.position, innerPos);
    }

    public void OnCharacterDestroyed(Character character)
    {
        // Debug.Log($"OnCharacterDestroyed {character.characterType} {character.changeGener}");

        Vector2 rootPosition = (Vector2)character.transform.position;

        var dir = rootPosition - (Vector2)player.transform.position;

        if (character.stats.exposionMass < 1 || explosionStarDushes.Count >= maxStardustExplosions * 2 || (explosionStarDushes.Count >= maxStardustExplosions && (dir.x > innerPos.x || dir.y > innerPos.y)))
            return;

        CharStats charStats = character.stats;
        int exposionMass = Mathf.RoundToInt(charStats.exposionMass);

        SerializedDictionary<CharacterType, CharacterInfo> characterInfos = SpawnPlanets.instance.CharacterInfos;
        CharacterInfo starDustInfos = characterInfos[CharacterType.Stardust];
        List<CharStats> stardusts = starDustInfos.statLevels;

        float range = 1f;

        for (int i = stardusts.Count - 1; i >= 0; i--)
        {
            int level = i + 1;
            CharStats stardust = stardusts[i];
            int b = Mathf.RoundToInt(stardust.baseHp);
            int nStarDust = exposionMass / b;
            exposionMass -= nStarDust * b;

            for (int j = 0; j < nStarDust; j++)
            {
                Vector2 randomPosition = rootPosition + Random.insideUnitCircle * range;
                SpawnStardust(randomPosition, level, stardust);
            }

            if (exposionMass <= 0)
                return;
        }

        void SpawnStardust(Vector2 position, int level, CharStats stats)
        {
            // Debug.Log($"SpawnStardust at position {position} level {level}");

            GameObject m = GetStardushFromPool(position, false);
            if (m)
            {
                explosionStarDushes.Add(m);
                m.GetComponent<Stardust>().Init(level, stats);
            }

        }
    }
}