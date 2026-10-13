
using AYellowpaper.SerializedCollections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPlanets : FastSingleton<SpawnPlanets>
{
    //public List<CharacterInfo> CharacterInfos;
    public SerializedDictionary<CharacterType, CharacterInfo> CharacterInfos = new();
    //public AsteroidGroup asteroidGroupPrefab;
    //public Transform tfPooling;
    //public Transform tfGroupParent;
    //public Transform tfCharacterParent;   
    //[SerializeField] private Player player;
    public Camera _camera;
    //float FarFromPlayerY;
    //float FarFromPlayerX;
    //public List<Transform> RespawnPointList = new List<Transform>();
    //public List<AsteroidGroup> asteroidGroups;
    //public List<GroupPlanet> groupPlanetsPrefab;
    //public Character LifePlanetEvoDonePrefab;
    //public List<GroupPlanet> groupPlanets;
    //List<Character> AsteroidList = new List<Character>();
    //List<Character> PlanetList = new List<Character>();
    //List<Character> LifePlanetList = new List<Character>();
    //List<Character> LifePlanetEvoDoneList = new List<Character>();
    //List<Character> GasGiantList = new List<Character>();
    //List<Character> StarList = new List<Character>();
    //List<Character> NeutronStarList = new List<Character>();
    //List<Character> BlackHoleList = new List<Character>();
    
    public Dictionary<CharacterType, float> Timers = new Dictionary<CharacterType, float>();
    
    int indexGroupPlanet;
    float timerGroupPlanet;
    float timerGroupAsteroid;

    public void OnInit()
    {
        _camera = Camera.main;
        //UpdateDistanceSpawn();
        //UpdateRespawnPointList();
        indexGroupPlanet = -1;
        //timerGroupPlanet = GameManager.instance.status.timerReSpawnCharacter;
        //timerGroupAsteroid = GameManager.instance.status.timerReSpawnCharacter;
        SetUpTimer(GameManager.instance.status.timerReSpawnCharacter);
        //AdjustSpawnRates(player.characterType);
        //for (int i = 0; i < RespawnPointList.Count; i++)
        //{
        //    AsteroidGroup asteroidGroup = Instantiate(asteroidGroupPrefab, tfGroupParent);
        //    asteroidGroups.Add(asteroidGroup);
        //    asteroidGroup.id = i;
        //    asteroidGroup.gameObject.SetActive(false);
        //}
        //foreach (var group in groupPlanetsPrefab)
        //{
        //    GroupPlanet groupPlanet = Instantiate(group, tfGroupParent);
        //    groupPlanets.Add(groupPlanet);
        //    groupPlanet.transform.localPosition = SpawnerCharacter();
        //    groupPlanet.gameObject.SetActive(false);
        //}

        //if (CharacterInfos[CharacterType.Asteroid].characterPrefab != null)
        //{
        //    for (int i = 0; i < 20; i++)
        //    {
        //        Character newCharacter = Instantiate(CharacterInfos[CharacterType.Asteroid].characterPrefab, tfPooling);
        //        AsteroidList.Add(newCharacter);
        //        newCharacter.gameObject.SetActive(false);
        //    }
        //}

        //if (CharacterInfos[CharacterType.Planet].characterPrefab != null)
        //{
        //    for (int i = 0; i < 20; i++)
        //    {
        //        Character newCharacter = Instantiate(CharacterInfos[CharacterType.Planet].characterPrefab, tfPooling);
        //        PlanetList.Add(newCharacter);
        //        newCharacter.gameObject.SetActive(false);
        //    }
        //}

        //if (CharacterInfos[CharacterType.LifePlanet].characterPrefab != null)
        //{
        //    for (int i = 0; i < 10; i++)
        //    {
        //        Character newCharacter = Instantiate(CharacterInfos[CharacterType.LifePlanet].characterPrefab, tfPooling);
        //        LifePlanetList.Add(newCharacter);
        //        newCharacter.gameObject.SetActive(false);
        //    }
        //}

        //if (LifePlanetEvoDonePrefab != null)
        //{
        //    for (int i = 0; i < 10; i++)
        //    {
        //        Character newCharacter = Instantiate(LifePlanetEvoDonePrefab, tfPooling);
        //        LifePlanetEvoDoneList.Add(newCharacter);
        //        newCharacter.gameObject.SetActive(false);
        //    }
        //}

        //if (CharacterInfos[CharacterType.GasGiant].characterPrefab != null)
        //{
        //    for (int i = 0; i < 20; i++)
        //    {
        //        Character newCharacter = Instantiate(CharacterInfos[CharacterType.GasGiant].characterPrefab, tfPooling);
        //        GasGiantList.Add(newCharacter);
        //        newCharacter.gameObject.SetActive(false);
        //    }
        //}

        //if (CharacterInfos[CharacterType.Star].characterPrefab != null)
        //{
        //    for (int i = 0; i < 10; i++)
        //    {
        //        Character newCharacter = Instantiate(CharacterInfos[CharacterType.Star].characterPrefab, tfPooling);
        //        StarList.Add(newCharacter);
        //        newCharacter.gameObject.SetActive(false);
        //    }
        //}

        //if (CharacterInfos[CharacterType.NeutronStar].characterPrefab != null)
        //{
        //    for (int i = 0; i < 10; i++)
        //    {
        //        Character newCharacter = Instantiate(CharacterInfos[CharacterType.NeutronStar].characterPrefab, tfPooling);
        //        NeutronStarList.Add(newCharacter);
        //        newCharacter.gameObject.SetActive(false);
        //    }
        //}

        //if (CharacterInfos[CharacterType.BlackHole].characterPrefab != null)
        //{
        //    for (int i = 0; i < 5; i++)
        //    {
        //        Character newCharacter = Instantiate(CharacterInfos[CharacterType.BlackHole].characterPrefab, tfPooling);
        //        BlackHoleList.Add(newCharacter);
        //        newCharacter.gameObject.SetActive(false);
        //    }
        //}
    }

    //private void Update()
    //{
    //    if (GameManager.instance.IsGameState(GameState.InGame))
    //    {
    //        Timers[CharacterType.Asteroid] -= Time.deltaTime;
    //        if (Timers[CharacterType.Asteroid] <= 0)
    //        {
    //            ActivePlanet(AsteroidList, CharacterType.Asteroid);
    //            Timers[CharacterType.Asteroid] = GameManager.instance.status.timerReSpawnCharacter;
    //            //Timers[CharacterType.Asteroid] = 1f;
    //        }

    //        Timers[CharacterType.Planet] -= Time.deltaTime;
    //        if (Timers[CharacterType.Planet] <= 0)
    //        {
    //            ActivePlanet(PlanetList, CharacterType.Planet);
    //            Timers[CharacterType.Planet] = GameManager.instance.status.timerReSpawnCharacter;
    //            // Timers[CharacterType.Planet] = 1f;
    //        }

    //        Timers[CharacterType.LifePlanet] -= Time.deltaTime;
    //        if (Timers[CharacterType.LifePlanet] <= 0)
    //        {
    //            ActivePlanet(LifePlanetList, CharacterType.LifePlanet);
    //            ActivePlanet(LifePlanetEvoDoneList, CharacterType.LifePlanet);
    //            Timers[CharacterType.LifePlanet] = GameManager.instance.status.timerReSpawnCharacter;
    //        }


    //        Timers[CharacterType.GasGiant] -= Time.deltaTime;
    //        if (Timers[CharacterType.GasGiant] <= 0)
    //        {
    //            ActivePlanet(GasGiantList, CharacterType.GasGiant);
    //            Timers[CharacterType.GasGiant] = GameManager.instance.status.timerReSpawnCharacter;
    //            // Timers[CharacterType.GasGiant] = 1f;
    //        }

    //        Timers[CharacterType.Star] -= Time.deltaTime;
    //        if (Timers[CharacterType.Star] <= 0)
    //        {
    //            ActivePlanet(StarList, CharacterType.Star);
    //            Timers[CharacterType.Star] = GameManager.instance.status.timerReSpawnCharacter;
    //            //Timers[CharacterType.Star] = 1f;
    //        }

    //        Timers[CharacterType.NeutronStar] -= Time.deltaTime;
    //        if (Timers[CharacterType.NeutronStar] <= 0)
    //        {
    //            ActivePlanet(NeutronStarList, CharacterType.NeutronStar);
    //            Timers[CharacterType.NeutronStar] = GameManager.instance.status.timerReSpawnCharacter;
    //            //Timers[CharacterType.NeutronStar] = 1f;
    //        }

    //        Timers[CharacterType.BlackHole] -= Time.deltaTime;
    //        if (Timers[CharacterType.BlackHole] <= 0)
    //        {
    //            ActivePlanet(BlackHoleList, CharacterType.BlackHole);
    //            Timers[CharacterType.BlackHole] = GameManager.instance.status.timerReSpawnCharacter;
    //            //Timers[CharacterType.BlackHole] = 1f;
    //        }

    //        OnChangeIndexGroupPlanet(GameManager.instance.amountConfigData.amountGroupPlanet);

    //        timerGroupPlanet -= Time.deltaTime;
    //        if (timerGroupPlanet <= 0)
    //        {
    //            ActiveGroupPlanet(indexGroupPlanet);
    //            timerGroupPlanet = GameManager.instance.status.timerReSpawnCharacter;
    //        }


    //        timerGroupAsteroid -= Time.deltaTime;
    //        if (timerGroupAsteroid <= 0)
    //        {
    //            ActiveGroupAsteroid();
    //            timerGroupAsteroid = GameManager.instance.status.timerReSpawnCharacter;
    //        }

    //    }
    //}


    //public Vector3 SpawnerCharacter()
    //{
    //    float xPos = Random.Range(FarFromPlayerX * 1.5f, (GameManager.instance.status.coefficientActiveGameObject - 1.5f) * FarFromPlayerX);
    //    float yPos = Random.Range(FarFromPlayerY * 1.5f, (GameManager.instance.status.coefficientActiveGameObject - 1.5f) * FarFromPlayerY);
    //    xPos = RamdomValue(xPos);
    //    yPos = RamdomValue(yPos);
    //    return new Vector2(player.tf.position.x + xPos, player.tf.position.y + yPos);
    //}

    //public Vector3 SpawnerCharacter2()
    //{
    //    float dis = FarFromPlayerX > FarFromPlayerY ? FarFromPlayerX : FarFromPlayerY;
    //    float minDistance = dis * 1.5f;
    //    float maxDistance = (GameManager.instance.status.coefficientActiveGameObject - 1.5f) * dis;

    //    // Tính khoảng cách ngẫu nhiên từ player
    //    float distance = Random.Range(minDistance, maxDistance);

    //    // Tạo một hướng ngẫu nhiên
    //    Vector2 randomDirection = Random.insideUnitCircle.normalized;

    //    // Tính toán vị trí mới sao cho nó cách player một khoảng distance theo hướng randomDirection
    //    Vector3 newPosition = player.tf.position + new Vector3(randomDirection.x, randomDirection.y, 0) * distance;

    //    return newPosition;
    //}

    //public Vector3 ReSpawnerAsterrooidGroup()
    //{
    //    float distance = FarFromPlayerX > FarFromPlayerY ? FarFromPlayerX : FarFromPlayerY;
    //    Vector3 dir = player.mainVelocity.normalized;
    //    Vector3 offset = dir * Mathf.Abs(distance) * 2.5f;
    //    if (dir == Vector3.zero)
    //    {
    //        offset = new Vector3(distance * 2.5f, distance * 2.5f, 0);
    //    }
    //    return player.tf.position + offset;
    //}
    public void SetBossData(CharacterInfo bossInfo)
    {
        CharacterInfos[CharacterType.Boss] = bossInfo;
    }
    public float RamdomValue(float n)
    {
        float number = n;
        int randomValue = Random.Range(0, 2);
        if (randomValue == 0)
        {
            number = -n;
        }
        else if (randomValue == 1)
        {
            number = n;
        }
        return number;
    }

    public void DeActiveCharacter(Character character)
    {
        if (!character.isPlayer)
        {
            character.EvolutionDone = false;
            character.gameObject.SetActive(false);
            character.AllWhenDie();

        }
        else
        {
            if (ReSpawnPlayer.Instance.lifeCount > 1)
                StartCoroutine(ReSpawnPlayer.Instance.GoTele());
            else
                ReSpawnPlayer.Instance.ResPlayer();
        }
        
        character.ClearSatellites();
    }

    public void ActiveCharacter(Character character, CharacterType type)
    {
        if (!character.isPlayer)
        {
            character.gameObject.SetActive(false);
            //character.tf.localPosition = SpawnerCharacter2();
            character.InitVelocity(1f, 2f);// = RandomInitialVelocity(1f, 1.2f);
            character.externalVelocity = Vector2.zero;
            character.circleCollider2D.enabled = true;
        }

        if (type == CharacterType.Meteoroid)
            character.rb.mass = 2;
        else if (type == CharacterType.BlackHole)
            character.rb.mass = Random.Range(100000, 800000);
        else
        {
            //if (character.isPlayer)
            //    character.rb.mass = GetRequiredMass(type);
            //else
            //    character.rb.mass = Random.Range(GetRequiredMass(type), character.);
        }

        character.gameObject.SetActive(true);
    }

    public Vector2 RandomInitialVelocity(float limit1, float limit2)
    {
        float randomX = Random.value > 0.5f ? Random.Range(limit1, limit2) : Random.Range(-limit2, -limit1);
        float randomY = Random.value > 0.5f ? Random.Range(limit1, limit2) : Random.Range(-limit2, -limit1);
        var initVec2 = new Vector2(randomX, randomY);

        var initMoveSpeed = 1;
        
        return initVec2.normalized * initMoveSpeed;
    }

    public int GetRequiredMass(CharacterType characterType)
    {
        int mass = CharacterInfos[characterType].requiredMass;
        return mass;
    }

    public string GetNamePlanet(CharacterType characterType)
    {
        string name = CharacterInfos[characterType].namePlanet;
        return name;
    }

    //public Sprite GetSpritePlanet(CharacterType characterType)
    //{
    //    Sprite image = CharacterInfos[characterType].sprite;
    //    return image;
    //}

    // public int GetMaxOrbit1(CharacterType characterType)
    // {
    //     int maxorbit1 = CharacterInfos[characterType].maxOrbit1;
    //     return maxorbit1;
    // }
    //
    // public int GetMaxOrbit2(CharacterType characterType)
    // {
    //     int maxorbit2 = CharacterInfos[characterType].maxOrbit2;
    //     return maxorbit2;
    // }

    public float GetScalePlanet(CharacterType characterType)
    {
        float scale;
        scale = CharacterInfos[characterType].scale.x;
        return scale;
    }


    //public void DeActiveAllCharacter()
    //{
    //    foreach (AsteroidGroup ag in asteroidGroups)
    //    {
    //        ag.gameObject.SetActive(false);
    //    }
    //    foreach (Character c in PoolingCharacter.instance.characterPool)
    //    {
    //        if (c.gameObject.activeSelf)
    //        {
    //            if (c.myFamily != player.myFamily)
    //            {
    //                c.gameObject.SetActive(false);
    //                c.isSetup = true;
    //            }
    //        }
    //    }
    //    for (int i = 0; i < groupPlanets.Count; i++)
    //    {
    //        if (groupPlanets[i].gameObject.activeSelf)
    //        {
    //            groupPlanets[i].gameObject.SetActive(false);
    //            groupPlanets[i].masterStar.isSetup = true;
    //            foreach (var c in groupPlanets[i].characterChilds)
    //            {
    //                c.isSetup = true;
    //            }
    //        }
    //    }
    //    foreach (Character c in AsteroidList)
    //    {
    //        if (c.gameObject.activeSelf)
    //        {
    //            if (c.myFamily != player.myFamily)
    //            {
    //                c.gameObject.SetActive(false);
    //                c.isSetup = true;
    //            }
    //        }
    //    }
    //    foreach (Character c in PlanetList)
    //    {
    //        if (c.gameObject.activeSelf)
    //        {
    //            if (c.myFamily != player.myFamily)
    //            {
    //                c.gameObject.SetActive(false);
    //                c.isSetup = true;
    //            }
    //        }
    //    }
    //    foreach (Character c in LifePlanetList)
    //    {
    //        if (c.gameObject.activeSelf)
    //        {
    //            if (c.myFamily != player.myFamily)
    //            {
    //                c.gameObject.SetActive(false);
    //                c.isSetup = true;
    //            }
    //        }
    //    }
    //    foreach (Character c in GasGiantList)
    //    {
    //        if (c.gameObject.activeSelf)
    //        {
    //            if (c.myFamily != player.myFamily)
    //            {
    //                c.gameObject.SetActive(false);
    //                c.isSetup = true;
    //            }
    //        }
    //    }
    //    foreach (Character c in StarList)
    //    {
    //        if (c.gameObject.activeSelf)
    //        {
    //            if (c.myFamily != player.myFamily)
    //            {
    //                c.gameObject.SetActive(false);
    //                c.isSetup = true;
    //            }
    //        }
    //    }
    //    foreach (Character c in NeutronStarList)
    //    {
    //        if (c.gameObject.activeSelf)
    //        {
    //            if (c.myFamily != player.myFamily)
    //            {
    //                c.gameObject.SetActive(false);
    //                c.isSetup = true;
    //            }
    //        }
    //    }
    //    foreach (Character c in BlackHoleList)
    //    {
    //        if (c.gameObject.activeSelf)
    //        {
    //            if (c.myFamily != player.myFamily)
    //            {
    //                c.gameObject.SetActive(false);
    //                c.isSetup = true;
    //            }
    //        }
    //    }

    //}

    //public void ActiveAllCharacter()
    //{
    //    foreach (AsteroidGroup ag in asteroidGroups)
    //    {
    //        ag.gameObject.SetActive(true);
    //    }
    //    foreach (Character c in PoolingCharacter.instance.characterPool)
    //    {
    //        if (c.isSetup)
    //        {
    //            c.gameObject.SetActive(true);
    //        }
    //    }
    //    for (int i = 0; i < groupPlanets.Count; i++)
    //    {
    //        if (groupPlanets[i].masterStar.isSetup)
    //        {
    //            groupPlanets[i].gameObject.SetActive(true);
    //        }
    //    }

    //    foreach (Character c in AsteroidList)
    //    {
    //        if (c.isSetup)
    //        {
    //            c.gameObject.SetActive(true);
    //        }
    //    }
    //    foreach (Character c in PlanetList)
    //    {
    //        if (c.isSetup)
    //        {
    //            c.gameObject.SetActive(true);
    //        }
    //    }
    //    foreach (Character c in LifePlanetList)
    //    {
    //        if (c.isSetup)
    //        {
    //            c.gameObject.SetActive(true);
    //        }
    //    }
    //    foreach (Character c in GasGiantList)
    //    {
    //        if (c.isSetup)
    //        {
    //            c.gameObject.SetActive(true);
    //        }
    //    }
    //    foreach (Character c in StarList)
    //    {
    //        if (c.isSetup)
    //        {
    //            c.gameObject.SetActive(true);
    //        }
    //    }
    //    foreach (Character c in NeutronStarList)
    //    {
    //        if (c.isSetup)
    //        {
    //            c.gameObject.SetActive(true);
    //        }
    //    }
    //    foreach (Character c in BlackHoleList)
    //    {
    //        if (c.isSetup)
    //        {
    //            c.gameObject.SetActive(true);
    //        }
    //    }
    //}

    //public void UpdateDistanceSpawn()
    //{
    //    FarFromPlayerY = _camera.orthographicSize;
    //    FarFromPlayerX = FarFromPlayerY * (float)_camera.pixelWidth / _camera.pixelHeight;
    //}

    //public void UpdateRespawnPointList()
    //{
    //    float distance = FarFromPlayerY > FarFromPlayerX ? FarFromPlayerY : FarFromPlayerX;
    //    RespawnPointList[0].transform.position = player.tf.position + new Vector3(0, distance * (GameManager.instance.status.coefficientActiveGameObject + 1) / 2, 0);
    //    RespawnPointList[1].transform.position = player.tf.position + new Vector3(distance * GameManager.instance.status.coefficientActiveGameObject / 2, -distance * GameManager.instance.status.coefficientActiveGameObject / 2, 0);
    //    RespawnPointList[2].transform.position = player.tf.position + new Vector3(-distance * GameManager.instance.status.coefficientActiveGameObject / 2, -distance * GameManager.instance.status.coefficientActiveGameObject / 2, 0);
    //}

    public void ActivePlanet(List<Character> lst, CharacterType type)
    {
        int maxPlanet = 0;
        switch (type)
        {
            case CharacterType.Asteroid:
                maxPlanet = GameManager.instance.amountConfigData.amountAsteroid;
                break;
            case CharacterType.Planet:
                maxPlanet = GameManager.instance.amountConfigData.amountPlanet;
                break;
            case CharacterType.LifePlanet:
                maxPlanet = GameManager.instance.amountConfigData.amountLifePlanet;
                break;
            case CharacterType.GasGiant:
                maxPlanet = GameManager.instance.amountConfigData.amountGasGiant;
                break;
            case CharacterType.Star:
                maxPlanet = GameManager.instance.amountConfigData.amountStar;
                break;
            case CharacterType.NeutronStar:
                maxPlanet = GameManager.instance.amountConfigData.amountNeutronStar;
                break;
            case CharacterType.BlackHole:
                maxPlanet = GameManager.instance.amountConfigData.amountBlackHole;
                break;
        }
        if (CountLiveCharacter(lst) < maxPlanet)
        {
            foreach (Character c in lst)
            {
                if (!c.gameObject.activeSelf)
                {
                    //StartCoroutine(WaitTimeActivePlanet(c, type, 1f));
                    ActiveCharacter(c, type);
                    if (c.EvolutionDone)
                    {
                        c.Kill = (int)Random.Range(1, 32);
                    }
                    //Timers[type] = GameManager.instance.status.timerReSpawnCharacter;
                    break;
                }
            }
        }

    }

    public int CountLiveCharacter(List<Character> lst)
    {
        int count = 0;
        foreach (Character c in lst)
        {
            if (c.gameObject.activeSelf)
            {
                count++;
            }
        }
        return count;
    }

    public void SetUpTimer(float startTime)
    {
        Timers[CharacterType.Asteroid] = startTime;
        Timers[CharacterType.Planet] = startTime;
        Timers[CharacterType.LifePlanet] = startTime;
        Timers[CharacterType.GasGiant] = startTime;
        Timers[CharacterType.Star] = startTime;
        Timers[CharacterType.NeutronStar] = startTime;
        Timers[CharacterType.BlackHole] = startTime;
    }


    public void OnChangeIndexGroupPlanet(int index)
    {
        if (indexGroupPlanet != index)
        {
            /*for (int i = 0; i < groupPlanets.Count; i++)
            {
                if (i <= index)
                {
                    groupPlanets[i].gameObject.SetActive(true);
                    groupPlanets[i].OnInit();
                }
                else
                {
                    groupPlanets[i].gameObject.SetActive(false);
                }

            }*/
            indexGroupPlanet = index;
        }

    }

    //public void ActiveGroupPlanet(int index)
    //{
    //    int count = 0;
    //    foreach (GroupPlanet gp in groupPlanets)
    //    {
    //        if (gp.gameObject.activeSelf)
    //            count++;
    //    }
    //    if (index > count - 1)
    //    {
    //        foreach (GroupPlanet gp in groupPlanets)
    //        {
    //            if (!gp.gameObject.activeSelf)
    //            {
    //                gp.transform.position = SpawnerCharacter2();
    //                gp.gameObject.SetActive(true);
    //                gp.OnInit();
    //                break;
    //            }
    //        }
    //    }
    //}

    //public void ActiveGroupAsteroid()
    //{
    //    int count = 0;
    //    foreach (GroupPlanet gp in groupPlanets)
    //    {
    //        if (gp.gameObject.activeSelf)
    //            count++;
    //    }
    //    if (GameManager.instance.amountConfigData.amountAsteroidGroup > count - 1)
    //    {
    //        foreach (AsteroidGroup ga in asteroidGroups)
    //        {
    //            if (!ga.gameObject.activeSelf)
    //            {
    //                foreach (Character c in ga.characters)
    //                {
    //                    c.tf.SetParent(ga.transform);
    //                }
    //                ga.transform.localPosition = RespawnPointList[ga.id].localPosition;
    //                ga.gameObject.SetActive(true);
    //                foreach (Character c in ga.characters)
    //                {
    //                    c.tf.SetParent(null);
    //                }
    //                break;
    //            }
    //        }
    //    }
    //}
}
