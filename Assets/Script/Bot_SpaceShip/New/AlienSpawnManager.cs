using System.Collections.Generic;
using UnityEngine;

public class AlienSpawnManager : MonoBehaviour
{
    public static AlienSpawnManager Instance;
    [SerializeField] private GameObject alienPrefab;
    private Player playerTransform => GameManager.instance.Player;
    [SerializeField] private float spawnRadius = 10f;
    [SerializeField] private int maxAliens = 20;

    private List<GameObject> alienPool = new List<GameObject>();
    private int currentPoolSize = 0;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        InitializePool(maxAliens);
    }

    public void InitializePool(int size)
    {
        for (int i = 0; i < size; i++)
        {
            GameObject alien = Instantiate(alienPrefab, transform);
            alien.SetActive(false);
            alienPool.Add(alien);
        }
        currentPoolSize = size;
    }

    public GameObject SpawnAlien(Vector3 position)
    {
        GameObject alien = alienPool.Find(a => !a.activeInHierarchy);
        if (!alien)
        {
            alien = Instantiate(alienPrefab, transform);
        }


        // if (alien != null)
        // {
        alien.transform.position = position;
        alien.SetActive(true);
        return alien;
        // }
        // return null;
    }

    public Vector3 GetRandomSpawnPosition()
    {
        float randomAngle = Random.Range(0f, 360f);
        Vector2 offset = new Vector2(
            Mathf.Cos(randomAngle * Mathf.Deg2Rad) * spawnRadius,
            Mathf.Sin(randomAngle * Mathf.Deg2Rad) * spawnRadius
        );
        return (Vector2)playerTransform.transform.position + offset;
    }

    public bool CanSpawnMore(int maxAliens)
    {
        var live = 0;
        for (int i = 0; i < alienPool.Count; i++)
        {
            var alien = alienPool[i];
            if (!alien)
            {
                alienPool.RemoveAt(i);
                --i;
                continue;
            }

            if (alien.activeInHierarchy)
                ++live;
        }

        return live < maxAliens;
    }

    public void ReturnToPool(GameObject alien)
    {
        alien.SetActive(false);
    }
}