using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Solar;
using UnityEngine;

public class UpdateStatusCharacter : MonoBehaviour
{
    //[SerializeField] GameObject lvlupPopup;
    public Character owner;
    private int currentMass;
    private int requiredMass;
    private int currentGenerateType;
    // int _characterType;
    public GameObject vfxLevelup;
    public bool EvoByButton = false;
    private InGamePanel _ingamePanel;

    private SpawnAirSpace _spawnAirSpace;

    private float _currentScaleMass;
    private float _scaleMass;
    private Coroutine _levelUpCoroutine = null;

    private void Awake()
    {
        _spawnAirSpace = GetComponent<SpawnAirSpace>();
        owner.isDead = true;
    }

    public void Init()
    {
        //if (lvlupPopup == null) return;

        requiredMass = (int)owner.stats.massRequired;
        SetKill();
        // _characterType = (int)owner.characterType;
        if (owner.isPlayer)
        {
            SpawnPlanets.instance.OnInit();
        }

        owner.isDead = false;
        // Restore HP when initializing
        owner.RestoreFullHp();
        OnChangeMass((int)owner.stats.baseHp);
        owner.tf.localScale = Vector3.one * owner.stats.beginSize;

        _scaleMass = 0.1f * (requiredMass - owner.rb.mass);
        _currentScaleMass = owner.rb.mass;
    }

    public void UpdateStat()
    {
        UpdateInfoCharacter((int)owner.stats.baseHp);
    }

    private void OnEnable()
    {
        if(owner != null && owner.isPlayer) GameManager.instance.OnGainExp += HandleGainExp;
    }

    private void HandleGainExp()
    {
        OnChangeMass((int)owner.rb.mass);
    }

    private void OnDisable()
    {
        if (_levelUpCoroutine != null)
        {
            StopCoroutine(_levelUpCoroutine);
            _levelUpCoroutine = null;
        }

        if (GameManager.instance != null)
            GameManager.instance.OnGainExp -= HandleGainExp;
    }

    //private void Update()
    //{
    //    if (Input.GetKeyDown(KeyCode.K)) LevelBattleSystem.instance.ShowNextLevelUp();
    //    if (Input.GetKeyDown(KeyCode.A)) CollectedResourcesManager.instance.CollectingDarkMatter(10000);
    //}

    public void HandleDeath()
    {
        if (owner.characterType == CharacterType.Star || owner.characterType == CharacterType.Planet || owner.characterType == CharacterType.EnemyChaser || owner.characterType == CharacterType.EnemyDeployer || owner.characterType == CharacterType.EnemyShooter)
            AudioManager.instance.PlaySFX(Tags.Destroy, owner.gameObject);

        if (owner.characterType == CharacterType.Star || owner.characterType == CharacterType.EnemyChaser || owner.characterType == CharacterType.EnemyDeployer || owner.characterType == CharacterType.EnemyShooter)
            VfxManager.instance.PlanetDestroyVfx(owner.tf.position, owner.tf.rotation);

        ClearAllDataWhenDie(owner.host);

        if (owner.characterType == CharacterType.Meteoroid || owner.characterType == CharacterType.MeteoroidGolden)
        {
            owner.AllWhenDie();
            owner.isBasicReSpawn = false;
        }

        if (owner.characterType == CharacterType.Boss)
        {
            AudioManager.instance?.PlaySFX(Tags.EntityDestroy, owner.gameObject);
            StageDataTypes.KillBoss.AddStageData(1);
        }
        else if (owner.characterType == CharacterType.Meteoroid)
            StageDataTypes.DestroyMeteorite.AddStageData(1);

        StardushSpawner.ins.OnCharacterDestroyed(owner);

        // notify to spawn star dust
        if (_spawnAirSpace)
        {
            for (int i = _spawnAirSpace.spawnedAirSpaces.Count - 1; i >= 0; i--)
            {
                var airSpace = _spawnAirSpace.spawnedAirSpaces[i];
                if (airSpace == null)
                    continue;

                VfxManager.instance.AirSpaceDestroyVfx(airSpace.transform.position, airSpace.transform.rotation);
                AlienSpawnManager.Instance.ReturnToPool(airSpace);
            }

            _spawnAirSpace.spawnedAirSpaces.Clear();
        }

        if (owner.isPlayer && !GameManager.instance.IsGameState(GameState.Win))
        {
            var listLevelStats = SpawnPlanets.instance.CharacterInfos[CharacterType.Star].statLevels;
            SpawnPlanets.instance.ActiveCharacter(owner, owner.characterType);
            owner.UpdateNewStat(0, listLevelStats[0]);

            // GAME OVER
            GameManager.instance.ChangeGameState(GameState.GameOver);
        }
        else
        {
            SpawnPlanets.instance.DeActiveCharacter(owner);
        }

        if (owner != null && owner.isPlayer)
        {
            if (_levelUpCoroutine != null)
            {
                StopCoroutine(_levelUpCoroutine);
                _levelUpCoroutine = null;
            }
        }
    }

    public void UpdateInfoCharacter(int newMass)
    {
        var listLevelStats = SpawnPlanets.instance.CharacterInfos[CharacterType.Star].statLevels;

        if (owner.characterType == CharacterType.Star)
        {
            int newLevel = owner.LevelStatIndex;
            for (int i = owner.LevelStatIndex; i < listLevelStats.Count; i++)
            {
                if (newMass >= listLevelStats[i].massRequired)
                {
                    newLevel = i;
                } else
                    break;
            }
            owner.InvokeIncreaseType();

            if (newLevel != owner.LevelStatIndex && owner.LevelStatIndex != -1)
            {
                owner.UpdateSprite(listLevelStats[newLevel]);

                if (owner.isPlayer && owner.isActiveAndEnabled && _levelUpCoroutine == null)
                {
                    _levelUpCoroutine = StartCoroutine(OnOffVfxLvlup(2));
                }
                    
                owner.UpdateNewStat(newLevel, listLevelStats[newLevel]);
                QuestCounterIds.EvolveStarLevel.UpdateQuestData(1);

                owner.tf.localScale = Vector3.one * listLevelStats[newLevel].beginSize;

            }

            if (newLevel + 1 < listLevelStats.Count)
                requiredMass = (int)listLevelStats[newLevel + 1].massRequired;

            SetKill();
            SetSatellites();

            if (Mathf.Abs(newMass - _currentScaleMass) >= _scaleMass)
            {
                _currentScaleMass = newMass;
                owner.tf.DOScale(Vector3.one * (1 + (_currentScaleMass / requiredMass ) * (owner.stats.maxSize - owner.stats.beginSize) ), 0.3f);
            }

        }


        if (owner.isPlayer)
        {
            if (_ingamePanel == null)
                _ingamePanel = HUDSystem.Instance.GetActivePanel<InGamePanel>();

            if (_ingamePanel)
            {
                _ingamePanel.SetMassTxt((int)owner.rb.mass, requiredMass);
                _ingamePanel.SetImagePLayer();
                //_ingamePanel.SetPlanetUI();
                _ingamePanel.HealthBarUpdate(owner.CurrentHp, owner.MaxHp);
            }
            //LogicUIPlayer.Instance.UpdateInfo(SpawnPlanets.instance.CharacterInfos[ct], SpawnPlanets.instance.CharacterInfos[ct2]);
        }
    }

    private void ClearAllDataWhenDie(Character host)
    {
        if (host)
        {
            if (host.listSatellites.Contains(owner))
            {
                host.listSatellites.Remove(owner);
                owner.transform.SetParent(null);

                if (host.isPlayer)
                {
                    var a = HUDSystem.Instance.GetActivePanel<InGamePanel>();
                    a.UpdateListPlanet();
                }

                var b = gameObject.GetComponent<LevelPlanet>();
                b.UnlinkPlanet();

                // host.AddToSatellitesList();
            }
            host.onSatteliteChange?.Invoke();
            host = null;
            owner.isCapture = false;
        }
    }

    public void OnChangeMass(int newMass)
    {
        //if (currentMass != newMass)
        //{
        //    UpdateInfoCharacter(newMass);
        //    currentMass = newMass;
        //}

        UpdateInfoCharacter(newMass);
        currentMass = newMass;
    }

    public void OnChangeGenerateType(int newType)
    {
        if (currentGenerateType < newType) // lên cấp generalityType
        {
            owner.AllWhenDie();
            owner.isBasicReSpawn = false;
            owner.InvokeChangeGener();
        }
        currentGenerateType = newType;
    }

    private void CheckCharacterTypeChange(int previousType)
    {
        if ((int)owner.characterType > previousType)
        {
            if (owner.isPlayer && SaveManager.Instance.save.CanShowAd && EvoByButton)
            {
                //lvlupPopup.SetActive(true);
            }
        }
    }

    void SetKill()
    {
        if (owner.characterType == CharacterType.LifePlanet)
        {
            owner.Kill = 0;
        } else if (owner.characterType < CharacterType.LifePlanet)
        {
            owner.Kill = -1;
        }
    }

    void SetSatellites()
    {
        switch (owner.characterType)
        {
            case CharacterType.LifePlanet:
                // if (owner.satellites2.Count > 0)
                //     ClearSatellitesFollowCharacterType(owner.satellites2, CharacterType.Planet);
                // if (owner.satellites2.Count > 0)
                //     ClearSatellitesFollowCharacterType(owner.satellites2, CharacterType.LifePlanet);
                break;

            case CharacterType.GasGiant:
                if (owner.listSatellites.Count > 0)
                    ClearSatellitesFollowCharacterType(owner.listSatellites, CharacterType.Planet);
                if (owner.listSatellites.Count > 0)
                    ClearSatellitesFollowCharacterType(owner.listSatellites, CharacterType.LifePlanet);
                break;

            case CharacterType.Star:
                if (owner.listSatellites.Count > 0)
                    ClearSatellitesFollowCharacterType(owner.listSatellites, CharacterType.Meteoroid);
                if (owner.listSatellites.Count > 0)
                    ClearSatellitesFollowCharacterType(owner.listSatellites, CharacterType.Asteroid);
                if (owner.listSatellites.Count > 0)
                    ClearSatellitesFollowCharacterType(owner.listSatellites, CharacterType.GasGiant);
                break;
        }
    }

    void ClearSatellitesFollowCharacterType(List<Character> lst, CharacterType characterType)
    {
        List<Character> charactersToRemove = new List<Character>();

        foreach (Character c in lst)
        {
            if (c.characterType == characterType)
            {
                if (c.host.listSatellites.Contains(c))
                {
                    charactersToRemove.Add(c);
                }
            }
        }

        foreach (Character c in charactersToRemove)
        {
            if (c.host.listSatellites.Contains(c))
            {
                c.host.listSatellites.Remove(c);
                // c.host.AddToSatellitesList();
                if (c.host.listSatellites.Count >= 2)
                {
                    float angleStart = Mathf.Atan2(c.tf.position.y - c.host.tf.position.y, c.tf.position.x - c.host.tf.position.x);
                    c.SortSatellites();
                }
            }

            c.host = null;
            c.isCapture = false;
            c.tf.SetParent(null);
        }
    }

    private IEnumerator OnOffVfxLvlup(float time)
    {
        vfxLevelup.SetActive(true);
        yield return new WaitForSeconds(time);
        vfxLevelup.SetActive(false);
        _levelUpCoroutine = null;

        if (owner.isPlayer && !owner.isDead)
            LevelBattleSystem.instance.ShowNextLevelUp();
    }
}
