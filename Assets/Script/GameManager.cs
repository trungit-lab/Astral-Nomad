using NQTrung;
using Solar;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public enum GameState
{
    Menu,
    InGame,
    FightBoss,
    Pause,
    Win,
    GameOver
};

public enum GameMode
{
    Normal,
    Survival
};

public class GameManager : SingletonMono<GameManager>
{
    public Status status;

    [NonSerialized]
    public AmountPlanetData amountConfigData;
    public DPSParameters DPSParameters;
    public ChapterDataConfig chapterDataConfig;

    public GameState gameCurrentState;
    public GameMode currentGameMode;
    public float totalTimePlay;
    public float timePlay;
    int currentTime;
    [SerializeField] private GameObject UIGameOver;
    [SerializeField] private GameObject UIWin;
    [SerializeField] private GameObject[] phase;
    [SerializeField] private Player _playerPrefab;
    private Player _player;
    [SerializeField] private Camera _cam;
    [SerializeField] GameObject[] BGMap;
    [SerializeField] GameObject BGTutorial;


    public Action OnGainExp;

    public Player Player => _player;

    protected override void Awake()
    {
        base.Awake();
        _player = Instantiate(_playerPrefab, Vector3.zero, Quaternion.identity);
        _player.gameObject.SetActive(false);
    }

    private GameState _stateBeforePause = GameState.InGame;

    // Leaves Pause and returns to the state the game was paused from.
    public void ResumeFromPause()
    {
        if (gameCurrentState == GameState.Pause)
            gameCurrentState = _stateBeforePause;
    }

    public void ChangeGameState(GameState gameState)
    {
        if (gameState == GameState.Pause && gameCurrentState != GameState.Pause)
            _stateBeforePause = gameCurrentState;

        gameCurrentState = gameState;
        
        if (gameState == GameState.Win)
        {
            HUDSystem.Instance.HideAll();
            HUDSystem.Instance.Show<WinPanel>();
            StartCoroutine(BingBang());
            _player.PlayerNon();
            AudioManager.instance.StopAlternatingMusic();
            AudioManager.instance.PlaySFX(Tags.BigBang, this.gameObject);
            LogicUIPlayer.Instance?.BgFadeOut(0.5f);
        }

        if (gameState == GameState.GameOver)
        {
            //UIGameOver.SetActive(true);
            _player.PlayerNon();
            AudioManager.instance.StopAlternatingMusic();
            AudioManager.instance.PlaySFX(Tags.Defeat, this.gameObject);

            // Hide in game panel and show lose panel
            Panel inGamePanel = HUDSystem.Instance.GetActivePanel<InGamePanel>();
            if (inGamePanel != null) inGamePanel.Hide();
            HUDSystem.Instance.Show<LosePanel>();
        } else if (gameState == GameState.InGame)
        {
            Time.timeScale = 1f;
            _player.Playerable();
            //HUDSystem.Instance.GetActivePanel<InGamePanel>().SetShieldUI(false);
        } else if (gameState == GameState.Pause)
        {
            Time.timeScale = 0f;
        } else if (gameState == GameState.Menu)
        {
            AudioManager.instance.PlayAlternatingMusic(Tags.MainBG1, Tags.MainBG2);
            //LevelManager.instance.OnUpdateProgress(LogicPointAbsore.instance.totalPoint);
            //LogicPointAbsore.instance.totalPoint = 0;
            //LevelManager.instance.SaveLevel();
            _player.PlayerNon();
        }

        if (gameCurrentState != GameState.InGame && gameCurrentState != GameState.Pause && gameCurrentState != GameState.FightBoss)
        {
            _player.gameObject.SetActive(false);
        }

    }
    public bool IsGameState(GameState gameState)
    {
        if (gameCurrentState == gameState)
            return true;
        else
            return false;
    }

    public void ChangeGameMode(GameMode gameMode)
    {
        currentGameMode = gameMode;
    }
    public bool IsGameMode(GameMode gameMode)
    {
        if (currentGameMode == gameMode)
            return true;
        else
            return false;
    }

    private void Start()
    {
        SaveManager.Instance.save.CountSession++;
        SaveManager.Instance.Save();
        Application.targetFrameRate = 60;
        totalTimePlay = 1200f;
        timePlay = totalTimePlay;
        currentTime = (int)timePlay;
        
        if (GameData.InGame)
        {
            var selectLv = GameData.selectedLvIndex;
            int chapterLenght = chapterDataConfig.chapterDataList[GameData.selectedMapIndex].chapterphase.Length;
            for (int i = 0; i < chapterLenght; i++)
            {
                var phase = chapterDataConfig.chapterDataList[GameData.selectedMapIndex].chapterphase[i];
                if (selectLv >= phase.startLv && selectLv <= phase.endLv)
                {
                    if (phase.bossData == null)
                    {
                        SpawnPlanets.instance.SetBossData(chapterDataConfig.bossDefault);
                        break;
                    }
                    SpawnPlanets.instance.SetBossData(phase.bossData);
                    break;
                }
            }
            if(selectLv == chapterDataConfig.chapterDataList[GameData.selectedMapIndex].maxLv - 1)
            {
                var bossObj = chapterDataConfig.chapterDataList[GameData.selectedMapIndex].finalBossData;
                SpawnPlanets.instance.SetBossData(bossObj);
            }
            StartGame();
            //ActiveBGMap(SaveManager.Instance.save.selectedLvIndex);
            HUDSystem.Instance.Hide<OpenPanel>();
            GameData.InGame = false;
        }    
        else ChangeGameState(GameState.Menu);
    }

    private void Update()
    {
        if (IsGameState(GameState.InGame) && currentGameMode == GameMode.Survival)
        {
            timePlay -= Time.deltaTime;
            if (timePlay <= 0)
            {
                timePlay = 0;
                ChangeGameState(GameState.GameOver);
            }
        }
        // OnChangeTimePlay((int)timePlay);
        if (AchivementManager.instance.isEneterAchive)
        {
            if (_player.characterType >= CharacterType.BlackHole)
            {
                AchivementManager.instance.UpdateProgress(AchivementType.Betrayal, 1);
                AchivementManager.instance.isEneterAchive = false;
            }
        }
    }

    // public void OnChangeTimePlay(int time)
    // {
    //     if (time != currentTime)
    //     {
    //         currentTime = time;
    //         if (IsGameMode(GameMode.Survival))
    //         {
    //             if (currentTime == 1080)
    //             {
    //                 //SpawnPlanets.instance.AdjustSpawnRates(CharacterType.Asteroid);
    //             }
    //             else if (currentTime == 960)
    //             {
    //                 //SpawnPlanets.instance.AdjustSpawnRates(CharacterType.Planet);
    //             }
    //             else if (currentTime == 840)
    //             {
    //                 //SpawnPlanets.instance.AdjustSpawnRates(CharacterType.LifePlanet);
    //             }
    //             else if (currentTime == 720)
    //             {
    //                 //SpawnPlanets.instance.AdjustSpawnRates(CharacterType.GasGiant);
    //             }
    //             else if (currentTime == 600)
    //             {
    //                 //SpawnPlanets.instance.AdjustSpawnRates(CharacterType.Star);
    //             }
    //             else if (currentTime == 360)
    //             {
    //                 // SpawnPlanets.instance.AdjustSpawnRates(CharacterType.NeutronStar);
    //             }
    //             else if (currentTime == 240)
    //             {
    //                 //SpawnPlanets.instance.AdjustSpawnRates(CharacterType.BigBang);
    //             }
    //         }
    //     }
    //
    // }

    public void StartGame()
    {
        StageSystem.instance.StartGame();
        LogicNewGame();
    }

    private void LogicNewGame()
    {
        AudioManager.instance.PlayAlternatingMusic(Tags.IngameBG1, Tags.IngameBG2);
        ChangeGameState(GameState.InGame);
        ChangeGameMode(GameMode.Normal);
        var a = HUDSystem.Instance.Show<InGamePanel>();
        a.Init();
        if (StageSystem.instance.currentGameStageType == GameStageTypes.Tutorial)
        {
            BGTutorial.SetActive(true);
        }
        else
        {
            BGMap[GameData.selectedMapIndex].SetActive(true);
        }
    }
    private IEnumerator BingBang()
    {
        phase[0].SetActive(true);
        phase[1].SetActive(false);
        yield return new WaitForSeconds(5f);
        phase[0].SetActive(false);
        phase[1].SetActive(true);
        AudioManager.instance.PlaySFX(Tags.Victory, this.gameObject);
    }

    private void OnApplicationQuit()
    {
        SavePlayerProgress();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SavePlayerProgress();
        }
    }

    private void SavePlayerProgress()
    {
        SaveManager.Instance.SavePlayerPosition(_player, _cam);
        SaveManager.Instance.SaveSatellites(_player);
        SaveManager.Instance.save.haveData = true;
        SaveManager.Instance.Save();
    }

    protected override void OnAwake()
    {
        
    }
}