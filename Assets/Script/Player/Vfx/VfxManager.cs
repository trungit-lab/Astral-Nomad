using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class VfxManager : MonoBehaviour
{
    //[SerializeField] private GameObject[] planetDestroyPrefabs;
    [SerializeField] private GameObject bossEndPrefab;
    [SerializeField] private GameObject CrashPrefab;
    [SerializeField] private GameObject ProjectHitPrefab;
    [SerializeField] private GameObject objDestroyPrefab;

    private Dictionary<GameObject, GameObject> activeVfxInstances;

    public static VfxManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeVfxInstances();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeVfxInstances()
    {
        activeVfxInstances = new Dictionary<GameObject, GameObject>();

        //foreach (var prefab in planetDestroyPrefabs)
        //    InitializePrefab(prefab);

        InitializePrefab(bossEndPrefab);
        InitializePrefab(CrashPrefab);
        InitializePrefab(objDestroyPrefab);
        InitializePrefab(ProjectHitPrefab);
    }

    private void InitializePrefab(GameObject prefab)
    {
        if (prefab != null)
        {
            GameObject obj = Instantiate(prefab, transform);
            obj.SetActive(false);
            activeVfxInstances[prefab] = obj;
        }
    }

    private GameObject GetFromPool(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (activeVfxInstances.TryGetValue(prefab, out GameObject obj))
        {
            if (obj != null)
            {
                obj.transform.position = position;
                obj.transform.rotation = rotation;
                obj.SetActive(true);
                return obj;
            }
            else
            {
                GameObject newObj = Instantiate(prefab, position, rotation, transform);
                activeVfxInstances[prefab] = newObj;
                return newObj;
            }
        }
        else
        {
            GameObject newObj = Instantiate(prefab, position, rotation, transform);
            activeVfxInstances[prefab] = newObj;
            return newObj;
        }
    }


    public void PlanetDestroyVfx(Vector3 position, Quaternion rotation)
    {
        GameObject vfx = GetFromPool(objDestroyPrefab, position, rotation);
        StartCoroutine(ReturnAfterTime(objDestroyPrefab, vfx, 2.0f));
    }

    public void EntityDestroyVfx(Vector3 position, Quaternion rotation)
    {
        GameObject vfx = GetFromPool(bossEndPrefab, position, rotation);
        StartCoroutine(ReturnAfterTime(bossEndPrefab, vfx, 2.0f));
    }

    public void CrashVfx(Vector3 position, Quaternion rotation)
    {
        GameObject vfx = GetFromPool(CrashPrefab, position, rotation);
        StartCoroutine(ReturnAfterTime(CrashPrefab, vfx, 2f));
    }

    public void AirSpaceDestroyVfx(Vector3 position, Quaternion rotation)
    {
        GameObject vfx = GetFromPool(objDestroyPrefab, position, rotation);
        StartCoroutine(ReturnAfterTime(objDestroyPrefab, vfx, 1.0f));
    }

    public void HitNotDieVFX(Vector3 position, Quaternion rotation)
    {
    //    GameObject vfx = GetFromPool(ProjectHitPrefab, position, rotation);
    //    StartCoroutine(ReturnAfterTime(ProjectHitPrefab, vfx, 1.0f));
    }

    private IEnumerator ReturnAfterTime(GameObject prefab, GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (obj != null && obj.activeSelf)
        {
            obj.SetActive(false);
        }
    }
}
