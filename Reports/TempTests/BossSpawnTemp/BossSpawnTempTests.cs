// TEMPORARY diagnostic test (ImprovementPlan step A). Delete before the final commit.
// Game code lives in Assembly-CSharp, which an asmdef cannot reference, so everything goes through reflection.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class BossSpawnTempTests
{
    const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy;
    const string TutorialKey = "__CurrentTutorialStep";
    const float TimeScale = 10f;

    // Game time (seconds) before which the boss must be on screen.
    static float BossDeadline
    {
        get
        {
            var env = Environment.GetEnvironmentVariable("BOSS_TEST_DEADLINE");
            return float.TryParse(env, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : 320f;
        }
    }

    readonly List<string> _log = new List<string>();
    readonly List<string> _exceptions = new List<string>();
    bool _hadTutorialKey;
    int _oldTutorialStep;
    string _savePath, _saveBackup;

    static Type T(string name)
    {
        var asm = AppDomain.CurrentDomain.GetAssemblies().First(a => a.GetName().Name == "Assembly-CSharp");
        var t = asm.GetType(name) ?? asm.GetTypes().FirstOrDefault(x => x.Name == name);
        if (t == null) throw new Exception("Type not found: " + name);
        return t;
    }

    static object Get(object target, string name)
    {
        var type = target as Type ?? target.GetType();
        var inst = target is Type ? null : target;
        for (var t = type; t != null; t = t.BaseType)
        {
            var f = t.GetField(name, All | BindingFlags.DeclaredOnly);
            if (f != null) return f.GetValue(inst);
            var p = t.GetProperty(name, All | BindingFlags.DeclaredOnly);
            if (p != null) return p.GetValue(inst);
        }
        throw new Exception($"Member not found: {type.Name}.{name}");
    }

    static void Set(object target, string name, object value)
    {
        var type = target as Type ?? target.GetType();
        var inst = target is Type ? null : target;
        for (var t = type; t != null; t = t.BaseType)
        {
            var f = t.GetField(name, All | BindingFlags.DeclaredOnly);
            if (f != null) { f.SetValue(inst, value); return; }
            var p = t.GetProperty(name, All | BindingFlags.DeclaredOnly);
            if (p != null && p.CanWrite) { p.SetValue(inst, value); return; }
        }
        throw new Exception($"Member not found: {type.Name}.{name}");
    }

    static object Call(object target, string name, params object[] args)
    {
        var type = target as Type ?? target.GetType();
        var inst = target is Type ? null : target;
        for (var t = type; t != null; t = t.BaseType)
        {
            var m = t.GetMethods(All | BindingFlags.DeclaredOnly).FirstOrDefault(x => x.Name == name && !x.IsGenericMethod && x.GetParameters().Length == args.Length);
            if (m != null) return m.Invoke(inst, args);
        }
        throw new Exception($"Method not found: {type.Name}.{name}");
    }

    static object CallGeneric(object target, string name, Type typeArg)
    {
        for (var t = target.GetType(); t != null; t = t.BaseType)
        {
            var m = t.GetMethods(All | BindingFlags.DeclaredOnly).FirstOrDefault(x => x.Name == name && x.IsGenericMethod && x.GetParameters().All(p => p.HasDefaultValue));
            if (m != null)
            {
                var g = m.MakeGenericMethod(typeArg);
                return g.Invoke(target, g.GetParameters().Select(p => p.DefaultValue).ToArray());
            }
        }
        throw new Exception($"Generic method not found: {name}");
    }

    void Note(string msg)
    {
        _log.Add(msg);
        Debug.Log("[BossProbe] " + msg);
    }

    void OnLog(string condition, string stackTrace, LogType type)
    {
        if (type != LogType.Exception && type != LogType.Assert) return;
        var first = (stackTrace ?? "").Split('\n').Take(6);
        _exceptions.Add(condition + "\n    " + string.Join("\n    ", first));
    }

    [SetUp]
    public void SetUp()
    {
        _log.Clear();
        _exceptions.Clear();
        // The game writes to the shared editor save and PlayerPrefs: back both up.
        _savePath = Application.persistentDataPath + "/data.ss";
        _saveBackup = _savePath + ".bossprobe-backup";
        if (File.Exists(_savePath) && !File.Exists(_saveBackup))
            File.Copy(_savePath, _saveBackup, false);
        _hadTutorialKey = PlayerPrefs.HasKey(TutorialKey);
        _oldTutorialStep = PlayerPrefs.GetInt(TutorialKey, 0);
        PlayerPrefs.SetInt(TutorialKey, -1); // tutorial completed
        PlayerPrefs.Save();
        Application.logMessageReceived += OnLog;
    }

    [TearDown]
    public void TearDown()
    {
        Application.logMessageReceived -= OnLog;
        Time.timeScale = 1f;
        if (_hadTutorialKey) PlayerPrefs.SetInt(TutorialKey, _oldTutorialStep);
        else PlayerPrefs.DeleteKey(TutorialKey);
        PlayerPrefs.Save();
        try
        {
            if (File.Exists(_saveBackup))
            {
                File.Copy(_saveBackup, _savePath, true);
                File.Delete(_saveBackup);
            }
        }
        catch (Exception e) { Debug.LogWarning("[BossProbe] could not restore save: " + e.Message); }
    }

    [UnityTest, Timeout(600000)] public IEnumerator Chapter1_Level01_BossAppears() { yield return Run(0); }
    [UnityTest, Timeout(600000)] public IEnumerator Chapter1_Level05_BossAppears() { yield return Run(4); }
    [UnityTest, Timeout(600000)] public IEnumerator Chapter1_Level10_BossAppears() { yield return Run(9); }

    // Step B: the boss pool is removed before the boss phase; SpawnUnit must rebuild it instead of dying.
    [UnityTest, Timeout(600000)] public IEnumerator Chapter1_Level01_BossPoolMissing_StillSpawns() { yield return Run(0, true); }

    // Step E: levels 1-10 each start with their own DataStage-n.
    [UnityTest, Timeout(600000)]
    public IEnumerator Chapter1_AllLevels_LoadOwnStage()
    {
        LogAssert.ignoreFailingMessages = true;
        var loaded = new List<string>();
        for (int level = 0; level < 10; level++)
        {
            var gameData = T("GameData");
            Set(gameData, "InGame", false);
            Set(gameData, "selectedLvIndex", 0);
            Set(gameData, "selectedMapIndex", 0);
            SceneManager.LoadScene("Main", LoadSceneMode.Single);
            for (int i = 0; i < 30; i++) yield return null;
            var stage = Get(T("StageSystem"), "instance");
            Assert.AreEqual(10, ((IList)Get(stage, "listMaps")).Count, "StageSystem.listMaps.Count");
            var mapPanel = CallGeneric(Get(T("HUDSystem"), "Instance"), "Show", T("MapPanel"));
            yield return null;
            yield return null;
            Set(mapPanel, "selectedMapIndex", 0);
            Set(gameData, "selectedMapIndex", 0);
            Call(((IList)Get(mapPanel, "levelItems"))[level], "PlayBtnOnClick");
            yield return null;
            var data = Get(stage, "stageData") as UnityEngine.Object;
            var states = (IList)Get(data, "states");
            loaded.Add($"level {level + 1}: {data.name} bossPhaseTrigger={Get(states[states.Count - 1], "timeToTrigger")}");
            Assert.AreEqual($"DataStage-{level + 1}", data.name);
            Time.timeScale = 1f;
        }
        var dir = Path.Combine(Application.dataPath, "../Reports/Logs");
        Directory.CreateDirectory(dir);
        File.WriteAllLines(Path.Combine(dir, "bossprobe_all_levels.txt"), loaded);
    }

    // ---- Client-test bug fixes (BUG-03/04/07/08/09) ----

    IEnumerator LoadMain(bool inGame, int level)
    {
        var gameData = T("GameData");
        Set(gameData, "InGame", inGame);
        Set(gameData, "selectedLvIndex", level);
        Set(gameData, "selectedMapIndex", 0);
        SceneManager.LoadScene("Main", LoadSceneMode.Single);
        for (int i = 0; i < 30; i++) yield return null;
    }

    void WriteFixLog(string name)
    {
        var dir = Path.Combine(Application.dataPath, "../Reports/Logs");
        Directory.CreateDirectory(dir);
        File.WriteAllLines(Path.Combine(dir, name), _log.Concat(new[] { "--- exceptions ---" }).Concat(_exceptions.Distinct()));
    }

    // BUG-08: Next / Replay reload the scene with GameData.InGame = true.
    [UnityTest, Timeout(300000)]
    public IEnumerator Fix_Bug08_ReloadIntoLevel_StartsWithoutException()
    {
        LogAssert.ignoreFailingMessages = true;
        yield return LoadMain(false, 0);
        for (int round = 0; round < 6; round++)
        {
            _exceptions.Clear();
            yield return LoadMain(true, 1);
            var stage = Get(T("StageSystem"), "instance");
            var gm = Get(T("GameManager"), "instance");
            var data = Get(stage, "stageData") as UnityEngine.Object;
            Note($"round {round}: running={Get(T("StageSystem"), "isGameRunning")} state={Get(gm, "gameCurrentState")} stage={(data ? data.name : "null")} tutorialSystem={(Get(stage, "_tutorialStageSystem") != null)} exceptions={_exceptions.Count}");
            var nre = _exceptions.Where(e => e.Contains("NullReferenceException")).ToList();
            WriteFixLog("fixcheck_bug08.txt");
            Assert.IsEmpty(nre, string.Join("\n", nre));
            Assert.IsTrue((bool)Get(T("StageSystem"), "isGameRunning"), "isGameRunning");
            Assert.AreEqual("InGame", Get(gm, "gameCurrentState").ToString());
            Assert.AreEqual("DataStage-2", data.name);
        }

        // The failing order, forced: StartGame before StageSystem.Start has built the tutorial system.
        yield return LoadMain(false, 0);
        _exceptions.Clear();
        var st = Get(T("StageSystem"), "instance");
        Set(st, "_tutorialStageSystem", null);
        Call(Get(T("GameManager"), "instance"), "StartGame");
        yield return null;
        Note($"forced order: running={Get(T("StageSystem"), "isGameRunning")} tutorialSystem={(Get(st, "_tutorialStageSystem") != null)} exceptions={_exceptions.Count}");
        WriteFixLog("fixcheck_bug08.txt");
        Assert.IsTrue((bool)Get(T("StageSystem"), "isGameRunning"), "isGameRunning (forced order)");
        Assert.IsEmpty(_exceptions.Where(e => e.Contains("NullReferenceException")).ToList());
    }

    // BUG-03 + BUG-09 + BUG-04 in one match.
    [UnityTest, Timeout(300000)]
    public IEnumerator Fix_Bug03_09_04_PauseLanguageLoseReward()
    {
        LogAssert.ignoreFailingMessages = true;
        yield return LoadMain(true, 0);
        var gm = Get(T("GameManager"), "instance");
        var hud = Get(T("HUDSystem"), "Instance");
        var save = Get(Get(T("SaveManager"), "Instance"), "save");
        _exceptions.Clear();

        Set(save, "LanguageCount", 3); // BUG-09: no locale at this index
        for (int round = 0; round < 3; round++)
        {
            var inGamePanel = CallGeneric(hud, "GetActivePanel", T("InGamePanel"));
            Assert.NotNull(inGamePanel, "InGamePanel");
            Call(inGamePanel, "OnSettingBtn");
            yield return null;
            yield return null;
            Note($"round {round} paused: state={Get(gm, "gameCurrentState")} timeScale={Time.timeScale} LanguageCount={Get(save, "LanguageCount")}");
            Assert.AreEqual("Pause", Get(gm, "gameCurrentState").ToString());
            Assert.AreEqual(0f, Time.timeScale);
            var setting = CallGeneric(hud, "GetActivePanel", T("SettingPanel"));
            Assert.NotNull(setting, "SettingPanel");
            Call(setting, "OnContinuesClick");
            yield return null;
            Note($"round {round} resumed: state={Get(gm, "gameCurrentState")} timeScale={Time.timeScale}");
            Assert.AreEqual("InGame", Get(gm, "gameCurrentState").ToString());
            Assert.Greater(Time.timeScale, 0f); // the game runs at its own speed (1.2)
        }
        Assert.AreEqual(1, (int)Get(save, "LanguageCount"), "LanguageCount falls back to 1");
        WriteFixLog("fixcheck_bug03_09_04.txt");
        Assert.IsEmpty(_exceptions.Where(e => e.Contains("ArgumentOutOfRange")).ToList());

        // BUG-04: lose with mass 100 -> shown 5, credited 5.
        var player = Get(gm, "Player");
        ((Rigidbody2D)Get(player, "rb")).mass = 100f;
        int before = (int)Get(save, "ownedDarkMatter");
        Call(gm, "ChangeGameState", Enum.Parse(T("GameState"), "GameOver"));
        for (int i = 0; i < 5; i++) yield return null;
        int after = (int)Get(save, "ownedDarkMatter");
        var lose = CallGeneric(hud, "GetActivePanel", T("LosePanel"));
        string shown = lose != null ? (string)Get(Get(lose, "darkMatterCount"), "text") : "no panel";
        Note($"lose: before={before} after={after} credited={after - before} shown={shown}");
        WriteFixLog("fixcheck_bug03_09_04.txt");
        Assert.AreEqual("5", shown);
        Assert.AreEqual(5, after - before);
    }

    // BUG-07: a new day clears the claimed flag of daily quests.
    [UnityTest, Timeout(300000)]
    public IEnumerator Fix_Bug07_NewDay_ClearsDailyClaimedFlags()
    {
        LogAssert.ignoreFailingMessages = true;
        yield return LoadMain(false, 0);
        var qs = Get(T("QuestSystem"), "instance");
        var save = Get(Get(T("SaveManager"), "Instance"), "save");
        var claimed = (IList)Get(Get(qs, "_questSavedData"), "lstClaimedQuestIds");
        var daily = new List<string>(); var other = new List<string>();
        foreach (var q in (IEnumerable)Get(Get(qs, "configData"), "listQuests"))
        {
            var id = (string)Get(q, "questId");
            bool isDaily = (Convert.ToInt32(Get(q, "questType")) & Convert.ToInt32(Enum.Parse(T("QuestTypes"), "Daily"))) != 0;
            (isDaily ? daily : other).Add(id);
            if (!claimed.Contains(id)) claimed.Add(id);
        }
        Set(save, "loginDay", DateTime.Today.AddDays(-1));
        _exceptions.Clear();
        Call(qs, "Init");
        var now = ((IList)Get(Get(qs, "_questSavedData"), "lstClaimedQuestIds")).Cast<string>().ToList();
        Note($"daily={string.Join(",", daily)} other={string.Join(",", other)} claimedAfterNewDay={string.Join(",", now)}");
        WriteFixLog("fixcheck_bug07.txt");
        Assert.IsNotEmpty(daily, "there are daily quests");
        foreach (var id in daily) Assert.IsFalse(now.Contains(id), "daily quest still claimed: " + id);
        foreach (var id in other) Assert.IsTrue(now.Contains(id), "non-daily quest lost its flag: " + id);
        // Same day again: flags set today must stay.
        claimed = (IList)Get(Get(qs, "_questSavedData"), "lstClaimedQuestIds");
        claimed.Add(daily[0]);
        Call(qs, "Init");
        Assert.IsTrue(((IList)Get(Get(qs, "_questSavedData"), "lstClaimedQuestIds")).Contains(daily[0]), "same-day claim kept");
        Assert.IsEmpty(_exceptions);
    }

    IEnumerator Run(int levelIndex, bool dropBossPool = false)
    {
        LogAssert.ignoreFailingMessages = true;
        var gameData = T("GameData");
        Set(gameData, "InGame", false);
        Set(gameData, "selectedLvIndex", 0);
        Set(gameData, "selectedMapIndex", 0);

        SceneManager.LoadScene("Main", LoadSceneMode.Single);
        for (int i = 0; i < 30; i++) yield return null;

        var stageType = T("StageSystem");
        var stage = Get(stageType, "instance");
        var gm = Get(T("GameManager"), "instance");
        Assert.NotNull(stage, "StageSystem.instance");
        Assert.NotNull(gm, "GameManager.instance");
        Note($"scene loaded; gameStageType={Get(stage, "currentGameStageType")} listMaps={((IList)Get(stage, "listMaps")).Count}");

        // Same path as the player: open the map panel (chapter 1) and press the level button.
        var hud = Get(T("HUDSystem"), "Instance");
        var mapPanel = CallGeneric(hud, "Show", T("MapPanel"));
        yield return null;
        yield return null;
        Assert.NotNull(mapPanel, "MapPanel");
        Set(mapPanel, "selectedMapIndex", 0);
        Set(gameData, "selectedMapIndex", 0);
        var items = (IList)Get(mapPanel, "levelItems");
        Note($"map panel level items={items.Count}");
        Assert.Less(levelIndex, items.Count, "level item exists");
        Call(items[levelIndex], "PlayBtnOnClick");
        yield return null;
        // Exceptions before this point come from unloading the previous scene, not from this run.
        var sceneLoadExceptions = _exceptions.Distinct().ToList();
        _exceptions.Clear();
        if (dropBossPool)
        {
            var pools = (IDictionary)Get(Get(T("ObjectPool"), "Instance"), "poolDictionary");
            var bossKey = Enum.ToObject(T("CharacterType"), 20);
            Note($"dropping boss pool (had it: {pools.Contains(bossKey)})");
            pools.Remove(bossKey);
        }

        var stageData = Get(stage, "stageData") as UnityEngine.Object;
        var states = (IList)Get(stageData, "states");
        var bossTrigger = (float)Get(states[states.Count - 1], "timeToTrigger");
        var bossInfo = ((IDictionary)Get(Get(T("SpawnPlanets"), "instance"), "CharacterInfos"))[Enum.ToObject(T("CharacterType"), 20)] as UnityEngine.Object;
        Note($"level={levelIndex + 1} selectedLvIndex={Get(gameData, "selectedLvIndex")} stageData={stageData.name} phases={states.Count} bossPhaseTrigger={bossTrigger} bossInfo={(bossInfo ? bossInfo.name : "NULL")} isGameRunning={Get(stageType, "isGameRunning")} gameState={Get(gm, "gameCurrentState")}");

        // Step E: every chapter 1 level has its own stage data.
        Assert.AreEqual(10, ((IList)Get(stage, "listMaps")).Count, "StageSystem.listMaps.Count");
        Assert.AreEqual($"DataStage-{levelIndex + 1}", stageData.name, "stage data for this level");

        var player = Get(gm, "Player");
        var bossType = T("BaseBoss");
        int lastPhase = -1;
        float bossAt = -1f;
        string bossName = null;
        float bossHp = 0;
        float realStart = Time.realtimeSinceStartup;
        float pausedSince = -1f;
        int frame = 0;
        float afterBossUntil = -1f;

        while (true)
        {
            yield return null;
            frame++;
            float timer = (float)Get(stage, "gameTimer");
            float real = Time.realtimeSinceStartup - realStart;

            // Keep the idle player alive so the test measures the stage clock, not survival.
            Set(player, "currentHp", Get(player, "maxHp"));

            if (Time.timeScale == 0f)
            {
                if (pausedSince < 0f)
                {
                    pausedSince = real;
                    Note($"timeScale became 0 at gameTimer={timer:F1} gameState={Get(gm, "gameCurrentState")}");
                }
                if (real - pausedSince > 1f)
                {
                    Note("forcing timeScale back (paused > 1 s real time)");
                    Time.timeScale = TimeScale;
                    pausedSince = -1f;
                }
            }
            else
            {
                pausedSince = -1f;
                if (!Mathf.Approximately(Time.timeScale, TimeScale)) Time.timeScale = TimeScale;
            }

            int phase = (int)Get(stage, "currentStageIndex");
            if (phase != lastPhase)
            {
                Note($"phase {lastPhase} -> {phase} at gameTimer={timer:F1} (real {real:F1}s)");
                lastPhase = phase;
            }

            if (bossAt < 0f && frame % 5 == 0)
            {
                var bosses = UnityEngine.Object.FindObjectsByType(bossType, FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                if (bosses.Length > 0)
                {
                    bossAt = timer;
                    bossName = bosses[0].name;
                    bossHp = (float)Get(Get(bosses[0], "Character"), "maxHp");
                    afterBossUntil = timer + 15f;
                    Note($"BOSS ACTIVE at gameTimer={timer:F1} name={bossName} maxHp={bossHp} count={bosses.Length}");
                }
            }

            bool running = (bool)Get(stageType, "isGameRunning");
            if (!running && bossAt < 0f)
            {
                Note($"isGameRunning turned false at gameTimer={timer:F1} playerDead={Get(player, "isDead")} gameState={Get(gm, "gameCurrentState")}");
                break;
            }
            if (!running && bossAt >= 0f)
            {
                // The test keeps the player at full HP, so ramming can kill the boss and end the stage.
                Note($"game stopped after the boss appeared: gameState={Get(gm, "gameCurrentState")} (real {real:F1}s)");
                break;
            }
            if (bossAt >= 0f && timer >= afterBossUntil) break;
            if (bossAt < 0f && timer >= BossDeadline + 10f) { Note($"no boss by gameTimer={timer:F1}"); break; }
            if (real > 420f) { Note($"real-time limit hit at gameTimer={timer:F1}"); break; }
        }

        Note($"RESULT level={levelIndex + 1} stageData={stageData.name} bossAt={bossAt:F1} boss={bossName} bossMaxHp={bossHp} exceptions={_exceptions.Count}");
        var sb = new StringBuilder();
        foreach (var l in _log) sb.AppendLine(l);
        sb.AppendLine("--- exceptions (" + _exceptions.Count + ") ---");
        foreach (var e in _exceptions.Distinct().Take(20)) sb.AppendLine(e);
        sb.AppendLine("--- exceptions while loading the scene, not counted (" + sceneLoadExceptions.Count + ") ---");
        foreach (var e in sceneLoadExceptions.Take(20)) sb.AppendLine(e);
        var dir = Path.Combine(Application.dataPath, "../Reports/Logs");
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, $"bossprobe_level{levelIndex + 1:D2}{(dropBossPool ? "_nopool" : "")}.txt"), sb.ToString());

        Time.timeScale = 1f;
        Assert.GreaterOrEqual(bossAt, 0f, "Boss never appeared. See Reports/Logs/bossprobe_level*.txt");
        Assert.Less(bossAt, BossDeadline, "Boss appeared too late");
        Assert.AreEqual(0, _exceptions.Count, "Exceptions during run:\n" + string.Join("\n", _exceptions.Distinct().Take(5)));
    }
}
