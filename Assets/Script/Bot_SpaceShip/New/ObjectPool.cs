using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public static ObjectPool Instance;
    // [SerializeField] private DataForMode stageData;
    private Dictionary<CharacterType, List<Character>> poolDictionary;


    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
        }
    }

    public void InitializePools(DataForMode dataForMode)
    {
        poolDictionary = new Dictionary<CharacterType, List<Character>>();
        Dictionary<CharacterType, int> maxSizes = new Dictionary<CharacterType, int>();

        foreach (var state in dataForMode.states)
        {
            foreach (var unit in state.units)
            {
                if (unit.characterType == CharacterType.Spaceship) continue;

                if (!maxSizes.ContainsKey(unit.characterType))
                {
                    maxSizes[unit.characterType] = unit.maxNumber;
                } else
                {
                    maxSizes[unit.characterType] = Mathf.Max(maxSizes[unit.characterType], unit.maxNumber);
                }
            }
        }

        foreach (var kvp in maxSizes)
        {
            CharacterType type = kvp.Key;
            int maxSize = kvp.Value;
            InitializePools(type, maxSize);
        }
    }

    public void InitializePools(CharacterType characterType, int maxSize)
    {
        if (poolDictionary.ContainsKey(characterType))
            return;

        List<Character> objectPool = new List<Character>();
        var tr = transform;

        var prefab = SpawnPlanets.instance.CharacterInfos[characterType].characterPrefab;

        if (!prefab)
            return;

        for (int i = 0; i < maxSize; i++)
        {
            Character character = Instantiate(prefab, tr);
            character.gameObject.SetActive(false);
            // character.transform.parent = transform;
            objectPool.Add(character);
        }

        poolDictionary.Add(characterType, objectPool);
    }

    public Character SpawnFromPool(CharacterType type, Vector3 position, Quaternion rotation)
    {
        if (false == poolDictionary.TryGetValue(type, out List<Character> lstObjectPool))
            return null;

        // Pooled characters can be destroyed elsewhere (e.g. by bullets); drop them so they are never touched again.
        lstObjectPool.RemoveAll(c => !c);

        Character character = lstObjectPool.Find(c => !c.gameObject.activeSelf);

        if (!character)
        {
            var prefab = SpawnPlanets.instance.CharacterInfos[type].characterPrefab;

            if (!prefab)
                return null;

            for (int i = 0; i < 4; i++)
            {
                var tr = transform;

                character = Instantiate(prefab, tr);
                // Keep the spare instances inactive; only the returned one is activated below.
                character.gameObject.SetActive(false);
                lstObjectPool.Add(character);
            }

            poolDictionary[type] = lstObjectPool;
        }

        character.transform.SetPositionAndRotation(position, rotation);
        character.gameObject.SetActive(true);

        if (SpawnPlanets.instance.CharacterInfos[type] is NewEnemyInfo newEnemy)
        {
            //character.GetComponent<SpriteRenderer>().sprite = newEnemy.GetRandomVisual();
            var result = newEnemy.GetRandomVisual();
            character.VisualIndex = result.index;
            var sr = character.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sprite = result.sprite;
            }
        }

        if (character.orbitalRailgun != null) character.orbitalRailgun.gameObject.SetActive(false);
        return character;
    }

    public void ReturnToPool(CharacterType type, Character character)
    {
        character.gameObject.SetActive(false);
    }

    public bool CanSpawnMore(CharacterType type, int maxSize)
    {
        if (poolDictionary.TryGetValue(type, out List<Character> lstObjectPool) == false)
        {
            poolDictionary[type] = new List<Character>(2);

            return maxSize > 0;
        }

        var liveCount = 0;
        for (var i = lstObjectPool.Count - 1; i >= 0; i--)
        {
            if (!lstObjectPool[i])
            {
                lstObjectPool.RemoveAt(i);
                continue;
            }

            if (lstObjectPool[i].gameObject.activeSelf)
                liveCount++;
        }

        return liveCount < maxSize;
        // poolDictionary[type].Exists(c => !c.gameObject.activeSelf);
    }

    public void DisableAllExcept(CharacterType type)
    {
        foreach (var kvp in poolDictionary)
        {
            if (kvp.Key != type)
            {
                // Skip characters that were destroyed outside the pool, otherwise the boss spawn aborts here.
                kvp.Value.RemoveAll(c => !c);

                foreach (Character character in kvp.Value)
                {

                    if (character.host && character.host.isPlayer)
                        continue;

                    character.gameObject.SetActive(false);
                }
            }
        }
    }

    public void EnableAll()
    {
        foreach (var kvp in poolDictionary)
        {
            kvp.Value.RemoveAll(c => !c);

            foreach (Character character in kvp.Value)
            {
                character.gameObject.SetActive(true);
            }
        }
    }
}