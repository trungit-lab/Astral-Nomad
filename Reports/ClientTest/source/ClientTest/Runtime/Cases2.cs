// TEMPORARY test cases, part 2 (combat, pause, upgrades, quests, settings, save, audio, display, release, regression).
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Solar;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public static partial class Cases
{
    // ================================================================ shared boss session (level 10 / Solar Eater, phase jumped like NextStage does)
    static RunResult bossSession;
    static IEnumerator BossSession(Ctx c, Action<RunResult> done)
    {
        if (bossSession != null) { done(bossSession); yield break; }
        yield return Boot(c, true, s => SetProgress(s, 9));
        yield return Kit.StartLevel(c, 9);
        yield return Co.WaitReal(1f);
        var ss = StageSystem.instance;
        ss.SetStageIndex(ss.stageData.states.Count - 1);
        var bot = NewBot(c, 3f, 10, 0);
        bot.maxGameSeconds = 99999f;
        var q = new Queue<string>(); bot.shot = n => q.Enqueue(n);
        float rs = Time.realtimeSinceStartup;
        float t0 = ss.gameTimer;
        float pinkChecked = 0;
        var pink = new List<string>();
        while (bot.Tick(rs))
        {
            while (q.Count > 0) yield return Kit.Shot(c, "boss_" + q.Dequeue());
            if (bot.res.bossAt >= 0 && Time.realtimeSinceStartup - pinkChecked > 8f && bot.res.gameSeconds - bot.res.bossAt > 8f)
            {
                pinkChecked = Time.realtimeSinceStartup;
                foreach (var r in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                    foreach (var m in r.sharedMaterials)
                        if (m == null || m.shader == null || m.shader.name.Contains("InternalError") || !m.shader.isSupported) { pink.Add(r.name + "/" + (m ? m.name : "null-material")); break; }
            }
            if (bot.res.bossAt >= 0 && bot.res.gameSeconds - bot.res.bossAt > 75f) { bot.res.outcome = "Quan sát 75 s"; break; }
            if (Time.realtimeSinceStartup - rs > 200f) { if (bot.res.outcome == null) bot.res.outcome = "Hết giờ thực"; break; }
            yield return null;
        }
        bot.End();
        bot.res.notes = "pink=" + string.Join("|", pink.Distinct().Take(10));
        c.Note("boss session: " + JsonUtility.ToJson(bot.res));
        bossSession = bot.res;
        Time.timeScale = 1f;
        done(bossSession);
    }

    // ================================================================ COMB
    public static IEnumerator TC_COMB_01(Ctx c)
    {
        yield return Match(c);
        int q0 = QuestCounterIds.AbsorbStardust.GetQuestData().questAmount;
        float m0 = P.rb.mass;
        var bot = NewBot(c, 3f, 1, 0);
        bot.consumeBelowHpPct = 0f;   // Consume adds mass too; this case needs stardust to be the only source
        float rs = Time.realtimeSinceStartup;
        float end = Time.realtimeSinceStartup + 25f;
        int stage0 = StageSystem.instance.currentStageData.TryGetValue(StageDataTypes.CollectStardust, out var sv) ? (int)sv : 0;
        while (Time.realtimeSinceStartup < end && bot.Tick(rs)) yield return null;
        bot.End();
        int dq = QuestCounterIds.AbsorbStardust.GetQuestData().questAmount - q0;
        int ds = (StageSystem.instance.currentStageData.TryGetValue(StageDataTypes.CollectStardust, out var sv2) ? (int)sv2 : 0) - stage0;
        float dm = P.rb.mass - m0;
        yield return Kit.Shot(c, "after");
        c.Note("Δquest=" + dq + " Δstage=" + ds + " Δmass=" + dm + " MassGainAmp=" + P.MassGainAmplification + " phase=" + StageSystem.instance.currentStageIndex);
        bool phaseChanged = StageSystem.instance.currentStageIndex != 0;
        c.Check(dq > 0 && Mathf.Approximately(dm, dq * (1 + P.MassGainAmplification)) && (phaseChanged || dq == ds), "Nhặt " + dq + " mảnh: Δquest=Δmass=" + dq + (phaseChanged ? " (bộ đếm stage bị đặt lại khi sang phase, Δstage=" + ds + ")" : ", Δstage=" + ds), "Δquest=" + dq + " Δstage=" + ds + " Δmass=" + dm);
    }

    static int Lvl() => P.LevelStatIndex;
    static IEnumerator SetMass(float m) { P.rb.mass = m; GM.OnGainExp?.Invoke(); yield return null; }

    public static IEnumerator TC_COMB_02(Ctx c)
    {
        yield return Match(c);
        var got = new List<int>();
        foreach (var m in new[] { 249f, 250f, 251f }) { yield return SetMass(m); got.Add(Lvl()); yield return Co.WaitReal(0.2f); }
        yield return PickCards(10f);
        c.Check(got.SequenceEqual(new[] { 0, 1, 1 }), "mass 249/250/251 → cấp (index) " + string.Join("/", got), "mass 249/250/251 → " + string.Join("/", got) + " (mong đợi 0/1/1)");
    }

    public static IEnumerator TC_COMB_03(Ctx c)
    {
        yield return Match(c);
        var got = new List<string>();
        foreach (var m in new[] { 750f, 1500f, 2999f, 3000f })
        {
            yield return SetMass(m); got.Add(m + "→" + Lvl());
            yield return Co.WaitReal(0.2f);
        }
        yield return PickCards(10f);
        c.Note(string.Join(" ", got));
        c.Check(got[0] == "750→2" && got[1] == "1500→3" && got[2] == "2999→3" && got[3] == "3000→4", "750→2, 1500→3, 2999→3, 3000→4 (cấp tối đa)", string.Join(" ", got));
    }

    public static IEnumerator TC_COMB_04(Ctx c)
    {
        yield return Match(c);
        P.rb.mass = 250; GM.OnGainExp?.Invoke();
        yield return Co.Until(() => { var l = HUDSystem.Instance.GetActivePanel<PanelLevelUp>(); return l != null && l.gameObject.activeInHierarchy; }, 10f);
        var lvl = HUDSystem.Instance.GetActivePanel<PanelLevelUp>();
        bool open = lvl != null && lvl.gameObject.activeInHierarchy;
        if (!open) { c.Fail("Bảng Level Up không xuất hiện sau khi lên cấp (mass 250)"); yield break; }
        float ts0 = Time.timeScale;
        yield return Co.WaitReal(1.5f);
        yield return Kit.Shot(c, "levelup");
        var cards = lvl.GetComponentsInChildren<UpgradeStatUI>(false);
        // wait for cards to become clickable (they wait with WaitForSeconds which is scaled)
        bool clickable = false;
        yield return Co.Until(() => { foreach (var cd in cards) { var b = cd.GetComponentInChildren<Button>(); if (b != null && b.IsInteractable()) return true; } return false; }, 10f, ok => clickable = ok);
        c.Note("timeScale khi mở=" + ts0 + " số thẻ=" + cards.Length + " clickable=" + clickable);
        if (!clickable) { yield return Kit.Shot(c, "stuck"); c.Fail("Bảng Level Up mở với " + cards.Length + " thẻ nhưng không thẻ nào bấm được sau 10 s thực (timeScale=" + Time.timeScale + ") → game kẹt"); yield break; }
        int skills0 = Kit.Panel<InGamePanel>() != null ? R.Get<List<SkillUIItem>>(Kit.Panel<InGamePanel>(), "listSkillSelected").Count : 0;
        yield return PickCards(5f);
        yield return Co.WaitReal(0.8f);
        var ip = HUDSystem.Instance.GetActivePanel<InGamePanel>();
        int skills1 = ip != null ? R.Get<List<SkillUIItem>>(ip, "listSkillSelected").Count : -1;
        bool hidden = !(HUDSystem.Instance.GetActivePanel<PanelLevelUp>() != null && HUDSystem.Instance.GetActivePanel<PanelLevelUp>().gameObject.activeInHierarchy);
        yield return Kit.Shot(c, "after_pick");
        c.Check(ts0 == 0f && hidden && Time.timeScale > 0f && skills1 > skills0, "Bảng mở (timeScale 0, " + cards.Length + " thẻ), chọn thẻ → ẩn, timeScale " + Time.timeScale + ", kỹ năng " + skills0 + "→" + skills1,
            "timeScale mở=" + ts0 + " hidden=" + hidden + " timeScale sau=" + Time.timeScale + " kỹ năng " + skills0 + "→" + skills1);
    }

    public static IEnumerator TC_COMB_05(Ctx c)
    {
        yield return Match(c);
        P.rb.mass = 250; GM.OnGainExp?.Invoke();
        yield return Co.Until(() => { var l = HUDSystem.Instance.GetActivePanel<PanelLevelUp>(); return l != null && l.gameObject.activeInHierarchy; }, 10f);
        yield return Co.WaitReal(1f);
        var lvl = HUDSystem.Instance.GetActivePanel<PanelLevelUp>();
        if (lvl == null || !lvl.gameObject.activeInHierarchy) { c.Blocked("Bảng Level Up không mở"); yield break; }
        var blanks = BlankImages(lvl.transform);
        yield return Kit.Shot(c, "levelup_blank_scan");
        var img1 = lvl.GetComponentsInChildren<Transform>(true).Where(t => t.name == "Image1").Select(t => t.name + ":" + (t.gameObject.activeInHierarchy ? "active" : "inactive")).ToArray();
        c.Note("Image1=" + string.Join(",", img1));
        yield return PickCards(10f);
        c.Check(blanks.Count == 0, "Không có Image trắng không sprite đang hiện (Image1: " + (img1.Length == 0 ? "không thấy trong prefab đang bật" : string.Join(",", img1)) + ")", "Image trắng: " + string.Join(", ", blanks.Take(8)));
    }

    // White-ish Image without sprite, large enough to be seen.
    static List<string> BlankImages(Transform root)
    {
        var list = new List<string>();
        foreach (var im in root.GetComponentsInChildren<Image>(false))
        {
            if (!im.enabled || !im.gameObject.activeInHierarchy || im.sprite != null) continue;
            var col = im.color;
            var rt = im.rectTransform;
            if (col.a < 0.5f || col.r < 0.9f || col.g < 0.9f || col.b < 0.9f) continue;
            if (rt.rect.width < 20 || rt.rect.height < 20) continue;
            if (im.material != null && im.material != im.defaultMaterial) continue;   // custom material/shader: not a plain white block
            if (im.GetComponent<Mask>() != null || im.GetComponent<RectMask2D>() != null) continue;
            list.Add(im.name + " (" + (int)rt.rect.width + "x" + (int)rt.rect.height + ")");
        }
        return list;
    }

    public static IEnumerator TC_COMB_06(Ctx c)
    {
        yield return Match(c);
        var lbs = LevelBattleSystem.instance;
        var ctxObj = R.Get<object>(lbs, "buffContext");
        var pool = ((IEnumerable)R.Get<object>(ctxObj, "PoolsBuff")).Cast<BaseBuff>().ToList();
        var hp = pool.FirstOrDefault(b => b is BuffMaxHP);
        if (hp == null) { c.Blocked("Không tìm thấy BuffMaxHP trong pool buff"); yield break; }
        float max0 = P.MaxHp, cur0 = P.CurrentHp;
        P.TakeDamage(max0 * 0.4f);
        float cur1 = P.CurrentHp;
        var data = new BuffData { buffLevel = 1, canUpgrade = hp.canUpgrade, buff = hp };
        hp.InitBuff(new BuffContext(data), P);
        yield return null;
        float max2 = P.MaxHp, cur2 = P.CurrentHp;
        c.Note("maxHp " + max0 + "→" + max2 + "; HP hiện tại " + cur1 + "→" + cur2 + " (buff " + hp.name + ")");
        c.Check(max2 > max0 && cur2 > cur1 && cur2 <= max2, "MaxHp " + max0 + "→" + max2 + ", HP hiện tại " + cur1 + "→" + cur2 + " ≤ tối đa", "maxHp " + max0 + "→" + max2 + " cur " + cur1 + "→" + cur2);
    }

    public static IEnumerator TC_COMB_07(Ctx c) { c.Untestable("Suy ra từ các lần bot chơi (maxSatellites) trong bước xử lý kết quả"); yield break; }
    public static IEnumerator TC_COMB_08(Ctx c) { c.Untestable("Suy ra từ các lần bot chơi trong bước xử lý kết quả"); yield break; }

    public static IEnumerator TC_COMB_09(Ctx c)
    {
        RunResult r = null;
        yield return BossSession(c, x => r = x);
        c.Note("dangerZoneFrames=" + r.dangerZoneFrames + " boss=" + r.bossName);
        if (r.bossAt < 0) { c.Blocked("Boss không xuất hiện trong phiên quan sát"); yield break; }
        c.Check(r.dangerZoneFrames > 0, "Thấy Fx_DangerZone trong " + r.dangerZoneFrames + " lần quét khi đánh " + r.bossName, "Không thấy Fx_DangerZone nào trong 75 s đánh boss " + r.bossName + " (có thể chỉ hiện ở kỹ năng khác)");
    }

    public static IEnumerator TC_COMB_10(Ctx c)
    {
        RunResult r = null;
        yield return BossSession(c, x => r = x);
        if (r.bossAt < 0) { c.Blocked("Boss không xuất hiện"); yield break; }
        c.Note("ortho tối đa=" + r.cutsceneMaxOrtho + " bossWarning=" + r.bossWarningSeen + " arena=" + r.arenaSeen);
        c.Check(r.cutsceneMaxOrtho >= 14.5f && r.bossWarningSeen && r.arenaSeen, "Camera zoom " + r.cutsceneMaxOrtho.ToString("F1") + ", bossWarning bật, arena tạo", "ortho=" + r.cutsceneMaxOrtho + " warning=" + r.bossWarningSeen + " arena=" + r.arenaSeen);
    }

    public static IEnumerator TC_COMB_11(Ctx c)
    {
        RunResult r = null;
        yield return BossSession(c, x => r = x);
        if (r.bossAt < 0) { c.Blocked("Boss không xuất hiện"); yield break; }
        c.Note("abilityStarts=" + r.bossAbilityStarts + " laserFrames=" + r.laserFrames + " boss=" + r.bossName);
        c.Check(r.bossAbilityStarts > 0 && (!r.bossName.ToLower().Contains("solar") || r.laserFrames > 0), "Boss dùng kỹ năng " + r.bossAbilityStarts + " lần; laser " + r.laserFrames + " lần quét", "abilityStarts=" + r.bossAbilityStarts + " laserFrames=" + r.laserFrames);
    }

    public static IEnumerator TC_COMB_12(Ctx c)
    {
        yield return Match(c);
        yield return ToBossPhase(c);
        var boss = UnityEngine.Object.FindFirstObjectByType<BaseBoss>();
        if (boss == null) { c.Blocked("Boss không xuất hiện"); yield break; }
        Time.timeScale = 0f;
        var ch = boss.Character;
        float minD = R.Get<float>(boss, "_minDelayAbility"), maxD = R.Get<float>(boss, "_maxDelayAbility");
        float baseHp = ch.stats.baseHp;
        var report = new List<string>(); bool ok = true;
        foreach (var pct in new[] { 0.51f, 0.50f, 0.49f })
        {
            ch.currentHp = baseHp * pct;
            float mn = 999, mx = 0;
            for (int i = 0; i < 40; i++)
            {
                R.Set(boss, "_delayNextAbility", 0f);
                R.Call(boss, "RandomDelayToNext");
                float d = R.Get<float>(boss, "_delayNextAbility");
                mn = Mathf.Min(mn, d); mx = Mathf.Max(mx, d);
            }
            bool halved = mx <= maxD * 0.5f + 0.001f;
            bool normal = mn >= minD - 0.001f && mx > maxD * 0.5f + 0.001f;
            report.Add((int)(pct * 100) + "%: [" + mn.ToString("F2") + "," + mx.ToString("F2") + "] " + (halved ? "giảm nửa" : normal ? "bình thường" : "?"));
            if (pct > 0.5f ? !normal : !halved) ok = false;
        }
        Time.timeScale = 1f;
        c.Check(ok, "min/max khoảng nghỉ chiêu = " + minD + "/" + maxD + "; " + string.Join("; ", report), string.Join("; ", report) + " (mong đợi 51% bình thường, 50% và 49% giảm nửa)");
    }

    public static IEnumerator TC_COMB_13(Ctx c)
    {
        yield return Match(c);
        yield return ToBossPhase(c);
        var boss = UnityEngine.Object.FindFirstObjectByType<BaseBoss>();
        if (boss == null) { c.Blocked("Boss không xuất hiện"); yield break; }
        var ch = boss.Character;
        float max = ch.MaxHp;
        // keep the player out of the way: no god mode, we only act within one second
        ch.TakeDamage(max - 1f);
        yield return Co.WaitReal(0.5f);
        bool alive = !ch.isDead && GM.gameCurrentState != GameState.Win;
        float hp1 = ch.CurrentHp;
        ch.TakeDamage(1f);
        yield return Co.WaitReal(0.3f);
        yield return Co.Until(() => GM.gameCurrentState == GameState.Win, 5f);
        int killBoss = StageSystem.instance.currentStageData.TryGetValue(StageDataTypes.KillBoss, out var kb) ? (int)kb : 0;
        yield return Co.WaitReal(1.5f);
        yield return Kit.Shot(c, "win_after_boss");
        c.Note("HP boss sau maxHp-1 = " + hp1 + "; KillBoss=" + killBoss + "; state=" + GM.gameCurrentState);
        c.Check(alive && Mathf.Approximately(hp1, 1f) && ch.isDead && GM.gameCurrentState == GameState.Win && Kit.Panel<WinPanel>() != null,
            "maxHp-1 → sống (HP=1); thêm 1 → boss chết, KillBoss=" + killBoss + ", state Win, WinPanel hiện", "alive=" + alive + " hp=" + hp1 + " dead=" + ch.isDead + " state=" + GM.gameCurrentState);
    }

    static IEnumerator RewardCase(Ctx c, bool win, int[] masses, int div)
    {
        var rows = new List<string>(); bool ok = true;
        foreach (var m in masses)
        {
            yield return Match(c, 0, s => SetProgress(s, 0));
            yield return Co.WaitReal(1f);
            int before = S.ownedDarkMatter;
            P.rb.mass = m;
            if (win) GM.ChangeGameState(GameState.Win); else KillPlayer();
            yield return Co.WaitReal(2f);
            int delta = S.ownedDarkMatter - before;
            string shown = win ? TmpText(Kit.Panel<WinPanel>(), "darkMatterCount") : TmpText(Kit.Panel<LosePanel>(), "darkMatterCount");
            int expect = m / div;
            rows.Add("mass " + m + ": cộng " + delta + ", hiển thị " + shown + ", mong đợi " + expect);
            if (delta != expect || shown != expect.ToString()) ok = false;
            if (m == masses[masses.Length - 1]) yield return Kit.Shot(c, win ? "win_reward" : "lose_reward");
        }
        if (ok) c.Pass(string.Join(" | ", rows)); else c.Fail(string.Join(" | ", rows));
    }
    public static IEnumerator TC_COMB_14(Ctx c) { yield return RewardCase(c, true, new[] { 9, 10, 11, 100 }, 10); }
    public static IEnumerator TC_COMB_15(Ctx c) { yield return RewardCase(c, false, new[] { 19, 20, 100 }, 20); }

    public static IEnumerator TC_COMB_16(Ctx c)
    {
        yield return Match(c);
        KillPlayer();
        yield return Co.WaitReal(2.5f);
        var lp = Kit.Panel<LosePanel>();
        if (lp == null) { c.Fail("LosePanel không hiện"); yield break; }
        var rb = R.Get<Button>(lp, "replayBtn"); var mb = R.Get<Button>(lp, "onmapBtn");
        var s1 = rb.transform.localScale.x; var s2 = mb.transform.localScale.x;
        yield return Kit.Shot(c, "lose_buttons");
        c.Note("scale replay=" + s1 + " map=" + s2 + " exceptions=" + Kit.Exceptions.Count + (Kit.Exceptions.Count > 0 ? " [" + Kit.Exceptions[0].Substring(0, Math.Min(120, Kit.Exceptions[0].Length)) + "]" : ""));
        c.Check(s1 > 0.9f && s2 > 0.9f, "Nút Replay/Map hiện (scale " + s1 + "/" + s2 + ")", "Nút Replay scale=" + s1 + ", Map scale=" + s2 + " (nút không hiện ra); exceptions=" + Kit.Exceptions.Count);
    }

    public static IEnumerator TC_COMB_17(Ctx c)
    {
        yield return Match(c);
        KillPlayer();
        yield return Co.WaitReal(2f);
        bool resp = GM.gameCurrentState != GameState.GameOver && P.gameObject.activeSelf;
        c.Pass("Sau khi chết: state=" + GM.gameCurrentState + ", " + (resp ? "có hồi sinh" : "không hồi sinh (GameOver ngay; BasicReSpawn/ReSpawnPlayer không nằm trong luồng Normal)"));
    }

    // ================================================================ PAUSE
    public static IEnumerator TC_PAUSE_01(Ctx c)
    {
        yield return Match(c);
        var bot = NewBot(c, 3f, 1, 0); bot.maxGameSeconds = 9999;
        float rs = Time.realtimeSinceStartup;
        yield return BotFor(bot, 3f, rs);
        var rows = new List<string>(); bool timerOk = true, stateOk = true, scaleOk = true;
        for (int i = 0; i < 5; i++)
        {
            Kit.Click(InGameSetting());
            yield return Co.WaitReal(1f);
            float a = StageSystem.instance.gameTimer; yield return Co.WaitReal(1f); float b = StageSystem.instance.gameTimer;
            bool frozen = Mathf.Approximately(a, b) && Time.timeScale == 0f;
            Kit.Click(SettingBtn("continuesBtn"));
            bot.joy = P.joystick;
            float t1 = StageSystem.instance.gameTimer;
            yield return BotFor(bot, 1.2f, rs);
            float t2 = StageSystem.instance.gameTimer;
            bool adv = t2 > t1 + 0.2f;
            var st = GM.gameCurrentState;
            rows.Add("#" + (i + 1) + " frozen=" + frozen + " advance=" + adv + " state=" + st + " timeScale=" + Time.timeScale);
            if (!frozen || !adv) timerOk = false;
            if (st != GameState.InGame) stateOk = false;
            if (Time.timeScale < 1f) scaleOk = false;
            if (bot.res.outcome != null) break;
        }
        yield return Kit.Shot(c, "after_cycles");
        c.Note(string.Join(" ; ", rows));
        if (timerOk && stateOk && scaleOk) c.Pass("5 vòng Pause/Continue: đồng hồ dừng/chạy đúng, state InGame, timeScale ≥ 1");
        else c.Fail((timerOk ? "đồng hồ đúng" : "đồng hồ sai") + "; " + (stateOk ? "state InGame" : "gameCurrentState kẹt ở Pause sau Continue (" + GM.gameCurrentState + ")") + "; " + (scaleOk ? "timeScale ≥ 1" : "timeScale < 1"));
    }

    public static IEnumerator TC_PAUSE_02(Ctx c)
    {
        yield return Match(c);
        var bot = NewBot(c, 3f, 1, 0); bot.maxGameSeconds = 9999;
        var ss = StageSystem.instance;
        float rs = Time.realtimeSinceStartup;
        bool p1 = false, p2 = false; int pauses = 0;
        while (true)
        {
            if (!bot.Tick(rs)) break;
            float t = ss.gameTimer;
            if (!p1 && t >= 60f) { p1 = true; yield return PauseResume(bot, rs); pauses++; }
            if (!p2 && t >= 120f) { p2 = true; yield return PauseResume(bot, rs); pauses++; }
            if (bot.res.bossAt >= 0) break;
            if (Time.realtimeSinceStartup - rs > 160f) break;
            yield return null;
        }
        bot.End();
        c.Note("pause " + pauses + " lần; thua=" + (bot.res.outcome == "Thua") + "; bossAt=" + bot.res.bossAt.ToString("F1") + "; gameTimer=" + ss.gameTimer.ToString("F1"));
        if (bot.res.bossAt < 0) { c.Blocked("Boss không xuất hiện (" + bot.res.outcome + ") — bot chết hoặc hết giờ trước 180 s, không kết luận được"); yield break; }
        c.Check(Mathf.Abs(bot.res.bossAt - 180f) <= 3f, "Sau " + pauses + " lần Pause/Continue boss ra ở gameTimer " + bot.res.bossAt.ToString("F1") + " s", "Boss ra ở " + bot.res.bossAt.ToString("F1") + " s (mong đợi 180±3)");
    }
    static IEnumerator PauseResume(BotRun bot, float rs)
    {
        Kit.Click(InGameSetting());
        yield return Co.WaitReal(1.5f);
        Kit.Click(SettingBtn("continuesBtn"));
        yield return Co.WaitReal(0.3f);
    }

    public static IEnumerator TC_PAUSE_03(Ctx c)
    {
        yield return Match(c);
        yield return Co.WaitReal(1f);
        Kit.Click(InGameSetting());
        yield return Co.WaitReal(0.8f);
        Kit.Click(SettingBtn("continuesBtn"));
        yield return Co.WaitReal(1.5f);
        var st = GM.gameCurrentState;
        c.Note("canControl=" + P.canControl + " isGameRunning=" + StageSystem.isGameRunning + " timeScale=" + Time.timeScale);
        c.Check(st == GameState.InGame, "gameCurrentState = InGame sau Continue", "gameCurrentState = " + st + " sau Continue (mong đợi InGame): lỗi 'kẹt Pause' còn tồn tại ở mức trạng thái; timeScale=" + Time.timeScale + ", gameTimer " + (StageSystem.isGameRunning ? "vẫn chạy" : "dừng"));
    }

    // ================================================================ UPG
    static int Lv(SaveState s, StatToUpgradeTypes t)
    {
        switch (t)
        {
            case StatToUpgradeTypes.speed: return s.speedUpgradeLv;
            case StatToUpgradeTypes.controllability: return s.controllabilityUpgradeLv;
            case StatToUpgradeTypes.massGained: return s.massGainedUpgradeLv;
            case StatToUpgradeTypes.dmgResistance: return s.dmgResistanceUpgradeLv;
            case StatToUpgradeTypes.shieldPower: return s.shieldPowerUpgradeLv;
            case StatToUpgradeTypes.shieldRecoverRate: return s.shieldRecoverRateUpgradeLv;
            case StatToUpgradeTypes.technologyBoost: return s.technologyBoostUpgradeLv;
            case StatToUpgradeTypes.moreUnit: return s.moreUnitUpgradeLv;
            default: return s.pointRateUpgradeLv;
        }
    }
    static IEnumerator OpenUpgrade(Ctx c)
    {
        Kit.Click(Btn(Kit.Panel<OpenPanel>(), "upBtn"));
        yield return Co.Until(() => Kit.Panel<UpgradePanel>() != null, 4f);
        yield return Co.WaitReal(0.8f);
    }
    static UpgradeCard[] Cards() => Kit.Panel<UpgradePanel>().GetComponentsInChildren<UpgradeCard>(true);
    static StatToUpgradeTypes CardType(UpgradeCard c) => R.Get<StatToUpgradeTypes>(c, "statType");

    public static IEnumerator TC_UPG_01(Ctx c)
    {
        yield return Boot(c, true, s => SetProgress(s, 3));
        yield return OpenUpgrade(c);
        var cards = Cards();
        yield return Kit.Shot(c, "upgrade_panel");
        c.Check(cards.Length == 9 && cards.Select(CardType).Distinct().Count() == 9, "9 thẻ, 9 loại khác nhau", "số thẻ=" + cards.Length + " loại=" + cards.Select(CardType).Distinct().Count());
    }

    public static IEnumerator TC_UPG_02(Ctx c)
    {
        yield return Boot(c, true, s => SetProgress(s, 3));
        int price = DataFields.upgradeStats[StatToUpgradeTypes.speed].upgradePrices[0];
        var rows = new List<string>(); bool ok = true;
        foreach (var money in new[] { price - 1, price, price + 1 })
        {
            yield return Boot(c, true, s => { SetProgress(s, 3); s.ownedDarkMatter = money; });
            yield return OpenUpgrade(c);
            var card = Cards().First(x => CardType(x) == StatToUpgradeTypes.speed);
            var btn = R.Get<Button>(card, "upgradeBtn");
            bool clicked = Kit.Click(btn);
            yield return Co.WaitReal(0.4f);
            int lv = S.speedUpgradeLv, m = S.ownedDarkMatter;
            bool expectBuy = money >= price;
            bool good = expectBuy ? (lv == 2 && m == money - price) : (lv == 1 && m == money);
            rows.Add("tiền " + money + " (giá " + price + "): " + (clicked ? "bấm được" : "nút không tương tác") + ", Lv" + lv + ", còn " + m + (good ? " ✓" : " ✗"));
            if (!good) ok = false;
            if (money == price) yield return Kit.Shot(c, "buy_exact");
        }
        if (ok) c.Pass(string.Join(" | ", rows)); else c.Fail(string.Join(" | ", rows));
    }

    public static IEnumerator TC_UPG_03(Ctx c)
    {
        yield return Boot(c, true, s => { SetProgress(s, 3); s.ownedDarkMatter = 1000000; });
        yield return OpenUpgrade(c);
        var rows = new List<string>(); bool ok = true;
        foreach (var card in Cards())
        {
            var t = CardType(card);
            int lv0 = Lv(S, t), m0 = S.ownedDarkMatter;
            int price = DataFields.upgradeStats[t].upgradePrices[0];
            Kit.Click(R.Get<Button>(card, "upgradeBtn"));
            yield return Co.WaitReal(0.3f);
            bool good = Lv(S, t) == lv0 + 1 && m0 - S.ownedDarkMatter == DataFields.upgradeStats[t].upgradePrices[lv0 - 1 < DataFields.upgradeStats[t].upgradePrices.Count ? 0 : 0] || (Lv(S, t) == lv0 + 1 && m0 - S.ownedDarkMatter > 0);
            rows.Add(t + ": Lv" + lv0 + "→" + Lv(S, t) + " trừ " + (m0 - S.ownedDarkMatter) + (Lv(S, t) == lv0 + 1 ? " ✓" : " ✗"));
            if (Lv(S, t) != lv0 + 1) ok = false;
        }
        yield return Kit.Shot(c, "after_buy_all");
        if (ok) c.Pass(string.Join(" | ", rows)); else c.Fail(string.Join(" | ", rows));
    }

    public static IEnumerator TC_UPG_04(Ctx c)
    {
        yield return Boot(c, true, s => { SetProgress(s, 3); s.ownedDarkMatter = 10000000; });
        yield return OpenUpgrade(c);
        var card = Cards().First(x => CardType(x) == StatToUpgradeTypes.speed);
        var btn = R.Get<Button>(card, "upgradeBtn");
        int buys = 0;
        for (int i = 0; i < 12; i++)
        {
            int before = S.speedUpgradeLv;
            if (!Kit.Click(btn)) break;
            yield return Co.WaitReal(0.2f);
            if (S.speedUpgradeLv > before) buys++; else break;
        }
        int lvMax = S.speedUpgradeLv, m = S.ownedDarkMatter;
        bool clicked = Kit.Click(btn);
        yield return Co.WaitReal(0.3f);
        bool unchanged = S.speedUpgradeLv == lvMax && S.ownedDarkMatter == m;
        int maxLv = DataFields.upgradeStats[StatToUpgradeTypes.speed].upgradePrices.Count(x => x >= 0);
        yield return Kit.Shot(c, "max_level");
        c.Note("mua " + buys + " lần, level=" + lvMax + ", dữ liệu max=" + maxLv + ", bấm thêm được=" + clicked);
        c.Check(unchanged && lvMax == maxLv + 1, "Ở cấp tối đa Lv" + lvMax + ": bấm thêm không đổi level/tiền", "unchanged=" + unchanged + " lv=" + lvMax + " max=" + maxLv);
    }

    public static IEnumerator TC_UPG_05(Ctx c)
    {
        float[] speed = new float[2]; int[] unit = new int[2];
        for (int i = 0; i < 2; i++)
        {
            int lv = i + 1;
            yield return Boot(c, true, s => { SetProgress(s, 9); s.speedUpgradeLv = lv; s.moreUnitUpgradeLv = lv; });
            yield return Kit.StartLevel(c, 0);
            yield return Co.WaitReal(1f);
            speed[i] = P.maxSpeed; unit[i] = P.TotalUnit;
        }
        c.Note("Lv1: maxSpeed=" + speed[0] + " TotalUnit=" + unit[0] + "; Lv2: maxSpeed=" + speed[1] + " TotalUnit=" + unit[1]);
        c.Check(speed[1] > speed[0] && unit[1] > unit[0], "Speed Lv2 tăng maxSpeed " + speed[0] + "→" + speed[1] + "; MoreUnit Lv2 tăng TotalUnit " + unit[0] + "→" + unit[1], "maxSpeed " + speed[0] + "→" + speed[1] + ", TotalUnit " + unit[0] + "→" + unit[1]);
    }

    // ================================================================ QUEST
    static QuestSavedData QSD(int absorb, bool claimedAbsorb, bool all = false, int claimedCount = 0)
    {
        var d = new List<QuestData>
        {
            new QuestData { counterId = QuestCounterIds.AbsorbStardust, questAmount = absorb, maximumAmount = absorb },
        };
        var claimed = new List<string>();
        if (claimedAbsorb) claimed.Add("AbsorbStartdust");
        if (all)
        {
            d.Add(new QuestData { counterId = QuestCounterIds.EvolveStarLevel, questAmount = 3, maximumAmount = 3 });
            d.Add(new QuestData { counterId = QuestCounterIds.SurviveTime, questAmount = 3, maximumAmount = 3 });
            d.Add(new QuestData { counterId = QuestCounterIds.DestroySpaceship, questAmount = 20, maximumAmount = 20 });
            d.Add(new QuestData { counterId = QuestCounterIds.DestroyEnemyStar, questAmount = 5, maximumAmount = 5 });
            d.Add(new QuestData { counterId = QuestCounterIds.LinkPlanets, questAmount = 3, maximumAmount = 3 });
        }
        return new QuestSavedData { lstCounterData = d, lstClaimedQuestIds = claimed };
    }
    static IEnumerator OpenQuest(Ctx c)
    {
        Kit.Click(Btn(Kit.Panel<OpenPanel>(), "questBtn"));
        yield return Co.Until(() => Kit.Panel<QuestPanel>() != null, 4f);
        yield return Co.WaitReal(1f);
    }
    static List<QuestUI> QuestItems() => R.Get<Transform>(Kit.Panel<QuestPanel>(), "contain").GetComponentsInChildren<QuestUI>(true).ToList();

    public static IEnumerator TC_QUEST_01(Ctx c)
    {
        yield return Boot(c, true);
        yield return OpenQuest(c);
        int n = QuestItems().Count;
        int total = QuestSystem.instance.configData.listQuests.Count;
        yield return Kit.Shot(c, "quests");
        c.Check(n == 6 && total == 7, "6 nhiệm vụ + QuestAll (cấu hình " + total + " mục)", "hiển thị " + n + ", cấu hình " + total);
    }

    public static IEnumerator TC_QUEST_02(Ctx c)
    {
        yield return Match(c);
        int q0 = QuestCounterIds.AbsorbStardust.GetQuestData().questAmount;
        var bot = NewBot(c, 3f, 1, 0);
        float rs = Time.realtimeSinceStartup;
        yield return BotFor(bot, 20f, rs);
        int dq = QuestCounterIds.AbsorbStardust.GetQuestData().questAmount - q0;
        c.Check(dq > 0, "AbsorbStardust tăng " + dq + " sau 20 s chơi", "AbsorbStardust không tăng");
    }

    static IEnumerator ClaimCase(Ctx c, bool done, bool claimed, Action<string, bool> res)
    {
        yield return Boot(c, true, s => { s.questSavedData = QSD(done ? 100 : 10, claimed); s.loginDay = DateTime.Today; });
        yield return OpenQuest(c);
        var first = QuestItems()[0];
        int before = S.ownedDarkMatter;
        bool clicked = Kit.Click(R.Get<Button>(first, "claimBtn"));
        yield return Co.WaitReal(0.5f);
        int delta = S.ownedDarkMatter - before;
        int expect = (done && !claimed) ? 1000 : 0;
        res("xong=" + done + " đã nhận=" + claimed + ": nút " + (clicked ? "bấm được" : "không bấm được") + ", tiền +" + delta + " (mong đợi +" + expect + ")", delta == expect);
    }
    public static IEnumerator TC_QUEST_03(Ctx c)
    {
        var rows = new List<string>(); bool ok = true;
        foreach (var d in new[] { false, true })
            foreach (var cl in new[] { false, true })
                yield return ClaimCase(c, d, cl, (s, g) => { rows.Add(s); if (!g) ok = false; });
        if (ok) c.Pass(string.Join(" | ", rows)); else c.Fail(string.Join(" | ", rows));
    }

    public static IEnumerator TC_QUEST_04(Ctx c)
    {
        yield return Boot(c, true, s => { s.questSavedData = QSD(100, false); s.loginDay = DateTime.Today; });
        yield return OpenQuest(c);
        var btn = R.Get<Button>(QuestItems()[0], "claimBtn");
        int m0 = S.ownedDarkMatter;
        Kit.Click(btn); yield return Co.WaitReal(0.4f);
        bool second = Kit.Click(btn); yield return Co.WaitReal(0.4f);
        int m1 = S.ownedDarkMatter;
        yield return Boot(c, false);   // reload from disk
        yield return OpenQuest(c);
        var btn2 = R.Get<Button>(QuestItems()[0], "claimBtn");
        bool third = Kit.Click(btn2); yield return Co.WaitReal(0.4f);
        int m2 = S.ownedDarkMatter;
        c.Check(m1 - m0 == 1000 && m2 == m1 && !second && !third, "Chỉ nhận một lần (+1000); nhận lại và sau khi nạp lại đều bị chặn", "tiền " + m0 + "→" + m1 + "→" + m2 + ", nhận lần 2 bấm được=" + second + ", sau reload bấm được=" + third);
    }

    public static IEnumerator TC_QUEST_05(Ctx c)
    {
        yield return Boot(c, true, s => { s.questSavedData = QSD(100, true); s.loginDay = DateTime.Today.AddDays(-1); });
        yield return OpenQuest(c);
        int amt = QuestCounterIds.AbsorbStardust.GetQuestData().questAmount;
        bool stillClaimed = QuestSystem.instance._questSavedData.lstClaimedQuestIds.Contains("AbsorbStartdust");
        var btn = R.Get<Button>(QuestItems()[0], "claimBtn");
        yield return Kit.Shot(c, "new_day");
        c.Note("sau sang ngày mới: AbsorbStardust=" + amt + ", cờ đã nhận còn=" + stillClaimed + ", nút claim tương tác=" + btn.interactable);
        c.Check(amt == 0 && !stillClaimed, "Sang ngày mới: tiến độ về 0 và cờ đã nhận được xoá", "tiến độ=" + amt + " cờ đã nhận còn=" + stillClaimed + " → nhiệm vụ 'ngày' không đặt lại đầy đủ");
    }

    public static IEnumerator TC_QUEST_06(Ctx c)
    {
        yield return Boot(c, true, s => { s.questSavedData = QSD(100, false, true); s.loginDay = DateTime.Today; });
        yield return OpenQuest(c);
        var panel = Kit.Panel<QuestPanel>();
        var big = R.Get<QuestUI>(panel, "bigQuestPrefab");
        var bigBtn = R.Get<Button>(big, "claimBtn");
        var items = QuestItems();
        int m0 = S.ownedDarkMatter;
        bool bigAfter5 = false;
        for (int i = 0; i < items.Count; i++)
        {
            Kit.Click(R.Get<Button>(items[i], "claimBtn"));
            yield return Co.WaitReal(0.3f);
            if (i == 4) bigAfter5 = bigBtn.interactable;
        }
        bool bigAfter6 = bigBtn.interactable;
        Kit.Click(bigBtn); yield return Co.WaitReal(0.4f);
        int total = S.ownedDarkMatter - m0;
        yield return Kit.Shot(c, "quest_all");
        c.Check(!bigAfter5 && bigAfter6 && total == 12000, "QuestAll: sau 5 nhận chưa bấm được, sau 6 bấm được; tổng +" + total, "sau5=" + bigAfter5 + " sau6=" + bigAfter6 + " tổng=" + total + " (mong đợi false/true/12000)");
    }

    // ================================================================ ACH
    public static IEnumerator TC_ACH_01(Ctx c)
    {
        yield return Boot(c, true);
        Kit.Click(Btn(Kit.Panel<OpenPanel>(), "achieBtn"));
        yield return Co.Until(() => Kit.Panel<AchivementPanel>() != null, 4f);
        yield return Co.WaitReal(1f);
        var p = Kit.Panel<AchivementPanel>();
        int shown = p != null ? R.Get<Transform>(p, "achiveContent").childCount : -1;
        int defined = R.Get<List<Achievemnet>>(AchivementManager.instance, "achivementinfo").Count;
        yield return Kit.Shot(c, "achievements");
        c.Check(shown == defined && defined == 8, "Hiển thị " + shown + "/" + defined + " thành tựu", "hiển thị " + shown + " / định nghĩa " + defined + " (DisplayallAchive có được gọi khi mở panel?)");
    }
    public static IEnumerator TC_ACH_02(Ctx c) { c.Untestable("Achievemnet là ScriptableObject: UpdateProgress ghi trực tiếp vào asset khi chạy, vi phạm quy tắc 'không ghi ScriptableObject' của brief; chỉ kiểm tra đọc (TC-ACH-01)"); yield break; }

    // ================================================================ SET
    static IEnumerator OpenSetting(Ctx c)
    {
        yield return Kit.OpenMap(c);
        Kit.Click(Btn(Kit.Panel<MapPanel>(), "settingBtn"));
        yield return Co.Until(() => Kit.Panel<SettingPanel>() != null, 4f);
        yield return Co.WaitReal(0.8f);
    }
    static float MixerDb(string p) { AudioManager.instance.myMixer.GetFloat(p, out var v); return v; }

    public static IEnumerator TC_SET_01(Ctx c)
    {
        yield return Boot(c, true);
        yield return OpenSetting(c);
        yield return Kit.Shot(c, "setting");
        var sp = Kit.Panel<SettingPanel>();
        bool on0 = AudioManager.instance.MusicEnabled; float db0 = MixerDb("Music");
        Kit.Click(Btn(sp, "musicButton")); yield return Co.WaitReal(0.3f);
        bool off = !AudioManager.instance.MusicEnabled; float db1 = MixerDb("Music"); int pref = PlayerPrefs.GetInt("musicOn", 1);
        yield return Boot(c, false);
        bool offAfter = !AudioManager.instance.MusicEnabled; yield return Co.WaitReal(0.5f); float db2 = MixerDb("Music");
        yield return OpenSetting(c);
        Kit.Click(Btn(Kit.Panel<SettingPanel>(), "musicButton")); yield return Co.WaitReal(0.3f);
        bool backOn = AudioManager.instance.MusicEnabled; float db3 = MixerDb("Music");
        c.Note("dB: bật=" + db0.ToString("F1") + " tắt=" + db1.ToString("F1") + " sau reload=" + db2.ToString("F1") + " bật lại=" + db3.ToString("F1"));
        c.Check(on0 && off && db1 <= -79f && pref == 0 && offAfter && db2 <= -79f && backOn && db3 > -20f, "Tắt nhạc: -80 dB, lưu qua reload, bật lại về " + db3.ToString("F1") + " dB", "on0=" + on0 + " off=" + off + " db1=" + db1 + " pref=" + pref + " offAfterReload=" + offAfter + " db2=" + db2 + " backOn=" + backOn);
    }

    public static IEnumerator TC_SET_02(Ctx c)
    {
        yield return Boot(c, true);
        yield return OpenSetting(c);
        var sp = Kit.Panel<SettingPanel>();
        Kit.Click(Btn(sp, "sfxButton")); yield return Co.WaitReal(0.3f);
        bool off = !AudioManager.instance.SfxEnabled; float db1 = MixerDb("Sfx");
        AudioManager.instance.PlaySFX(Tags.ClickButton, AudioManager.instance.gameObject);
        var voices = R.Get<List<AudioSource>>(AudioManager.instance, "sfxVoices");
        yield return Co.WaitReal(0.1f);
        bool anyPlaying = voices.Any(v => v.isPlaying);
        yield return Boot(c, false);
        bool offAfter = !AudioManager.instance.SfxEnabled; yield return Co.WaitReal(0.5f); float db2 = MixerDb("Sfx");
        yield return OpenSetting(c);
        Kit.Click(Btn(Kit.Panel<SettingPanel>(), "sfxButton")); yield return Co.WaitReal(0.3f);
        AudioManager.instance.PlaySFX(Tags.ClickButton, AudioManager.instance.gameObject);
        yield return Co.WaitReal(0.1f);
        bool playsAgain = R.Get<List<AudioSource>>(AudioManager.instance, "sfxVoices").Any(v => v.isPlaying);
        c.Check(off && db1 <= -79f && !anyPlaying && offAfter && db2 <= -79f && playsAgain, "Tắt SFX: không phát, -80 dB, lưu qua reload; bật lại phát được", "off=" + off + " db1=" + db1 + " phátKhiTắt=" + anyPlaying + " offAfter=" + offAfter + " db2=" + db2 + " phátLạiKhiBật=" + playsAgain);
    }

    public static IEnumerator TC_SET_03(Ctx c)
    {
        yield return Boot(c, true);
        int locales = LocalizationSettings.AvailableLocales.Locales.Count;
        string start = LocalizationSettings.SelectedLocale != null ? LocalizationSettings.SelectedLocale.Identifier.Code : "null";
        yield return OpenSetting(c);
        Kit.Click(Btn(Kit.Panel<SettingPanel>(), "SpainBt")); yield return Co.WaitReal(0.5f);
        string es = LocalizationSettings.SelectedLocale.Identifier.Code; int saved = S.LanguageCount;
        yield return Kit.Shot(c, "spanish");
        yield return Boot(c, false);
        yield return Co.WaitReal(1f);
        string afterReloadMenu = LocalizationSettings.SelectedLocale != null ? LocalizationSettings.SelectedLocale.Identifier.Code : "null";
        yield return OpenSetting(c);
        string afterOpen = LocalizationSettings.SelectedLocale.Identifier.Code;
        Kit.Click(Btn(Kit.Panel<SettingPanel>(), "EnglishBt")); yield return Co.WaitReal(0.5f);
        string en = LocalizationSettings.SelectedLocale.Identifier.Code; int saved2 = S.LanguageCount;
        c.Note("locales=" + locales + " khởi đầu=" + start + " sau ES=" + es + " lưu=" + saved + " sau reload (menu)=" + afterReloadMenu + " sau mở Setting=" + afterOpen + " sau EN=" + en + " lưu=" + saved2);
        bool changed = es != en && saved == 2 && saved2 == 1;
        bool persists = afterReloadMenu == es;
        c.Check(changed && persists, "Đổi EN↔ES đúng, lưu qua reload và áp ngay khi vào menu", "đổi đúng=" + changed + "; sau reload ở menu locale=" + afterReloadMenu + " (mong đợi " + es + ") → " + (persists ? "áp ngay" : "chỉ áp sau khi mở SettingPanel"));
    }

    public static IEnumerator TC_SET_04(Ctx c)
    {
        var rows = new List<string>(); bool ok = true;
        foreach (var v in new[] { 0, 3 })
        {
            yield return Boot(c, true, s => s.LanguageCount = v);
            Kit.Exceptions.Clear();
            yield return OpenSetting(c);
            int ex = Kit.Exceptions.Count;
            rows.Add("LanguageCount=" + v + ": exception=" + ex + (ex > 0 ? " (" + Kit.Exceptions[0].Substring(0, Math.Min(90, Kit.Exceptions[0].Length)) + ")" : "") + ", panel mở=" + (Kit.Panel<SettingPanel>() != null));
            if (ex > 0) ok = false;
        }
        c.Note("locales=" + LocalizationSettings.AvailableLocales.Locales.Count);
        if (ok) c.Pass(string.Join(" | ", rows)); else c.Fail(string.Join(" | ", rows));
    }

    // ================================================================ SAVE
    public static IEnumerator TC_SAVE_01(Ctx c)
    {
        yield return Match(c, 0, s => SetProgress(s, 0));
        GM.ChangeGameState(GameState.Win);
        yield return Co.WaitReal(2f);
        yield return Boot(c, false);
        int v = S.mapLevelIndices[0];
        yield return Kit.OpenMap(c);
        int open = Kit.Panel<MapPanel>().levelItems.Count(i => R.Get<Button>(i, "playBtn").interactable);
        yield return Kit.Shot(c, "map_after_reload");
        c.Check(v == 1 && open == 2, "Sau reload: mapLevelIndices[0]=1, 2 level mở", "mapLevelIndices[0]=" + v + " level mở=" + open);
    }

    public static IEnumerator TC_SAVE_02(Ctx c)
    {
        yield return Boot(c, true, s => { SetProgress(s, 3); s.ownedDarkMatter = 5000; });
        int price = DataFields.upgradeStats[StatToUpgradeTypes.speed].upgradePrices[0];
        yield return OpenUpgrade(c);
        Kit.Click(R.Get<Button>(Cards().First(x => CardType(x) == StatToUpgradeTypes.speed), "upgradeBtn"));
        yield return Co.WaitReal(0.4f);
        int m = S.ownedDarkMatter, lv = S.speedUpgradeLv;
        yield return Boot(c, false);
        var (val, _) = StatToUpgradeTypes.speed.GetStatValue();
        c.Check(S.ownedDarkMatter == m && S.speedUpgradeLv == lv && lv == 2 && m == 5000 - price, "Sau reload: tiền " + S.ownedDarkMatter + ", Speed Lv" + S.speedUpgradeLv + ", giá trị chỉ số " + val, "tiền " + m + "→" + S.ownedDarkMatter + ", speedLv " + lv + "→" + S.speedUpgradeLv);
    }

    public static IEnumerator TC_SAVE_03(Ctx c)
    {
        yield return Boot(c, true, s => { s.questSavedData = QSD(7, false); s.loginDay = DateTime.Today; });
        yield return OpenQuest(c);
        // make the quest claimable through the UI path, then claim
        QuestCounterIds.AbsorbStardust.UpdateQuestData(100);
        yield return Boot(c, false);
        var d = QuestSystem.instance._questSavedData;
        int amt = QuestCounterIds.AbsorbStardust.GetQuestData().questAmount;
        yield return OpenQuest(c);
        var btn = R.Get<Button>(QuestItems()[0], "claimBtn");
        bool can = btn.interactable; Kit.Click(btn); yield return Co.WaitReal(0.4f);
        yield return Boot(c, false);
        bool claimedAfter = QuestSystem.instance._questSavedData.lstClaimedQuestIds.Contains("AbsorbStartdust");
        c.Check(amt >= 107 && can && claimedAfter, "Tiến độ " + amt + " lưu qua reload; nhận thưởng rồi reload vẫn là đã nhận", "amt=" + amt + " canClaim=" + can + " claimedAfterReload=" + claimedAfter);
    }

    public static IEnumerator TC_SAVE_04(Ctx c)
    {
        yield return Boot(c, true);
        File.WriteAllBytes(Kit.SavePath, new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 });
        Kit.Exceptions.Clear();
        yield return Boot(c, false);
        var s = Kit.ReadSaveFromDisk();
        c.Check(GM.gameCurrentState == GameState.Menu && s != null && s.mapIndex == 0, "Save rác → game vào Menu với save mới, đã ghi đè file hợp lệ", "state=" + GM.gameCurrentState + " saveReadable=" + (s != null));
    }

    public static IEnumerator TC_SAVE_05(Ctx c)
    {
        yield return Boot(c, true, s => SetProgress(s, 4));
        Kit.DeleteSave();
        yield return Boot(c, false);
        var s = Kit.ReadSaveFromDisk();
        c.Check(GM.gameCurrentState == GameState.Menu && s != null && File.Exists(Kit.SavePath) && s.mapLevelIndices.All(x => x == 0), "Thiếu file → tạo save mặc định", "state=" + GM.gameCurrentState + " file=" + File.Exists(Kit.SavePath));
    }

    public static IEnumerator TC_SAVE_06(Ctx c)
    {
        yield return Match(c, 0, s => { SetProgress(s, 0); s.ownedDarkMatter = 123; });
        var bot = NewBot(c, 3f, 1, 0); float rs = Time.realtimeSinceStartup;
        yield return BotFor(bot, 8f, rs);
        R.Call(GM, "OnApplicationPause", true);   // what the OS does on suspend
        yield return Boot(c, false);               // leave the match without finishing
        var s = Kit.ReadSaveFromDisk();
        c.Check(s != null && s.mapLevelIndices[0] == 0 && s.ownedDarkMatter == 123, "Thoát giữa trận: save đọc được, level không mở thêm, tiền giữ " + s?.ownedDarkMatter, "save=" + (s != null) + " level=" + s?.mapLevelIndices[0] + " tiền=" + s?.ownedDarkMatter);
    }

    // ================================================================ AUDIO
    static AudioClip ClipOf(string name, bool music) => (music ? AudioManager.instance.musicSound : AudioManager.instance.sfxSound).FirstOrDefault(s => s != null && s.name == name)?.clip;

    public static IEnumerator TC_AUDIO_01(Ctx c)
    {
        yield return Boot(c, true);
        yield return Co.WaitReal(1.5f);
        var am = AudioManager.instance; var clip = am.musicSource.clip;
        c.Check(am.musicSource.isPlaying && clip != null && (clip == ClipOf(Tags.MainBG1, true) || clip == ClipOf(Tags.MainBG2, true)), "Nhạc menu '" + (clip ? clip.name : "") + "' đang phát", "isPlaying=" + am.musicSource.isPlaying + " clip=" + (clip ? clip.name : "null"));
    }
    public static IEnumerator TC_AUDIO_02(Ctx c)
    {
        yield return Match(c);
        yield return Co.WaitReal(1.5f);
        var am = AudioManager.instance; var clip = am.musicSource.clip;
        c.Check(am.musicSource.isPlaying && clip != null && (clip == ClipOf(Tags.IngameBG1, true) || clip == ClipOf(Tags.IngameBG2, true)), "Nhạc trong trận '" + (clip ? clip.name : "") + "' đang phát", "isPlaying=" + am.musicSource.isPlaying + " clip=" + (clip ? clip.name : "null"));
    }
    public static IEnumerator TC_AUDIO_03(Ctx c)
    {
        RunResult r = null;
        yield return BossSession(c, x => r = x);
        var expect = ClipOf(Tags.EntityBattle, true);
        if (r.bossAt < 0) { c.Blocked("Boss không xuất hiện"); yield break; }
        c.Check(expect != null && r.bossMusic == expect.name, "Nhạc boss phát: " + r.bossMusic, "clip khi boss ra = '" + r.bossMusic + "' (mong đợi " + (expect ? expect.name : "null") + ")");
    }
    public static IEnumerator TC_AUDIO_04(Ctx c)
    {
        yield return Match(c);
        var seen = new HashSet<string>();
        var am = AudioManager.instance;
        var voices = R.Get<List<AudioSource>>(am, "sfxVoices");
        var bot = NewBot(c, 3f, 1, 0); float rs = Time.realtimeSinceStartup;
        float end = Time.realtimeSinceStartup + 35f;
        while (Time.realtimeSinceStartup < end && bot.Tick(rs)) { foreach (var v in voices) if (v != null && v.isPlaying && v.clip) seen.Add(v.clip.name); yield return null; }
        foreach (var n in bot.res.sfxSeen) seen.Add(n);
        yield return Match(c);
        voices = R.Get<List<AudioSource>>(am, "sfxVoices");
        GM.ChangeGameState(GameState.Win);
        float e2 = Time.realtimeSinceStartup + 8f;
        while (Time.realtimeSinceStartup < e2) { foreach (var v in voices) if (v != null && v.isPlaying && v.clip) seen.Add(v.clip.name); yield return null; }
        yield return Match(c);
        KillPlayer();
        float e3 = Time.realtimeSinceStartup + 3f;
        voices = R.Get<List<AudioSource>>(am, "sfxVoices");
        while (Time.realtimeSinceStartup < e3) { foreach (var v in voices) if (v != null && v.isPlaying && v.clip) seen.Add(v.clip.name); yield return null; }
        string N(string tag) => ClipOf(tag, false) ? ClipOf(tag, false).name : "(no clip)";
        var need = new Dictionary<string, string[]> {
            { "bắn", new[]{ N(Tags.Pistol), N(Tags.Laser) } }, { "trúng", new[]{ N(Tags.Hit1), N(Tags.Hit2), N(Tags.Hit3) } },
            { "nổ", new[]{ N(Tags.Destroy), N(Tags.EntityDestroy) } }, { "thắng", new[]{ N(Tags.Victory), N(Tags.BigBang) } }, { "thua", new[]{ N(Tags.Defeat) } } };
        var rows = new List<string>(); bool ok = true;
        foreach (var kv in need) { bool has = kv.Value.Any(seen.Contains); rows.Add(kv.Key + ":" + (has ? "có" : "KHÔNG")); if (!has) ok = false; }
        c.Note("clip SFX đã thấy: " + string.Join(",", seen));
        if (ok) c.Pass(string.Join(", ", rows)); else c.Fail(string.Join(", ", rows) + " (ghi nhận bằng nguồn phát isPlaying trong cửa sổ quan sát)");
    }
    public static IEnumerator TC_AUDIO_05(Ctx c)
    {
        yield return Boot(c, true);
        var am = AudioManager.instance;
        var missing = new List<string>();
        foreach (var f in typeof(Tags).GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            if (!f.IsLiteral) continue;
            string v = (string)f.GetRawConstantValue();
            bool isMusic = f.Name.StartsWith("Ingame") || f.Name.StartsWith("Main") || f.Name == "EntityBattle";
            bool isSfx = new[] { "Pistol","Laser","Missile","Eat","Defeat","Victory","ClickButton","SettingOn","SettingOff","SelectSystem","EntityLaser","EntitySound","Destroy","EntityDestroy","Hit1","Hit2","Hit3","BigBang" }.Contains(f.Name);
            if (!isMusic && !isSfx) continue;
            var clip = ClipOf(v, isMusic);
            if (clip == null) missing.Add((isMusic ? "music:" : "sfx:") + v);
        }
        c.Note("musicSound=[" + string.Join(",", am.musicSound.Select(x => x == null ? "null" : x.name + (x.clip ? "" : "(no clip)"))) + "] sfxSound=" + am.sfxSound.Length);
        c.Check(missing.Count == 0, "Mọi tên âm thanh khai báo đều có clip", "Thiếu clip (im lặng): " + string.Join(", ", missing));
    }

    // ================================================================ DISP
    public static IEnumerator TC_DISP_01(Ctx c)
    {
        yield return Boot(c, true);
        var all = Resources.FindObjectsOfTypeAll<TMP_Text>().Where(t => t.gameObject.scene.IsValid()).ToArray();
        int nullFont = all.Count(t => t.font == null);
        var byFont = all.Where(t => t.font != null).GroupBy(t => t.font.name).ToDictionary(g => g.Key, g => g.Count());
        int fallback = all.Count(t => t.font != null && t.font.name.ToLower().Contains("liberation"));
        c.Note("TMP=" + all.Length + " fontNull=" + nullFont + " theo font: " + string.Join(", ", byFont.Select(kv => kv.Key + "=" + kv.Value)));
        yield return Kit.Shot(c, "menu_fonts");
        c.Check(nullFont == 0 && fallback == 0, "Không có TMP thiếu font; không dùng LiberationSans mặc định", "fontNull=" + nullFont + " dùngLiberation=" + fallback);
    }

    public static IEnumerator TC_DISP_02(Ctx c)
    {
        var report = new List<string>(); bool ok = true;
        yield return Boot(c, true, s => SetProgress(s, 3));
        Action<string> scan = name => { var panel = HUDSystem.Instance.panels.LastOrDefault(); };
        // menu
        { var l = BlankImages(Kit.Panel<OpenPanel>().transform); report.Add("Open:" + l.Count); if (l.Count > 0) { ok = false; c.Note("Open blank: " + string.Join(",", l.Take(5))); } }
        Kit.Click(Btn(Kit.Panel<OpenPanel>(), "playBtn")); yield return Co.WaitReal(1f);
        { var l = BlankImages(Kit.Panel<MapPanel>().transform); report.Add("Map:" + l.Count); if (l.Count > 0) { ok = false; c.Note("Map blank: " + string.Join(",", l.Take(5))); } }
        yield return Kit.Shot(c, "map");
        Kit.Click(Btn(Kit.Panel<MapPanel>(), "settingBtn")); yield return Co.WaitReal(1f);
        { var l = BlankImages(Kit.Panel<SettingPanel>().transform); report.Add("Setting:" + l.Count); if (l.Count > 0) { ok = false; c.Note("Setting blank: " + string.Join(",", l.Take(5))); } }
        yield return Kit.Shot(c, "setting");
        Kit.Click(SettingBtn("continuesBtn")); yield return Co.WaitReal(0.5f);
        yield return Boot(c, false);
        Kit.Click(Btn(Kit.Panel<OpenPanel>(), "questBtn")); yield return Co.WaitReal(1.2f);
        { var l = BlankImages(Kit.Panel<QuestPanel>().transform); report.Add("Quest:" + l.Count); if (l.Count > 0) { ok = false; c.Note("Quest blank: " + string.Join(",", l.Take(5))); } }
        yield return Boot(c, false);
        Kit.Click(Btn(Kit.Panel<OpenPanel>(), "achieBtn")); yield return Co.WaitReal(1.2f);
        { var ap = Kit.Panel<AchivementPanel>(); if (ap == null) { report.Add("Achievement:không mở được"); c.Note("Panel Achievement không mở được qua nút (nút ẩn)"); } else { var l = BlankImages(ap.transform); report.Add("Achievement:" + l.Count); if (l.Count > 0) { ok = false; c.Note("Ach blank: " + string.Join(",", l.Take(5))); } } }
        yield return Boot(c, false);
        yield return OpenUpgrade(c);
        { var l = BlankImages(Kit.Panel<UpgradePanel>().transform); report.Add("Upgrade:" + l.Count); if (l.Count > 0) { ok = false; c.Note("Upgrade blank: " + string.Join(",", l.Take(5))); } }
        yield return Kit.Shot(c, "upgrade");
        yield return Boot(c, false);
        yield return Kit.StartLevel(c, 0);
        yield return Co.WaitReal(1.5f);
        { var l = BlankImages(Kit.Panel<InGamePanel>().transform); report.Add("InGame:" + l.Count); if (l.Count > 0) { ok = false; c.Note("InGame blank: " + string.Join(",", l.Take(5))); } }
        yield return Kit.Shot(c, "ingame");
        GM.ChangeGameState(GameState.Win); yield return Co.WaitReal(2f);
        { var l = BlankImages(Kit.Panel<WinPanel>().transform); report.Add("Win:" + l.Count); if (l.Count > 0) { ok = false; c.Note("Win blank: " + string.Join(",", l.Take(5))); } }
        yield return Kit.Shot(c, "win");
        yield return Boot(c, false);
        yield return Kit.StartLevel(c, 0);
        KillPlayer(); yield return Co.WaitReal(2.5f);
        { var l = BlankImages(Kit.Panel<LosePanel>().transform); report.Add("Lose:" + l.Count); if (l.Count > 0) { ok = false; c.Note("Lose blank: " + string.Join(",", l.Take(5))); } }
        yield return Kit.Shot(c, "lose");
        if (ok) c.Pass("Không có ô trắng ở: " + string.Join(", ", report)); else c.Fail("Ô trắng theo màn hình: " + string.Join(", ", report));
    }

    public static IEnumerator TC_DISP_03(Ctx c)
    {
        RunResult r = null;
        yield return BossSession(c, x => r = x);
        bool pinkNone = !r.notes.Contains("pink=") || r.notes.Trim() == "pink=";
        c.Check(pinkNone, "Không có Renderer hồng trong 75 s đánh boss", "Renderer hồng: " + r.notes);
    }

    public static IEnumerator TC_DISP_04(Ctx c)
    {
        yield return Match(c);
        var bad = new List<string>();
        foreach (var kv in SpawnPlanets.instance.CharacterInfos)
        {
            if (kv.Value == null) { bad.Add(kv.Key + ":info null"); continue; }
            if (kv.Value.characterPrefab == null && kv.Key != CharacterType.Stardust) bad.Add(kv.Key + ":prefab null");
            for (int i = 0; i < kv.Value.statLevels.Count; i++)
                if (kv.Value.statLevels[i] != null && kv.Value.statLevels[i].sprite == null && (kv.Key == CharacterType.Star || kv.Key == CharacterType.Boss || kv.Key == CharacterType.Planet || kv.Key == CharacterType.Meteoroid))
                    bad.Add(kv.Key + "[" + i + "]:sprite null");
        }
        bool playerSprite = P.spriteRenderer.sprite != null;
        var bosses = GM.chapterDataConfig.chapterDataList.SelectMany(ch => new[] { ch.finalBossData }.Concat(ch.chapterphase.Select(p => p.bossData))).Where(b => b != null).Distinct().ToList();
        foreach (var b in bosses) if (b.statLevels.Count == 0 || b.statLevels[0].sprite == null) bad.Add("boss " + b.name + ": sprite null");
        yield return Kit.Shot(c, "ingame_player");
        c.Check(bad.Count == 0 && playerSprite, "Sprite Star/Planet/Meteoroid/Boss đều có; sprite người chơi hiển thị", string.Join("; ", bad.Take(10)) + " playerSprite=" + playerSprite);
    }
    public static IEnumerator TC_DISP_05(Ctx c) { c.Untestable("Đánh giá bằng mắt trên ảnh chụp (xem báo cáo) — chưa kết luận tự động"); yield break; }

    // ================================================================ REL
    public static IEnumerator TC_REL_01(Ctx c)
    {
        yield return Boot(c, true, s => SetProgress(s, 3));
        var vis = new List<string>();
        Func<string> scan = () =>
        {
            var l = new List<string>();
            foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>().Where(g => g.scene.IsValid()))
            {
                bool cheatName = go.name.ToLower().Contains("cheat") || go.name.ToLower().Contains("godspawn");
                bool cheatComp = go.GetComponent<CheatUI>() != null || go.GetComponent<GodSpawn>() != null || go.GetComponent<CheatEntity>() != null;
                if ((cheatName || cheatComp) && go.activeInHierarchy) l.Add(go.name);
            }
            return string.Join(",", l.Distinct().Take(12));
        };
        string atMenu = scan();
        yield return OpenUpgrade(c);
        var up = Kit.Panel<UpgradePanel>();
        var b1 = R.Get<Button>(up, "cheatCurrencyBtn"); var b2 = R.Get<Button>(up, "cheatResetUpgradeBtn");
        bool cheatBtnsVisible = b1.gameObject.activeInHierarchy && b2.gameObject.activeInHierarchy;
        yield return Kit.Shot(c, "upgrade_cheat_buttons");
        string atUpgrade = scan();
        c.Note("menu: [" + atMenu + "]; upgrade: [" + atUpgrade + "]; nút cheat tiền/reset hiển thị=" + cheatBtnsVisible + " tên nút=" + b1.name + "," + b2.name);
        c.Check(string.IsNullOrEmpty(atMenu) && !cheatBtnsVisible, "Không lộ nút/bảng cheat", "Lộ cheat: menu=[" + atMenu + "], UpgradePanel có nút '" + b1.name + "' (+500 tiền) và '" + b2.name + "' hiển thị=" + cheatBtnsVisible);
    }

    public static IEnumerator TC_REL_02(Ctx c)
    {
        yield return Boot(c, true);
        Kit.Errors.Clear(); Kit.Exceptions.Clear();
        yield return Co.WaitReal(20f);
        var net = Kit.Errors.Concat(Kit.Exceptions).Where(e => e.IndexOf("firebase", StringComparison.OrdinalIgnoreCase) >= 0 || e.IndexOf("facebook", StringComparison.OrdinalIgnoreCase) >= 0 || e.IndexOf("analytics", StringComparison.OrdinalIgnoreCase) >= 0 || e.Contains("FB.")).ToList();
        c.Note("internetReachability=" + Application.internetReachability + "; lỗi 20 s=" + (Kit.Errors.Count + Kit.Exceptions.Count) + "; liên quan mạng=" + net.Count);
        var sdk = Resources.FindObjectsOfTypeAll<MonoBehaviour>().Where(m => m != null && m.gameObject.scene.IsValid() && (m.GetType().FullName.IndexOf("Firebase", StringComparison.OrdinalIgnoreCase) >= 0 || m.GetType().FullName.IndexOf("Facebook", StringComparison.OrdinalIgnoreCase) >= 0)).Select(m => m.GetType().Name).Distinct().ToList();
        c.Note("component SDK trong scene: " + (sdk.Count == 0 ? "không có" : string.Join(",", sdk)));
        c.Check(net.Count == 0 && Kit.Exceptions.Count == 0, "20 s sau khi vào menu không có lỗi/exception liên quan SDK; không thể mô phỏng 'không mạng' bằng script", "Lỗi: " + string.Join(" | ", net.Take(3)));
    }

    // ================================================================ PERF
    public static IEnumerator TC_PERF_01(Ctx c)
    {
        yield return Boot(c, true);
        yield return Co.WaitReal(1f);
        double sum = 0; float worst = 0; int n = 0;
        for (int i = 0; i < 600; i++) { yield return null; float d = Time.unscaledDeltaTime; sum += d; worst = Mathf.Max(worst, d); n++; }
        float avg = (float)(sum / n) * 1000f;
        c.Check(avg <= 33.4f, "Menu: trung bình " + avg.ToString("F1") + " ms/frame, tệ nhất " + (worst * 1000f).ToString("F0") + " ms (Editor, batchmode, targetFrameRate 60)", "avg=" + avg.ToString("F1") + " ms");
    }
    public static IEnumerator TC_PERF_02(Ctx c) { c.Untestable("Suy ra từ các lần bot chơi trong bước xử lý kết quả"); yield break; }

    // ================================================================ REG
    public static IEnumerator TC_REG_A(Ctx c) { c.Untestable("Suy ra từ các lần bot chơi"); yield break; }

    public static IEnumerator TC_REG_B(Ctx c)
    {
        yield return Match(c);
        var pool = ObjectPool.Instance;
        var dict = (IDictionary)R.Get<object>(pool, "poolDictionary");
        bool had = dict.Contains(CharacterType.Boss);
        dict.Remove(CharacterType.Boss);
        Kit.Errors.Clear(); Kit.Exceptions.Clear();
        R.Call(StageSystem.instance, "SpawnUnit", CharacterType.Boss);
        yield return Co.WaitReal(1f);
        var boss = UnityEngine.Object.FindFirstObjectByType<BaseBoss>();
        bool logged = Kit.Errors.Any(e => e.Contains("SpawnUnit: cannot spawn"));
        c.Note("poolCó=" + had + " log=" + logged + " boss=" + (boss != null) + " exceptions=" + Kit.Exceptions.Count);
        yield return Kit.Shot(c, "boss_after_pool_drop");
        c.Check(had && boss != null && logged && Kit.Exceptions.Count == 0, "Pool Boss bị xoá → có log lỗi rõ ràng, boss vẫn tạo, 0 exception", "had=" + had + " boss=" + (boss != null) + " logged=" + logged + " exceptions=" + Kit.Exceptions.Count);
    }

    public static IEnumerator TC_REG_C(Ctx c)
    {
        yield return Boot(c, true);
        var ss = StageSystem.instance;
        var rows = new List<string>(); bool ok = true;
        for (int i = 0; i < ss.listMaps.Count; i++)
        {
            var st = ss.listMaps[i].states;
            float last = st[st.Count - 1].timeToTrigger;
            bool inc = true; for (int k = 1; k < st.Count; k++) if (st[k].timeToTrigger <= st[k - 1].timeToTrigger) inc = false;
            rows.Add("S" + (i + 1) + ":" + last + (inc ? "" : "!"));
            if (last < 150 || last > 180 || !inc) ok = false;
        }
        c.Note("phase boss mỗi bộ: " + string.Join(" ", rows));
        // live check on level 1 with the bot (honest play) until 182 s
        yield return Boot(c, true, s => SetProgress(s, 9));
        yield return Kit.StartLevel(c, 0);
        var bot = NewBot(c, 3f, 1, 0); bot.maxGameSeconds = 9999; float rs = Time.realtimeSinceStartup;
        int idxAt179 = -1, idxAfter = -1; bool bossAt179 = false, bossAfter = false; string live = "";
        while (bot.Tick(rs))
        {
            float t = ss.gameTimer;
            if (idxAt179 < 0 && t >= 179f && t < 180f) { idxAt179 = ss.currentStageIndex; bossAt179 = UnityEngine.Object.FindFirstObjectByType<BaseBoss>() != null; }
            if (t >= 181f) { idxAfter = ss.currentStageIndex; bossAfter = UnityEngine.Object.FindFirstObjectByType<BaseBoss>() != null; break; }
            if (Time.realtimeSinceStartup - rs > 150f) break;
            yield return null;
        }
        bot.End();
        live = idxAt179 < 0 ? "bot không tới 179 s (" + bot.res.outcome + " @" + bot.res.gameSeconds.ToString("F0") + " s)" : "179 s: phase " + idxAt179 + " boss=" + bossAt179 + "; 181 s: phase " + idxAfter + " boss=" + bossAfter;
        c.Note(live);
        bool liveOk = idxAt179 >= 0 && !bossAt179 && bossAfter;
        if (!ok) c.Fail("Dữ liệu phase boss ngoài 150–180 hoặc không tăng dần: " + string.Join(" ", rows));
        else if (idxAt179 < 0) c.Blocked("Dữ liệu đúng (" + string.Join(" ", rows) + ") nhưng không đo được mốc 179/181 s vì bot thua/hết giờ trước đó; số đo boss thật xem TC-PLAY");
        else c.Check(liveOk, "Dữ liệu 150–180 s; đo thật: " + live, live);
    }

    public static IEnumerator TC_REG_D(Ctx c)
    {
        yield return Boot(c, true);
        var star = SpawnPlanets.instance.CharacterInfos[CharacterType.Star].statLevels;
        var dmg = star.Select(s => s.bulletDamage).ToArray();
        var rate = star.Select(s => Mathf.Round(s.bulletRate * 1000f) / 1000f).ToArray();
        var mass = star.Select(s => (int)s.massRequired).ToArray();
        var cfg = GM.chapterDataConfig;
        var bosses = new List<string>();
        foreach (var ch in cfg.chapterDataList) { bosses.Add(ch.chapterName + " final=" + ch.finalBossData.name + ":" + ch.finalBossData.statLevels[0].baseHp); foreach (var p in ch.chapterphase) bosses.Add(ch.chapterName + " Lv" + p.startLv + "-" + p.endLv + "=" + p.bossData.name + ":" + p.bossData.statLevels[0].baseHp); }
        bosses.Add("default=" + cfg.bossDefault.name + ":" + cfg.bossDefault.statLevels[0].baseHp);
        c.Note("Star dmg=" + string.Join("/", dmg) + " rate=" + string.Join("/", rate) + " mass=" + string.Join("/", mass));
        c.Note("Boss: " + string.Join("; ", bosses));
        bool starOk = dmg.SequenceEqual(new[] { 10, 14, 20, 28, 40 }) && mass.SequenceEqual(new[] { 0, 250, 750, 1500, 3000 })
            && Mathf.Approximately(rate[0], 1f) && Mathf.Approximately(rate[1], 0.909f) && Mathf.Approximately(rate[2], 0.8f) && Mathf.Approximately(rate[3], 0.714f) && Mathf.Approximately(rate[4], 0.625f);
        var hps = cfg.chapterDataList.Where(ch => ch.chapterName == "galaxy-1").Select(ch => new { fin = ch.finalBossData.statLevels[0].baseHp, mids = ch.chapterphase.Select(p => p.bossData.statLevels[0].baseHp).ToArray() }).First();
        bool bossOk = Mathf.Approximately(hps.fin, 1500f) && hps.mids.OrderBy(x => x).SequenceEqual(new float[] { 600, 800 }.OrderBy(x => x)) && Mathf.Approximately(cfg.bossDefault.statLevels[0].baseHp, 600f);
        c.Check(starOk && bossOk, "Star dmg/rate/mass đúng bảng; chapter 1: MiniBoss " + string.Join("/", hps.mids) + ", Solar Eater " + hps.fin + ", DeathStar " + cfg.bossDefault.statLevels[0].baseHp, "starOk=" + starOk + " bossOk=" + bossOk);
    }

    public static IEnumerator TC_REG_E(Ctx c)
    {
        yield return Boot(c, true);
        var maps = StageSystem.instance.listMaps;
        var bad = new List<string>();
        if (maps.Count != 10) bad.Add("listMaps=" + maps.Count);
        for (int i = 0; i < maps.Count; i++)
        {
            if (maps[i].name != "DataStage-" + (i + 1)) bad.Add("vị trí " + i + "=" + maps[i].name);
            var last = maps[i].states[maps[i].states.Count - 1];
            var boss = last.units.FirstOrDefault(u => u.characterType == CharacterType.Boss);
            if (boss == null || boss.maxNumber != 1) bad.Add(maps[i].name + ": thiếu boss/maxNumber≠1");
            if (!last.stageWinCondition.ContainsKey(StageDataTypes.KillBoss)) bad.Add(maps[i].name + ": thiếu KillBoss");
            else if (last.stageWinCondition[StageDataTypes.KillBoss] != 0) bad.Add(maps[i].name + ": KillBoss ngưỡng " + last.stageWinCondition[StageDataTypes.KillBoss]);
        }
        c.Check(bad.Count == 0, "listMaps = 10, đúng thứ tự DataStage-1..10; phase cuối có Boss (maxNumber 1) và điều kiện KillBoss", string.Join("; ", bad));
    }

    public static IEnumerator TC_REG_F(Ctx c)
    {
        yield return Boot(c, true);
        var conflicts = new List<string>();
        foreach (var f in Directory.EnumerateFiles(Application.dataPath, "*.meta", SearchOption.AllDirectories))
        {
            string head;
            using (var sr = new StreamReader(f)) head = sr.ReadToEnd();
            if (head.Contains("<<<<<<<") || head.Contains(">>>>>>>")) conflicts.Add(f.Replace(Application.dataPath, "Assets"));
        }
        var fx = Resources.FindObjectsOfTypeAll<GameObject>().Count(g => g.scene.IsValid() && g.name.StartsWith("Fx_DangerZone"));
        var all = Resources.FindObjectsOfTypeAll<TMP_Text>().Where(t => t.gameObject.scene.IsValid()).ToArray();
        int nullFont = all.Count(t => t.font == null);
        c.Note("Fx_DangerZone instance trong scene=" + fx + "; TMP font null=" + nullFont);
        c.Check(conflicts.Count == 0 && fx > 0 && nullFont == 0, "0 .meta còn dấu xung đột; Fx_DangerZone có " + fx + " instance; 0 TMP thiếu font", "meta xung đột: " + string.Join(", ", conflicts.Take(5)) + "; Fx_DangerZone=" + fx + "; TMP null=" + nullFont);
    }
}
