using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PoolingBulletEntity : MonoBehaviour
{
    public static PoolingBulletEntity Instance { get; private set; }

    [Header("Prefabs")]
    [SerializeField] private GameObject bulletAirSpacePrefab;
    [SerializeField] private GameObject missilePrefab;
    [SerializeField] private GameObject bulletEnemyPrefab;
    [SerializeField] private Transform containPrefab;

    [Header("Pool Settings")]
    [SerializeField] private int initialBulletAmount = 20;
    [SerializeField] private int initialMissileAmount = 8;
    [SerializeField] private int bulletEnemyAmount = 10;
    [SerializeField] private bool autoExpand = true;
    [SerializeField] private int expandAmount = 5;

    private Queue<GameObject> bulletEnemyPool;
    private Queue<GameObject> bulletPool;
    private Queue<GameObject> missilePool;
    private Dictionary<GameObject, ObjectType> activeObjects;

    private enum ObjectType
    {
        Bullet,
        Missile,
        BulletEnemy
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        bulletEnemyPool = new Queue<GameObject>();
        bulletPool = new Queue<GameObject>();
        missilePool = new Queue<GameObject>();
        activeObjects = new Dictionary<GameObject, ObjectType>();
    }

    private void Start()
    {
        if (!ValidateComponents()) return;

        InitializePool(bulletAirSpacePrefab, initialBulletAmount, bulletPool);
        InitializePool(missilePrefab, initialMissileAmount, missilePool);
        InitializePool(bulletEnemyPrefab, bulletEnemyAmount, bulletEnemyPool);
    }

    private bool ValidateComponents()
    {
        if (bulletAirSpacePrefab == null)
        {
            Debug.LogError("Bullet Prefab is not assigned!");
            return false;
        }
        if (missilePrefab == null)
        {
            Debug.LogError("Missile Prefab is not assigned!");
            return false;
        }
        if (bulletEnemyPrefab == null)
        {
            Debug.LogError("Enemy Bullet Prefab is not assigned!");
            return false;
        }
        if (containPrefab == null)
        {
            Debug.LogError("Container Transform is not assigned!");
            return false;
        }
        return true;
    }

    private void InitializePool(GameObject prefab, int amount, Queue<GameObject> pool)
    {
        for (int i = 0; i < amount; i++)
        {
            CreateNewPoolObject(prefab, pool);
        }
    }

    private GameObject CreateNewPoolObject(GameObject prefab, Queue<GameObject> pool)
    {
        GameObject obj = Instantiate(prefab, containPrefab);
        obj.SetActive(false);
        pool.Enqueue(obj);
        return obj;
    }

    public GameObject GetBulletFromPool(Vector3 position, Quaternion rotation)
    {
        return GetObjectFromPool(bulletPool, bulletAirSpacePrefab, ObjectType.Bullet, position, rotation);
    }

    public GameObject GetMissileFromPool(Vector3 position, Quaternion rotation)
    {
        return GetObjectFromPool(missilePool, missilePrefab, ObjectType.Missile, position, rotation);
    }

    public GameObject GetEnemyBulletFromPool(Vector3 position, Quaternion rotation)
    {
        return GetObjectFromPool(bulletEnemyPool, bulletEnemyPrefab, ObjectType.BulletEnemy, position, rotation);
    }
    private GameObject GetObjectFromPool(Queue<GameObject> pool, GameObject prefab, ObjectType type, Vector3 position, Quaternion rotation)
    {
        if (pool.Count == 0 && autoExpand)
        {
            for (int i = 0; i < expandAmount; i++)
            {
                CreateNewPoolObject(prefab, pool);
            }
            Debug.Log($"Pool expanded for {type} with {expandAmount} new objects");
        }

        if (pool.Count > 0)
        {
            GameObject obj = pool.Dequeue();
            obj.transform.position = position;
            obj.transform.rotation = rotation;
            obj.SetActive(true);
            activeObjects[obj] = type;
            return obj;
        }

        Debug.LogWarning($"No available objects in {type} pool!");
        return null;
    }

    public void ReturnToPool(GameObject obj)
    {
        if (obj == null) return;

        if (activeObjects.TryGetValue(obj, out ObjectType type))
        {
            obj.SetActive(false);
            activeObjects.Remove(obj);

            switch (type)
            {
                case ObjectType.Bullet:
                    bulletPool.Enqueue(obj);
                    break;
                case ObjectType.Missile:
                    missilePool.Enqueue(obj);
                    break;
                case ObjectType.BulletEnemy:
                    bulletEnemyPool.Enqueue(obj);
                    break;
            }
        }
    }

    public void ReturnAllToPool()
    {
        var activeObjectsList = new List<GameObject>(activeObjects.Keys);
        foreach (var obj in activeObjectsList)
        {
            ReturnToPool(obj);
        }
    }

    public int GetActiveBulletsCount()
    {
        return activeObjects.Count(pair => pair.Value == ObjectType.Bullet);
    }

    public int GetActiveMissilesCount()
    {
        return activeObjects.Count(pair => pair.Value == ObjectType.Missile);
    }

    private void OnDestroy()
    {
        Instance = null;
    }
}