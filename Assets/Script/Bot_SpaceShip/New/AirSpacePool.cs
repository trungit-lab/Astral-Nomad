using UnityEngine;
using System.Collections.Generic;

public class AirSpacePool : MonoBehaviour
{
    public static AirSpacePool Instance { get; private set; }

    [SerializeField] private GameObject airPrefab;
    [SerializeField] private int initialPoolSize = 10;

    private Queue<GameObject> airPool = new Queue<GameObject>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Init();
            return;
        }

        Destroy(gameObject);
    }

    void Init()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            GameObject air = Instantiate(airPrefab, transform);
            air.SetActive(false);
            airPool.Enqueue(air);
        }
    }

    public GameObject GetAirSpace(Vector3 position)
    {
        GameObject air = null;
        while (airPool.Count > 0)
        {
            air = airPool.Dequeue();

            if (!air)
                continue;

            air.SetActive(true);
            break;
        }

        if (!air)
        {
            air = Instantiate(airPrefab, transform);
        }

        air.transform.position = position;
        return air;
    }

    public void ReturnToPool(GameObject air)
    {
        air.SetActive(false);
        airPool.Enqueue(air);
    }
}