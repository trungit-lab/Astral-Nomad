// TEMPORARY test cases for the client test (see Reports/ClientTest/TestCases.md). Delete after the run; copy kept in Reports/ClientTest/source/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Solar;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ClientTestKit
{
    static readonly List<RunResult> runs = new List<RunResult>();

    // ---------------------------------------------------------------- group runner
    public static string[] GroupList(string group)
    {
        var all = typeof(Cases).GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(m => m.Name.StartsWith("TC_" + group + "_") && m.ReturnType == typeof(IEnumerator))
            .Select(m => m.Name).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        return all;
    }

    public static IEnumerator RunCase(string method, Action<Ctx> done)
    {
        Kit.Hook();
        var ctx = new Ctx { Id = method.Substring(3).Replace('_', '-') };
        ctx.Id = "TC-" + ctx.Id;
        Kit.Exceptions.Clear(); Kit.Errors.Clear();
        float t0 = Time.realtimeSinceStartup;
        Debug.Log("[CT] ===== BEGIN " + ctx.Id);
        var mi = typeof(Cases).GetMethod(method, BindingFlags.Public | BindingFlags.Static);
        var body = (IEnumerator)mi.Invoke(null, new object[] { ctx });
        Exception failure = null;
        yield return Co.Run(body, e => failure = e);
        Time.timeScale = 1f;
        if (failure != null)
        {
            ctx.Fail("Ngoại lệ trong lúc test: " + failure.GetType().Name + ": " + failure.Message);
            Debug.LogError("[CT] case crashed: " + failure);
        }
        if (!ctx.Decided) ctx.Untestable("Chưa có kết luận (ca không tự quyết)");
        if (Kit.Exceptions.Count > 0)
            ctx.Notes.Add("exception trong ca: " + Kit.Exceptions.Count + " (đầu tiên: " + Kit.Exceptions[0].Substring(0, Math.Min(160, Kit.Exceptions[0].Length)) + ")");
        ctx.Notes.Add(string.Format("thời gian thực {0:F0}s", Time.realtimeSinceStartup - t0));
        Kit.WriteResult(ctx);
        Debug.Log("[CT] ===== END " + ctx.Id + " => " + ctx.Result.status + " | " + ctx.Result.actual);
        done?.Invoke(ctx);
    }

    public static string[] PlayRuns => runs.Select(r => JsonUtility.ToJson(r)).ToArray();
    public static List<RunResult> Runs => runs;

    // Back up / restore the user's save around a whole run (called by the NUnit fixture).
    public static string BackupDir => Path.Combine(Kit.OutRoot, "..", "..", "Library", "ClientTestBackup");
}

public static partial class Cases
{
    // ---------------------------------------------------------------- helpers
    static Player P => GameManager.instance.Player;
    static GameManager GM => GameManager.instance;
    static SaveState S => SaveManager.Instance.save;

    static IEnumerator Boot(Ctx c, bool fresh = false, Action<SaveState> prep = null) { yield return Kit.LoadMain(fresh, prep); }

    static void SetProgress(SaveState s, int lvl0, int map = 0)
    {
        s.mapIndex = map;
        s.mapLevelIndices = new List<int> { lvl0, 0, 0 };
        if (map > 0) for (int i = 0; i < map; i++) s.mapLevelIndices[i] = 9;
    }

    static IEnumerator Settle(float real = 0.5f) { yield return Co.WaitReal(real); }

    static Button Btn(object owner, string field) => R.Get<Button>(owner, field);

    static IEnumerator BotFor(BotRun bot, float realSeconds, float realStart)
    {
        float end = Time.realtimeSinceStartup + realSeconds;
        while (Time.realtimeSinceStartup < end)
        {
            if (!bot.Tick(realStart)) yield break;
            yield return null;
        }
    }

    static BotRun NewBot(Ctx c, float speed = 0f, int level = 0, int attempt = 0)
    {
        var bot = new BotRun
        {
            res = new RunResult { level = level, attempt = attempt, speed = speed > 0 ? "x" + speed : "game (HUDSystem 1.2)" },
            speedOverride = speed,
        };
        bot.Begin();
        return bot;
    }

    static IEnumerator PickCards(float realSeconds = 12f)
    {
        float end = Time.realtimeSinceStartup + realSeconds;
        while (Time.realtimeSinceStartup < end)
        {
            var lvl = HUDSystem.Instance.GetActivePanel<PanelLevelUp>();
            if (lvl == null || !lvl.gameObject.activeInHierarchy) yield break;
            foreach (var card in lvl.GetComponentsInChildren<UpgradeStatUI>(false))
            {
                var b = card.GetComponentInChildren<Button>();
                if (b != null && b.IsInteractable()) { Kit.Click(b); break; }
            }
            yield return null;
        }
    }

    static void KillPlayer() { var p = P; p.TakeDamage(p.MaxHp * 10f + 1f); }

    static IEnumerator ToBossPhase(Ctx c)
    {
        // Same call StageSystem.NextStage makes when the phase clock reaches the last state.
        var ss = StageSystem.instance;
        ss.SetStageIndex(ss.stageData.states.Count - 1);
        yield return Co.Until(() => UnityEngine.Object.FindFirstObjectByType<BaseBoss>() != null, 15f);
    }

    // ================================================================ BOOT
    public static IEnumerator TC_BOOT_01(Ctx c)
    {
        yield return Boot(c, true);
        float tw = Time.realtimeSinceStartup;
        yield return Co.Until(() => Kit.Panel<OpenPanel>() != null, 10f);
        c.Note("OpenPanel hiện sau " + (Time.realtimeSinceStartup - tw).ToString("F1") + " s thêm kể từ khi scene Main nạp xong");
        yield return Co.WaitReal(1.5f);
        c.Note("panels=" + string.Join(",", HUDSystem.Instance.panels.Select(x => x.GetType().Name + (x.gameObject.activeInHierarchy ? "+" : "-"))) + " cached=" + string.Join(",", R.Get<List<Panel>>(HUDSystem.Instance, "_cachedPanels").Select(x => x.GetType().Name)) + " scene OpenPanel objs=" + string.Join(",", Resources.FindObjectsOfTypeAll<OpenPanel>().Select(x => x.name + (x.gameObject.activeInHierarchy ? "+" : "-"))));
        var open = Kit.Panel<OpenPanel>();
        var am = AudioManager.instance;
        c.Note("state=" + GM.gameCurrentState + " openPanel=" + (open != null) + " music=" + (am.musicSource.clip ? am.musicSource.clip.name : "none") + " playing=" + am.musicSource.isPlaying);
        yield return Kit.Shot(c, "menu");
        c.Check(GM.gameCurrentState == GameState.Menu && open != null && Kit.Exceptions.Count == 0,
            "Vào Menu, OpenPanel hiện, 0 exception", "state/panel/exception sai");
    }

    public static IEnumerator TC_BOOT_02(Ctx c)
    {
        yield return Boot(c, true);
        var s = Kit.ReadSaveFromDisk();
        var fileExists = File.Exists(Kit.SavePath);
        bool ok = fileExists && s != null && s.mapIndex == 0 && (s.mapLevelIndices == null || s.mapLevelIndices.All(x => x == 0))
                  && s.speedUpgradeLv == 1 && s.controllabilityUpgradeLv == 1 && s.massGainedUpgradeLv == 1 && s.dmgResistanceUpgradeLv == 1
                  && s.shieldPowerUpgradeLv == 1 && s.shieldRecoverRateUpgradeLv == 1 && s.technologyBoostUpgradeLv == 1
                  && s.moreUnitUpgradeLv == 1 && s.pointRateUpgradeLv == 1 && s.ownedDarkMatter == 0;
        c.Check(ok, "File data.ss tạo mới, mapIndex=0, level=0, 9 nâng cấp Lv1, tiền 0",
            "file=" + fileExists + " mapIndex=" + s?.mapIndex + " tiền=" + s?.ownedDarkMatter);
    }

    // ================================================================ TUT
    public static IEnumerator TC_TUT_01(Ctx c)
    {
        yield return Kit.LoadMain(true, null, false);
        bool ignore = R.Get<bool>(StageSystem.instance, "isIgnoreTutorial");
        var tss = R.Get<object>(StageSystem.instance, "_tutorialStageSystem");
        bool completed = (bool)R.Get<bool>(tss, "IsCompleted");
        yield return Kit.OpenMap(c);
        bool mapOpen = Kit.Panel<MapPanel>() != null;
        bool started = GM.gameCurrentState == GameState.InGame;
        var type = StageSystem.instance.currentGameStageType;
        c.Note("isIgnoreTutorial=" + ignore + " tutorialCompleted(prefs)=" + completed + " currentGameStageType=" + type + " mapPanel=" + mapOpen + " matchStarted=" + started);
        yield return Kit.Shot(c, "after_play");
        bool consistent = ignore ? (type == GameStageTypes.Normal && mapOpen) : (type == GameStageTypes.Tutorial && started);
        c.Check(consistent, ignore ? "Cờ bỏ qua tutorial BẬT → tutorial KHÔNG chạy: vào MapPanel (Normal)" : "Tutorial chạy",
            "Hành vi không khớp với cờ (ignore=" + ignore + ", type=" + type + ")");
    }

    public static IEnumerator TC_TUT_02(Ctx c)
    {
        yield return Kit.LoadMain(true, null, false);
        R.Set(StageSystem.instance, "isIgnoreTutorial", false);
        StageSystem.instance.InitGame(GameStageTypes.Tutorial, 0);
        var open = Kit.Panel<OpenPanel>();
        Kit.Click(Btn(open, "playBtn"));
        yield return Co.Until(() => GM.gameCurrentState == GameState.InGame, 8f);
        if (GM.gameCurrentState != GameState.InGame) { c.Blocked("Không vào được trận tutorial (state " + GM.gameCurrentState + ")"); yield break; }
        var bot = NewBot(c, 3f);
        bot.autoConsume = true;
        bot.maxGameSeconds = 480f;
        float rs = Time.realtimeSinceStartup;
        int lastStep = -2;
        bool shotMid = false;
        while (true)
        {
            if (!bot.Tick(rs)) break;
            int step = PlayerPrefs.GetInt("__CurrentTutorialStep", 0);
            if (step != lastStep) { c.Note("tutorial step -> " + step + " @real " + (Time.realtimeSinceStartup - rs).ToString("F0") + "s"); lastStep = step; }
            if (!shotMid && Time.realtimeSinceStartup - rs > 40) { shotMid = true; yield return Kit.Shot(c, "tutorial_mid"); }
            if (Time.realtimeSinceStartup - rs > 420) break;
            yield return null;
        }
        bot.End();
        int final = PlayerPrefs.GetInt("__CurrentTutorialStep", 0);
        yield return Kit.Shot(c, "tutorial_end");
        c.Note("kết thúc: outcome=" + bot.res.outcome + " step=" + final + " state=" + GM.gameCurrentState);
        if (final == -1) c.Pass("Tutorial hoàn tất (step=-1), state " + GM.gameCurrentState);
        else if (bot.res.outcome == "Thua") c.Fail("Người chơi chết trong tutorial ở step " + final);
        else c.Blocked("Bot không đi hết tutorial trong giới hạn; dừng ở step " + final + " (bot tổng quát chưa làm được thao tác của bước này)");
    }

    // ================================================================ MENU
    public static IEnumerator TC_MENU_01(Ctx c)
    {
        yield return Boot(c, true);
        var open = Kit.Panel<OpenPanel>();
        var names = new[] { "playBtn", "questBtn", "achieBtn", "upBtn" };
        var info = names.Select(n => { var b = Btn(open, n); return n + ":" + (b.gameObject.activeInHierarchy ? (b.interactable ? "ok" : "locked") : "hidden"); }).ToArray();
        yield return Kit.Shot(c, "menu");
        c.Check(names.All(n => Btn(open, n).gameObject.activeInHierarchy && Btn(open, n).interactable), "4 nút hiển thị và tương tác được: " + string.Join(", ", info), string.Join(", ", info));
    }

    public static IEnumerator TC_MENU_02(Ctx c)
    {
        yield return Boot(c, true);
        yield return Kit.OpenMap(c);
        yield return Kit.Shot(c, "map");
        c.Check(Kit.Panel<MapPanel>() != null && Kit.Panel<OpenPanel>() == null, "MapPanel hiện, OpenPanel ẩn", "MapPanel=" + (Kit.Panel<MapPanel>() != null) + " OpenPanel=" + (Kit.Panel<OpenPanel>() != null));
    }

    public static IEnumerator TC_MENU_03(Ctx c)
    {
        yield return Boot(c, true);
        Kit.Click(Btn(Kit.Panel<OpenPanel>(), "questBtn"));
        yield return Co.Until(() => Kit.Panel<QuestPanel>() != null, 4f);
        yield return Settle(0.8f);
        var q = Kit.Panel<QuestPanel>();
        yield return Kit.Shot(c, "quest");
        bool opened = q != null;
        string how = "Hide<QuestPanel>()";
        var back = q != null ? Kit.FindButtonUnder(q, "back") : null;
        if (back != null) { Kit.Click(back); how = "nút " + back.name; } else HUDSystem.Instance.Hide<QuestPanel>();
        yield return Settle(0.6f);
        bool openBack = Kit.Panel<OpenPanel>() != null;
        c.Note("đóng bằng " + how);
        c.Check(opened && openBack, "QuestPanel mở; sau khi đóng OpenPanel hiện lại", "opened=" + opened + " openPanelBack=" + openBack);
    }

    public static IEnumerator TC_MENU_04(Ctx c)
    {
        yield return Boot(c, true);
        Kit.Click(Btn(Kit.Panel<OpenPanel>(), "achieBtn"));
        yield return Co.Until(() => Kit.Panel<AchivementPanel>() != null, 4f);
        yield return Settle(0.8f);
        var p = Kit.Panel<AchivementPanel>();
        int items = p != null ? R.Get<Transform>(p, "achiveContent").childCount : -1;
        yield return Kit.Shot(c, "achievement");
        c.Check(p != null && items >= 8, "AchivementPanel mở, " + items + " mục", "panel=" + (p != null) + " số mục=" + items + " (cần 8; DisplayallAchive có được gọi?)");
    }

    static IEnumerator UpgradeGate(Ctx c, int lvl, bool expectOpen)
    {
        yield return Boot(c, true, s => SetProgress(s, lvl));
        yield return Settle(0.8f);
        Kit.Click(Btn(Kit.Panel<OpenPanel>(), "upBtn"));
        yield return Settle(1.0f);
        bool upg = Kit.Panel<UpgradePanel>() != null;
        bool note = Kit.Panel<NotifyPanel>() != null;
        yield return Kit.Shot(c, "after_click");
        c.Check(expectOpen ? upg : (!upg && note), expectOpen ? "UpgradePanel mở ở level 3" : "NotifyPanel hiện, UpgradePanel không mở", "upgradePanel=" + upg + " notifyPanel=" + note);
    }
    public static IEnumerator TC_MENU_05(Ctx c) { yield return UpgradeGate(c, 2, false); }
    public static IEnumerator TC_MENU_06(Ctx c) { yield return UpgradeGate(c, 3, true); }

    public static IEnumerator TC_MENU_07(Ctx c)
    {
        yield return Boot(c, true);
        yield return Kit.OpenMap(c);
        var map = Kit.Panel<MapPanel>();
        Kit.Click(Btn(map, "backBtn"));
        yield return Settle(0.8f);
        c.Check(Kit.Panel<OpenPanel>() != null && Kit.Panel<MapPanel>() == null, "Back về OpenPanel", "open=" + (Kit.Panel<OpenPanel>() != null) + " map=" + (Kit.Panel<MapPanel>() != null));
    }

    // ================================================================ MAP
    public static IEnumerator TC_MAP_01(Ctx c)
    {
        yield return Boot(c, true);
        yield return Kit.OpenMap(c);
        var map = Kit.Panel<MapPanel>();
        var btns = R.Get<List<Button>>(map, "mapButtons");
        var st = btns.Select(b => b.interactable).ToArray();
        yield return Kit.Shot(c, "map");
        c.Check(st.Length >= 3 && st[0] && !st[1] && !st[2], "Chapter 1 chọn được, 2-3 khoá: " + string.Join(",", st), "interactable=" + string.Join(",", st));
    }

    static string TmpText(object o, string f) { var t = R.Get<TextMeshProUGUI>(o, f); return t ? t.text : "null"; }

    public static IEnumerator TC_MAP_02(Ctx c)
    {
        yield return Boot(c, true, s => { s.mapIndex = 2; s.mapLevelIndices = new List<int> { 9, 9, 0 }; });
        yield return Kit.OpenMap(c);
        var map = Kit.Panel<MapPanel>();
        var seq = new List<string>();
        seq.Add(map.selectedMapIndex + ":" + TmpText(map, "mapNameTxt") + "/" + TmpText(map, "bossNameTxt"));
        for (int i = 0; i < 3; i++) { Kit.Click(Btn(map, "nextMapBtn")); yield return Settle(0.4f); seq.Add(map.selectedMapIndex + ":" + TmpText(map, "mapNameTxt") + "/" + TmpText(map, "bossNameTxt") + "/G" + GameData.selectedMapIndex); }
        yield return Kit.Shot(c, "chapter_after_next");
        for (int i = 0; i < 3; i++) { Kit.Click(Btn(map, "prevMapBtn")); yield return Settle(0.4f); seq.Add(map.selectedMapIndex + ":" + TmpText(map, "mapNameTxt") + "/" + TmpText(map, "bossNameTxt")); }
        c.Note(string.Join(" -> ", seq));
        // initial = chapter 3 (index 2); next wraps 0,1,2 ; prev wraps 1,0,2
        var idx = seq.Select(s => int.Parse(s.Split(':')[0])).ToArray();
        bool order = idx.SequenceEqual(new[] { 2, 0, 1, 2, 1, 0, 2 });
        bool names = seq.Any(s => s.Contains("galaxy-1") && s.Contains("Solar Eater")) && seq.Any(s => s.Contains("galaxy-2") && s.Contains("Rogue Pulsar")) && seq.Any(s => s.Contains("galaxy-3") && s.Contains("Void Leviathan"));
        c.Check(order && names, "Đi vòng 3 chapter đúng thứ tự; tên chapter/boss đúng", "thứ tự=" + string.Join(",", idx) + " tênĐúng=" + names);
    }

    public static IEnumerator TC_MAP_03(Ctx c)
    {
        yield return Boot(c, true);
        yield return Kit.OpenMap(c);
        var map = Kit.Panel<MapPanel>();
        var inter = map.levelItems.Select(i => R.Get<Button>(i, "playBtn").interactable).ToArray();
        bool clicked = Kit.Click(R.Get<Button>(map.levelItems[1], "playBtn"));
        yield return Settle(1f);
        bool started = GM.gameCurrentState == GameState.InGame;
        yield return Kit.Shot(c, "map_locked");
        bool ok = inter[0] && inter.Skip(1).All(x => !x) && !started;
        c.Check(ok, "Level 1 mở, 2–10 khoá (" + string.Join("", inter.Select(x => x ? "1" : "0")) + "); bấm level 2 không vào trận", "interactable=" + string.Join("", inter.Select(x => x ? "1" : "0")) + " clickedAccepted=" + clicked + " started=" + started);
    }

    public static IEnumerator TC_MAP_04(Ctx c)
    {
        var counts = new List<string>(); bool ok = true;
        foreach (var v in new[] { 0, 4, 9 })
        {
            yield return Boot(c, true, s => SetProgress(s, v));
            yield return Kit.OpenMap(c);
            var map = Kit.Panel<MapPanel>();
            int n = map.levelItems.Count(i => R.Get<Button>(i, "playBtn").interactable);
            counts.Add(v + "→" + n);
            if (n != v + 1) ok = false;
            if (v == 4) yield return Kit.Shot(c, "map_level4");
        }
        c.Check(ok, "Số level mở = tiến độ + 1: " + string.Join(", ", counts), string.Join(", ", counts));
    }

    static string BossInfoName() { var d = SpawnPlanets.instance.CharacterInfos; return d.TryGetValue(CharacterType.Boss, out var i) && i ? i.name : "null"; }

    public static IEnumerator TC_MAP_05(Ctx c)
    {
        var got = new List<string>();
        foreach (var lv in new[] { 0, 3, 4, 8, 9 })
        {
            yield return Boot(c, true, s => SetProgress(s, 9));
            yield return Kit.StartLevel(c, lv);
            got.Add((lv + 1) + "=" + BossInfoName());
        }
        c.Note(string.Join(" ", got));
        var d = got.Select(g => g.Split('=')[1]).ToArray();
        bool ok = d[0] == d[1] && d[2] == d[3] && d[0] != d[2] && d[4] != d[0] && d[4] != d[2] && d[4].ToLower().Contains("solar");
        c.Check(ok, "Level 1,4 cùng MiniBoss 1; 5,9 cùng MiniBoss 2; 10 Solar Eater: " + string.Join(" ", got), "Boss theo level: " + string.Join(" ", got));
    }

    public static IEnumerator TC_MAP_06(Ctx c)
    {
        var got = new List<string>(); bool ok = true;
        for (int lv = 0; lv < 10; lv++)
        {
            yield return Boot(c, true, s => SetProgress(s, 9));
            yield return Kit.StartLevel(c, lv);
            var n = StageSystem.instance.stageData ? StageSystem.instance.stageData.name : "null";
            got.Add((lv + 1) + ":" + n);
            if (n != "DataStage-" + (lv + 1)) ok = false;
        }
        c.Note(string.Join(" ", got));
        // out of range
        var ss = StageSystem.instance;
        var before = ss.stageData;
        bool noThrow = true;
        try
        {
            foreach (var bad in new[] { -1, 10, 11 }) ss.InitGame(GameStageTypes.Normal, bad);
            GameData.selectedLvIndex = 12;
            int idx = (int)R.Call(ss, "GetTutorialStageIndex");
            c.Note("GetTutorialStageIndex(12)=" + idx);
            if (idx != 9) ok = false;
            GameData.selectedLvIndex = 0;
        }
        catch (Exception e) { noThrow = false; c.Note("ném lỗi: " + e.Message); }
        c.Check(ok && noThrow && listMapsCount(ss) == 10, "Level n → DataStage-n (n=1..10), listMaps=10, chỉ số vượt danh sách dùng bộ cuối không lỗi", "Kết quả: " + string.Join(" ", got) + " noThrow=" + noThrow + " listMaps=" + listMapsCount(ss));
    }
    static int listMapsCount(StageSystem s) => s.listMaps.Count;

    static IEnumerator WinFlow(Ctx c, int startProgress, int levelToPlay, bool win, int mapIndex = 0)
    {
        yield return Boot(c, true, s => SetProgress(s, startProgress, mapIndex));
        yield return Kit.StartLevel(c, levelToPlay);
        yield return Co.WaitReal(1f);
        if (win) GM.ChangeGameState(GameState.Win); else KillPlayer();
        yield return Co.WaitReal(1.5f);
    }

    public static IEnumerator TC_MAP_07(Ctx c)
    {
        yield return WinFlow(c, 0, 0, true);
        int v = S.mapLevelIndices[0];
        yield return Kit.Shot(c, "win");
        c.Check(v == 1, "Thắng level 1 → mapLevelIndices[0]=1 (level 2 mở)", "mapLevelIndices[0]=" + v);
    }
    public static IEnumerator TC_MAP_08(Ctx c)
    {
        yield return WinFlow(c, 9, 9, true);
        int mi = S.mapIndex;
        yield return Kit.Shot(c, "win_last");
        c.Check(mi == 1, "Thắng level 10 → mapIndex=1 (chapter 2 mở); mapLevelIndices=" + string.Join(",", S.mapLevelIndices), "mapIndex=" + mi + " mapLevelIndices=" + string.Join(",", S.mapLevelIndices));
    }
    public static IEnumerator TC_MAP_09(Ctx c)
    {
        yield return WinFlow(c, 0, 0, false);
        int v = S.mapLevelIndices[0];
        yield return Kit.Shot(c, "lose");
        c.Check(v == 0 && S.mapIndex == 0, "Thua level 1 → tiến độ không đổi", "mapLevelIndices[0]=" + v + " mapIndex=" + S.mapIndex);
    }
    public static IEnumerator TC_MAP_10(Ctx c)
    {
        yield return WinFlow(c, 5, 1, true);
        int v = S.mapLevelIndices[0];
        c.Check(v == 5, "Thắng lại level 2 khi đã mở tới 6 → vẫn 5", "mapLevelIndices[0]=" + v);
    }

    // ================================================================ STATE
    static IEnumerator Match(Ctx c, int level = 0, Action<SaveState> prep = null)
    {
        yield return Boot(c, true, prep ?? (s => SetProgress(s, 9)));
        yield return Kit.StartLevel(c, level);
    }
    static Button InGameSetting() => R.Get<Button>(Kit.Panel<InGamePanel>(), "settingBtn");
    static Button SettingBtn(string f) => R.Get<Button>(Kit.Panel<SettingPanel>(), f);

    public static IEnumerator TC_STATE_01(Ctx c)
    {
        yield return Match(c);
        yield return Kit.Shot(c, "ingame");
        c.Check(GM.gameCurrentState == GameState.InGame && P.gameObject.activeInHierarchy && StageSystem.isGameRunning && Kit.Panel<InGamePanel>() != null,
            "InGame, Player active, isGameRunning, InGamePanel hiện", "state=" + GM.gameCurrentState + " player=" + P.gameObject.activeInHierarchy + " running=" + StageSystem.isGameRunning);
    }
    public static IEnumerator TC_STATE_02(Ctx c)
    {
        yield return Match(c);
        yield return Co.WaitReal(2f);
        Kit.Click(InGameSetting());
        yield return Co.WaitReal(0.5f);
        float t1 = StageSystem.instance.gameTimer;
        yield return Co.WaitReal(1.0f);
        float t2 = StageSystem.instance.gameTimer;
        yield return Kit.Shot(c, "paused");
        c.Check(GM.gameCurrentState == GameState.Pause && Time.timeScale == 0f && Mathf.Approximately(t1, t2), "Pause: state=Pause, timeScale=0, gameTimer đứng yên (" + t1.ToString("F2") + ")", "state=" + GM.gameCurrentState + " timeScale=" + Time.timeScale + " dt=" + (t2 - t1));
    }
    public static IEnumerator TC_STATE_03(Ctx c)
    {
        yield return Match(c);
        yield return Co.WaitReal(2f);
        Kit.Click(InGameSetting());
        yield return Co.WaitReal(0.8f);
        Kit.Click(SettingBtn("continuesBtn"));
        yield return Co.WaitReal(0.5f);
        float t1 = StageSystem.instance.gameTimer;
        yield return Co.WaitReal(1.0f);
        float t2 = StageSystem.instance.gameTimer;
        yield return Kit.Shot(c, "continued");
        c.Note("state=" + GM.gameCurrentState + " timeScale=" + Time.timeScale + " gameTimer " + t1.ToString("F2") + "→" + t2.ToString("F2") + " player.canControl=" + P.canControl);
        bool ok = GM.gameCurrentState == GameState.InGame && Time.timeScale > 0f && t2 > t1;
        c.Check(ok, "Continue: state=InGame, timeScale>0, gameTimer tăng", "Sau Continue: state=" + GM.gameCurrentState + " (mong đợi InGame), timeScale=" + Time.timeScale + ", gameTimer " + (t2 > t1 ? "tăng" : "không tăng"));
    }
    public static IEnumerator TC_STATE_04(Ctx c)
    {
        yield return Match(c);
        yield return Co.WaitReal(1f);
        GM.ChangeGameState(GameState.Win);
        yield return Co.WaitReal(2f);
        yield return Kit.Shot(c, "win");
        c.Check(Kit.Panel<WinPanel>() != null && Kit.Panel<InGamePanel>() == null && !P.gameObject.activeSelf, "WinPanel hiện, InGamePanel ẩn, Player ẩn", "win=" + (Kit.Panel<WinPanel>() != null) + " ingame=" + (Kit.Panel<InGamePanel>() != null) + " player=" + P.gameObject.activeSelf);
    }
    public static IEnumerator TC_STATE_05(Ctx c)
    {
        yield return Match(c);
        yield return Co.WaitReal(1f);
        KillPlayer();
        yield return Co.WaitReal(2f);
        yield return Kit.Shot(c, "lose");
        c.Check(GM.gameCurrentState == GameState.GameOver && Kit.Panel<LosePanel>() != null && Kit.Panel<InGamePanel>() == null, "GameOver, LosePanel hiện, InGamePanel ẩn", "state=" + GM.gameCurrentState + " lose=" + (Kit.Panel<LosePanel>() != null));
    }
    public static IEnumerator TC_STATE_06(Ctx c)
    {
        yield return Match(c);
        GM.ChangeGameState(GameState.Win);
        yield return Co.WaitReal(2f);
        Kit.Click(R.Get<Button>(Kit.Panel<WinPanel>(), "onmapBtn"));
        yield return Co.WaitReal(0.3f);
        yield return Co.Until(() => GM != null && GM.gameCurrentState == GameState.Menu, 8f);
        yield return Settle(1f);
        yield return Kit.Shot(c, "menu_after_win");
        c.Check(GM.gameCurrentState == GameState.Menu && Time.timeScale > 0f, "Về Menu, timeScale=" + Time.timeScale, "state=" + GM.gameCurrentState + " timeScale=" + Time.timeScale);
    }
    public static IEnumerator TC_STATE_07(Ctx c)
    {
        yield return Match(c);
        KillPlayer();
        yield return Co.WaitReal(2f);
        var lp = Kit.Panel<LosePanel>();
        Kit.Click(R.Get<Button>(lp, "onmapBtn"));
        yield return Co.Until(() => GM != null && GM.gameCurrentState == GameState.Menu, 8f);
        yield return Settle(1f);
        yield return Kit.Shot(c, "menu_after_lose");
        c.Check(GM.gameCurrentState == GameState.Menu && Kit.Exceptions.Count == 0, "Về Menu, không exception", "state=" + GM.gameCurrentState + " exceptions=" + Kit.Exceptions.Count);
    }
    public static IEnumerator TC_STATE_08(Ctx c)
    {
        yield return Match(c);
        KillPlayer();
        yield return Co.WaitReal(2f);
        Kit.Click(R.Get<Button>(Kit.Panel<LosePanel>(), "replayBtn"));
        yield return Co.WaitReal(0.5f);
        yield return Co.Until(() => GM != null && GM.gameCurrentState == GameState.InGame && StageSystem.isGameRunning, 10f);
        yield return Settle(1f);
        yield return Kit.Shot(c, "replay");
        var n = StageSystem.instance.stageData ? StageSystem.instance.stageData.name : "null";
        c.Check(GM.gameCurrentState == GameState.InGame && n == "DataStage-1", "Replay: InGame, " + n, "state=" + GM.gameCurrentState + " stage=" + n);
    }
    public static IEnumerator TC_STATE_09(Ctx c)
    {
        yield return Match(c, 0, s => SetProgress(s, 0));
        GM.ChangeGameState(GameState.Win);
        yield return Co.WaitReal(2f);
        var wp = Kit.Panel<WinPanel>();
        bool ok1 = Kit.Click(R.Get<Button>(wp, "nextchaterBtn"));
        yield return Co.WaitReal(0.5f);
        yield return Co.Until(() => GM != null && GM.gameCurrentState == GameState.InGame && StageSystem.isGameRunning, 10f);
        yield return Settle(1f);
        yield return Kit.Shot(c, "next_level");
        var n = StageSystem.instance.stageData ? StageSystem.instance.stageData.name : "null";
        c.Check(ok1 && GM.gameCurrentState == GameState.InGame && n == "DataStage-2" && GameData.selectedLvIndex == 1, "Next: vào level 2, " + n, "clickOk=" + ok1 + " state=" + GM.gameCurrentState + " stage=" + n + " selectedLv=" + GameData.selectedLvIndex);
    }
    public static IEnumerator TC_STATE_10(Ctx c)
    {
        yield return Match(c);
        yield return Co.WaitReal(1.5f);
        Kit.Click(InGameSetting());
        yield return Co.WaitReal(0.8f);
        Kit.Click(SettingBtn("SaveExitBtn"));
        yield return Co.WaitReal(0.5f);
        yield return Co.Until(() => GM != null && GM.gameCurrentState == GameState.Menu, 10f);
        yield return Settle(1.5f);
        float t1 = Time.timeScale;
        yield return Kit.Shot(c, "menu_after_exit");
        c.Check(GM != null && GM.gameCurrentState == GameState.Menu && t1 > 0f, "Về Menu sau Pause→Save&Exit, timeScale=" + t1, "state=" + GM?.gameCurrentState + " timeScale=" + t1);
    }
    public static IEnumerator TC_STATE_11(Ctx c)
    {
        yield return Match(c);
        P.rb.mass = 250; GM.OnGainExp?.Invoke();
        yield return Co.Until(() => HUDSystem.Instance.GetActivePanel<PanelLevelUp>() != null && HUDSystem.Instance.GetActivePanel<PanelLevelUp>().gameObject.activeInHierarchy, 8f);
        bool open = HUDSystem.Instance.GetActivePanel<PanelLevelUp>() != null;
        c.Note("levelUpOpen=" + open + " timeScale=" + Time.timeScale);
        if (!open) { c.Blocked("Bảng Level Up không mở được để thử ca này"); yield break; }
        KillPlayer();
        yield return Co.WaitReal(2f);
        yield return Kit.Shot(c, "lose_over_levelup");
        bool lose = Kit.Panel<LosePanel>() != null;
        bool lvlStill = HUDSystem.Instance.GetActivePanel<PanelLevelUp>() != null && HUDSystem.Instance.GetActivePanel<PanelLevelUp>().gameObject.activeInHierarchy;
        float ts = Time.timeScale;
        var mapBtn = lose ? R.Get<Button>(Kit.Panel<LosePanel>(), "onmapBtn") : null;
        if (mapBtn != null) Kit.Click(mapBtn);
        yield return Co.Until(() => GM != null && GM.gameCurrentState == GameState.Menu, 8f);
        yield return Settle(1f);
        float ts2 = Time.timeScale;
        c.Note("losePanel=" + lose + " levelUpStillOpen=" + lvlStill + " timeScaleAtLose=" + ts + " timeScaleAfterMenu=" + ts2);
        c.Check(lose && ts2 > 0f, "LosePanel hiện (levelUpStillOpen=" + lvlStill + "); sau về Menu timeScale=" + ts2, "losePanel=" + lose + " timeScaleAfterMenu=" + ts2);
    }
    public static IEnumerator TC_STATE_12(Ctx c)
    {
        yield return Match(c);
        P.rb.mass = 250; GM.OnGainExp?.Invoke();
        yield return Co.Until(() => HUDSystem.Instance.GetActivePanel<PanelLevelUp>() != null && HUDSystem.Instance.GetActivePanel<PanelLevelUp>().gameObject.activeInHierarchy, 8f);
        var ip = Kit.Panel<InGamePanel>();
        bool clicked = ip != null && Kit.Click(InGameSetting());
        yield return Co.WaitReal(0.8f);
        bool settingOpen = Kit.Panel<SettingPanel>() != null;
        c.Note("settingClickable=" + clicked + " settingOpen=" + settingOpen);
        if (settingOpen) { Kit.Click(SettingBtn("continuesBtn")); yield return Co.WaitReal(0.5f); }
        c.Note("sau Continue: timeScale=" + Time.timeScale + " levelUp=" + (HUDSystem.Instance.GetActivePanel<PanelLevelUp>() != null && HUDSystem.Instance.GetActivePanel<PanelLevelUp>().gameObject.activeInHierarchy));
        yield return PickCards(10f);
        yield return Co.WaitReal(1f);
        yield return Kit.Shot(c, "after_card");
        c.Check(Time.timeScale > 0f, "Sau khi chọn thẻ game chạy bình thường, timeScale=" + Time.timeScale, "timeScale=" + Time.timeScale + " (kẹt?)");
    }

    // ================================================================ PLAY (see PlayLevel / Play* runners)
    public static RunResult PlayResult;

    public static IEnumerator PlayLevel(Ctx c, int level0, int attempt, float speed, Action<RunResult> done)
    {
        yield return Kit.LoadMain(false, null, true);
        Kit.Exceptions.Clear(); Kit.Errors.Clear();
        var map0 = S.mapLevelIndices != null && S.mapLevelIndices.Count > 0 ? S.mapLevelIndices[0] : 0;
        c.Note("trước khi chơi: mapLevelIndices[0]=" + map0);
        yield return Kit.StartLevel(c, level0);
        if (GM.gameCurrentState != GameState.InGame) { done(new RunResult { level = level0 + 1, attempt = attempt, outcome = "Không vào được trận", notes = "level khoá hoặc lỗi UI" }); yield break; }
        var bot = NewBot(c, speed, level0 + 1, attempt);
        bot.res.notes = "";
        bot.shot = n => { Kit.Shot(c, "L" + (level0 + 1) + "_a" + attempt + "_" + n).MoveNext(); };
        float rs = Time.realtimeSinceStartup;
        int absorb0 = QuestCounterIds.AbsorbStardust.GetQuestData().questAmount;
        var shotsTodo = new Queue<string>();
        bot.shot = n => shotsTodo.Enqueue(n);
        while (bot.Tick(rs))
        {
            while (shotsTodo.Count > 0) yield return Kit.Shot(c, "L" + (level0 + 1) + "_a" + attempt + "_" + shotsTodo.Dequeue());
            yield return null;
        }
        bot.End();
        bot.res.stardust = QuestCounterIds.AbsorbStardust.GetQuestData().questAmount - absorb0;
        yield return Co.WaitReal(1.5f);
        yield return Kit.Shot(c, "L" + (level0 + 1) + "_a" + attempt + "_end_" + bot.res.outcome.Replace(' ', '_').Replace('(', '_').Replace(')', '_'));
        bot.res.exceptions = Kit.Exceptions.Count;
        if (Kit.Exceptions.Count > 0) bot.res.notes += " exceptions[0]=" + Kit.Exceptions[0].Substring(0, Math.Min(180, Kit.Exceptions[0].Length));
        Time.timeScale = 1f;
        File.WriteAllText(Path.Combine(Kit.OutRoot, "results", string.Format("play_L{0:D2}_a{1}.json", level0 + 1, attempt)), JsonUtility.ToJson(bot.res, true));
        done(bot.res);
    }
}
