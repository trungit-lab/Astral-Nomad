// TEMPORARY: bot level-run entry point (called through the NUnit gateway).
using System;
using System.Collections;
using System.IO;
using UnityEngine;

public static partial class Cases
{
    // level is 1-based. Progress is opened up to that level via the save file (documented in the report), nothing else is touched.
    public static IEnumerator RunPlay(int level, int attempt, float speed)
    {
        Kit.Hook();
        var ctx = new Ctx { Id = string.Format("PLAY-L{0:D2}-a{1}", level, attempt) };
        Directory.CreateDirectory(Path.Combine(Kit.OutRoot, "results"));
        Kit.DeleteSave(); Kit.ClearPrefs();
        var s = new SaveState(); SetProgress(s, level - 1); Kit.WriteSaveToDisk(s);
        RunResult res = null; Exception fail = null;
        yield return Co.Run(PlayLevel(ctx, level - 1, attempt, speed, r => res = r), e => fail = e);
        Time.timeScale = 1f;
        if (fail != null) Debug.LogError("[CT] play crashed: " + fail);
        Debug.Log("[CT] PLAY RESULT " + (res != null ? JsonUtility.ToJson(res) : "null"));
    }

    // "Kịch bản boss tách riêng – có can thiệp trạng thái": jump to the boss phase with the same call NextStage makes.
    public static IEnumerator RunBoss(int level)
    {
        Kit.Hook();
        var ctx = new Ctx { Id = string.Format("BOSS-L{0:D2}", level) };
        Directory.CreateDirectory(Path.Combine(Kit.OutRoot, "results"));
        Kit.DeleteSave(); Kit.ClearPrefs();
        var s = new SaveState(); SetProgress(s, level - 1); Kit.WriteSaveToDisk(s);
        RunResult res = null; Exception fail = null;
        yield return Co.Run(BossLevel(ctx, level), e => fail = e);
        Time.timeScale = 1f;
        if (fail != null) Debug.LogError("[CT] boss scenario crashed: " + fail);
    }

    static IEnumerator BossLevel(Ctx c, int level)
    {
        yield return Kit.LoadMain(false, null, true);
        Kit.Exceptions.Clear(); Kit.Errors.Clear();
        yield return Kit.StartLevel(c, level - 1);
        if (GM.gameCurrentState != GameState.InGame) { File.WriteAllText(Path.Combine(Kit.OutRoot, "results", "boss_L" + level.ToString("D2") + ".json"), "{\"outcome\":\"Không vào được trận\"}"); yield break; }
        yield return Co.WaitReal(1f);
        var ss = StageSystem.instance;
        ss.SetStageIndex(ss.stageData.states.Count - 1);
        var bot = NewBot(c, 3f, level, 0);
        bot.maxGameSeconds = 99999f;
        var q = new System.Collections.Generic.Queue<string>(); bot.shot = n => q.Enqueue(n);
        float rs = Time.realtimeSinceStartup;
        float bossMinPct = 100f, enrageAt = -1f; float bossBase = 0f; string bossName = "";
        while (bot.Tick(rs))
        {
            while (q.Count > 0) yield return Kit.Shot(c, "L" + level + "_" + q.Dequeue());
            var b = UnityEngine.Object.FindFirstObjectByType<BaseBoss>();
            if (b != null && b.Character != null)
            {
                bossName = b.name; bossBase = b.Character.stats.baseHp;
                float pct = 100f * b.Character.CurrentHp / Mathf.Max(1f, bossBase);
                bossMinPct = Mathf.Min(bossMinPct, pct);
                if (enrageAt < 0f && pct <= 50f) enrageAt = bot.res.gameSeconds;
            }
            if (Time.realtimeSinceStartup - rs > 300f) { bot.res.outcome = "Hết giờ thực 300 s"; break; }
            yield return null;
        }
        bot.End();
        yield return Co.WaitReal(1.5f);
        yield return Kit.Shot(c, "L" + level + "_end_" + bot.res.outcome.Replace(' ', '_'));
        bot.res.notes = "boss=" + bossName + " baseHp=" + bossBase + " bossHpMinPct=" + bossMinPct.ToString("F1") + " enrageAt=" + enrageAt.ToString("F1") + " survivedAfterBoss=" + (bot.res.bossAt >= 0 ? (bot.res.gameSeconds - bot.res.bossAt).ToString("F1") : "n/a") + " exceptions=" + Kit.Exceptions.Count;
        bot.res.exceptions = Kit.Exceptions.Count;
        File.WriteAllText(Path.Combine(Kit.OutRoot, "results", "boss_L" + level.ToString("D2") + ".json"), JsonUtility.ToJson(bot.res, true));
        Debug.Log("[CT] BOSS RESULT " + JsonUtility.ToJson(bot.res));
    }
}
