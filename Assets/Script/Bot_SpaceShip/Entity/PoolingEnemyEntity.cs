using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PoolingEnemyEntity : MonoBehaviour
{
    public static PoolingEnemyEntity Instance { get; private set; }

    [Header("Prefabs")]
    [SerializeField] private GameObject fighterPrefab;
    [SerializeField] private GameObject missileBoatPrefab;
    [SerializeField] private GameObject cruiserPrefab;
    [SerializeField] private Transform containPrefab; // Nơi chứa các object sinh ra để Hierarchy gọn gàng

    [Header("Pool Settings")]
    [SerializeField] private int initialAmount = 10;
    [SerializeField] private bool autoExpand = true;
    [SerializeField] private int expandAmount = 2;

    // Các hàng đợi chứa object đang tắt (sẵn sàng sử dụng)
    private Queue<GameObject> fighterPool;
    private Queue<GameObject> missileBoatPool;
    private Queue<GameObject> cruiserPool;

    // Dictionary để biết object nào thuộc loại nào khi trả về
    private Dictionary<GameObject, EnemyType> activeObjects;

    public enum EnemyType
    {
        Fighter,
        MissileBoat,
        Cruiser
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        fighterPool = new Queue<GameObject>();
        missileBoatPool = new Queue<GameObject>();
        cruiserPool = new Queue<GameObject>();
        activeObjects = new Dictionary<GameObject, EnemyType>();
    }

    private void Start()
    {
        if (!ValidateComponents()) return;

        InitializePool(fighterPrefab, initialAmount, fighterPool);
        InitializePool(missileBoatPrefab, initialAmount / 2, missileBoatPool); // MissileBoat ít hơn chút
        InitializePool(cruiserPrefab, initialAmount / 3, cruiserPool);       // Cruiser ít hơn nữa
    }

    private bool ValidateComponents()
    {
        if (fighterPrefab == null || missileBoatPrefab == null || cruiserPrefab == null || containPrefab == null)
        {
            Debug.LogError("PoolingEnemyEntity: Thiếu Prefab hoặc Container!");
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

    public GameObject GetEnemyFromPool(EnemyType type, Vector3 position, Quaternion rotation)
    {
        Queue<GameObject> targetPool = null;
        GameObject prefab = null;

        switch (type)
        {
            case EnemyType.Fighter:
                targetPool = fighterPool;
                prefab = fighterPrefab;
                break;
            case EnemyType.MissileBoat:
                targetPool = missileBoatPool;
                prefab = missileBoatPrefab;
                break;
            case EnemyType.Cruiser:
                targetPool = cruiserPool;
                prefab = cruiserPrefab;
                break;
        }

        return GetObjectFromPool(targetPool, prefab, type, position, rotation);
    }

    private GameObject GetObjectFromPool(Queue<GameObject> pool, GameObject prefab, EnemyType type, Vector3 position, Quaternion rotation)
    {
        if (pool.Count == 0 && autoExpand)
        {
            for (int i = 0; i < expandAmount; i++)
            {
                CreateNewPoolObject(prefab, pool);
            }
        }

        if (pool.Count > 0)
        {
            GameObject obj = pool.Dequeue();
            obj.transform.position = position;
            obj.transform.rotation = rotation;
            obj.SetActive(true);

            if (!activeObjects.ContainsKey(obj))
            {
                activeObjects.Add(obj, type);
            }
            return obj;
        }

        return null;
    }

    public void ReturnEnemyToPool(GameObject obj)
    {
        if (obj == null) return;

        if (activeObjects.TryGetValue(obj, out EnemyType type))
        {
            obj.SetActive(false);

            // Đưa về đúng hàng đợi
            switch (type)
            {
                case EnemyType.Fighter:
                    fighterPool.Enqueue(obj);
                    break;
                case EnemyType.MissileBoat:
                    missileBoatPool.Enqueue(obj);
                    break;
                case EnemyType.Cruiser:
                    cruiserPool.Enqueue(obj);
                    break;
            }

            // Xóa khỏi danh sách active để quản lý chặt chẽ (hoặc giữ lại tùy logic, ở đây ta remove để khỏi lộn)
            activeObjects.Remove(obj);
        }
        else
        {
            // Fallback: Nếu object này không thuộc Pool (ví dụ tạo bằng Instantiate ở đâu đó), thì Destroy luôn
            Destroy(obj);
        }
    }
}