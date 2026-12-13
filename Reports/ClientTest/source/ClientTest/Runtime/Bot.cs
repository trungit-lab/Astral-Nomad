// TEMPORARY bot for the client test. Plays through the joystick (pointer events) and UI buttons only: no god mode, no cheats, no stat edits, no teleport.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Solar;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[Serializable]
public class RunResult
{
    public int level;
    public int attempt;
    public string speed;
    public string outcome;          // Thắng / Thua / Hết giờ (12 phút) / Treo
    public float gameSeconds;
    public float realSeconds;
    public float bossAt = -1f;
    public float bossFightSeconds = -1f;
    public int maxStarLevel;
    public float minHpPct = 100f;
    public int kills;
    public int stardust;
    public int levelUps;
    public int maxSatellites;
    public float avgFrameMs;
    public float worstFrameMs;
    public int framesOver100ms;
    public int exceptions;
    public string bossName;
    public string notes = "";
    public List<string> sfxSeen = new List<string>();
    public string bossMusic = "";
    public int dangerZoneFrames;
    public int laserFrames;
    public int bossAbilityStarts;
    public float cutsceneMaxOrtho;
    public bool bossWarningSeen;
    public bool arenaSeen;
    public int consumePresses;
    public string damageBy = "";      // total damage taken per nearest source
    public string aliveSnaps = "";    // enemies alive every 10 game seconds
}

public class BotRun
{
    public Player player;
    public Joystick joy;
    public RunResult res;
    public float speedOverride;               // 0 = leave timeScale to the game
    public float maxGameSeconds = 720f;
    public Action<string> shot;               // screenshot hook
    public float consumeBelowHpPct = 55f;     // v2: press the real Consume button (heals by absorbing a satellite) when HP is low
    public bool autoConsume;                  // press the consume button now and then (tutorial)
    public bool stopOnBoss;

    // internal
    Vector2 wander = Vector2.right;
    float nextWander;
    float circleSign = 1f;
    bool pointerDown;
    FieldInfo bgField = typeof(Joystick).GetField("background", BindingFlags.NonPublic | BindingFlags.Instance);
    readonly Collider2D[] hits = new Collider2D[96];
    Character[] chars = new Character[0];
    float nextScan;
    readonly Dictionary<int, Character> tracked = new Dictionary<int, Character>();
    BaseBoss boss;
    FieldInfo bossState = typeof(BaseBoss).GetField("_state", BindingFlags.NonPublic | BindingFlags.Instance);
    int lastBossState = -1;
    float lastShot;
    HashSet<string> sfx = new HashSet<string>();
    FieldInfo voicesField = typeof(AudioManager).GetField("sfxVoices", BindingFlags.NonPublic | BindingFlags.Instance);
    Type lasType = Type.GetType("SolarLaserBullet, Assembly-CSharp");
    float frameSum; int frameCount;
    bool shotBoss, shotMid;
    int lastLevel = -1;

    public void Begin()
    {
        player = GameManager.instance.Player;
        joy = player.joystick;
        circleSign = UnityEngine.Random.value > 0.5f ? 1f : -1f;
    }

    void Drive(Vector2 dir)
    {
        if (joy == null || !joy.gameObject.activeInHierarchy) { pointerDown = false; return; }
        var bg = bgField.GetValue(joy) as RectTransform;
        var canvas = joy.GetComponentInParent<Canvas>();
        Camera cam = canvas.renderMode == RenderMode.ScreenSpaceCamera ? canvas.worldCamera : null;
        Vector2 center = RectTransformUtility.WorldToScreenPoint(cam, bg.position);
        Vector2 radius = bg.sizeDelta / 2f * canvas.scaleFactor;
        var ped = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
        if (dir.sqrMagnitude < 0.0025f)
        {
            if (pointerDown) { ped.position = center; joy.OnPointerUp(ped); pointerDown = false; }
            return;
        }
        dir = Vector2.ClampMagnitude(dir, 1f);
        ped.position = center + new Vector2(dir.x * radius.x, dir.y * radius.y);
        if (!pointerDown) { joy.OnPointerDown(ped); pointerDown = true; }
        else joy.OnDrag(ped);
    }

    void Scan()
    {
        chars = UnityEngine.Object.FindObjectsByType<Character>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        var seen = new HashSet<int>();
        foreach (var ch in chars)
        {
            if (ch == player || !IsEnemy(ch)) continue;
            int id = ch.GetInstanceID();
            seen.Add(id);
            tracked[id] = ch;
        }
        foreach (var id in tracked.Keys.ToList())
        {
            if (seen.Contains(id)) continue;
            var ch = tracked[id];
            if (ch != null && ch.isDead && ch.characterType != CharacterType.Boss) res.kills++;
            tracked.Remove(id);
        }
        boss = UnityEngine.Object.FindFirstObjectByType<BaseBoss>();
        dangerNow = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Any(t => t.name.StartsWith("Fx_DangerZone"));
    }
    bool dangerNow;
    readonly Dictionary<string, float> dmgBy = new Dictionary<string, float>();
    readonly List<string> snaps = new List<string>();
    float lastHpVal = -1f; int nextSnap = 10;

    void Attribute(Vector2 p, int n)
    {
        float hp = player.CurrentHp;
        if (lastHpVal >= 0f && hp < lastHpVal - 0.01f)
        {
            float loss = lastHpVal - hp; string src = "unknown"; float best = 6f;
            foreach (var ch in chars)
            {
                if (ch == null || ch == player || !ch.gameObject.activeInHierarchy || ch.isDead || !IsEnemy(ch)) continue;
                float d = Vector2.Distance(p, ch.tf.position);
                if (d < best) { best = d; src = "contact:" + ch.characterType; }
            }
            for (int i = 0; i < n; i++)
            {
                var col = hits[i]; if (col == null) continue;
                string nm = null;
                var bl = col.GetComponent<Bullet>();
                if (bl != null && bl.characterOwner != null && !bl.characterOwner.isPlayer) nm = "bullet-of:" + bl.characterOwner.characterType;
                else if (col.GetComponent<BulletEnemy>() != null) nm = "bullet:enemy";
                else if (col.GetComponent<UbhBullet>() != null) nm = "bullet:boss";
                else if (lasType != null && col.GetComponent(lasType) != null) nm = "laser";
                if (nm == null) continue;
                float d = Vector2.Distance(p, col.transform.position) - 0.8f;
                if (d < best) { best = d; src = nm; }
            }
            if (src == "unknown")
            {
                int drain = 0;
                foreach (var sat in player.listSatellites) if (sat != null && sat.isActiveAndEnabled && !sat.isDead) drain += Mathf.Max(1, sat.LevelStatIndex + 1);
                if (drain > 0 && Mathf.Abs(loss - drain) < 0.01f) src = "drain:satellites";
            }
            if (src == "unknown")
            {
                var near = new Collider2D[24]; int m = Physics2D.OverlapCircleNonAlloc(p, 3.5f, near); float bd = 99f;
                for (int i = 0; i < m; i++)
                {
                    var col = near[i]; if (col == null || col.transform.IsChildOf(player.transform) || col.transform == player.transform) continue;
                    float d = Vector2.Distance(p, col.transform.position);
                    if (d < bd) { bd = d; src = "near:" + col.gameObject.name.Replace("(Clone)", "") + "/" + LayerMask.LayerToName(col.gameObject.layer);
                    if (col.gameObject.name == "DestroyAlienFar") src = "unattributed:scene-zone"; }
                }
            }
            dmgBy[src] = (dmgBy.TryGetValue(src, out var o) ? o : 0f) + loss;
        }
        lastHpVal = hp;
        if (StageSystem.instance.gameTimer >= nextSnap)
        {
            var cnt = new Dictionary<CharacterType, int>();
            foreach (var kv in tracked) if (kv.Value != null && !kv.Value.isDead) cnt[kv.Value.characterType] = (cnt.TryGetValue(kv.Value.characterType, out var c0) ? c0 : 0) + 1;
            snaps.Add("t" + nextSnap + ":" + string.Join(",", cnt.Select(k => k.Key + "=" + k.Value)));
            nextSnap += 10;
        }
    }

    static bool IsEnemy(Character c)
    {
        switch (c.characterType)
        {
            case CharacterType.EnemyChaser: case CharacterType.EnemyShooter: case CharacterType.EnemyDeployer:
            case CharacterType.Spaceship: case CharacterType.Boss: case CharacterType.Enemy1:
                return true;
        }
        return false;
    }

    // Returns false when the run is over.
    public bool Tick(float realStart)
    {
        var gm = GameManager.instance;
        float dtUnscaled = Time.unscaledDeltaTime;
        if (dtUnscaled > 0f && dtUnscaled < 5f)
        {
            frameSum += dtUnscaled; frameCount++;
            float ms = dtUnscaled * 1000f;
            if (ms > res.worstFrameMs) res.worstFrameMs = ms;
            if (ms > 100f) res.framesOver100ms++;
        }

        var st = gm.gameCurrentState;
        float timer = StageSystem.instance.gameTimer;
        if (timer > res.gameSeconds || res.outcome == null) res.gameSeconds = Mathf.Max(res.gameSeconds, timer);
        res.realSeconds = Time.realtimeSinceStartup - realStart;
        res.exceptions = Kit.Exceptions.Count;

        // audio snapshot
        try
        {
            var am = AudioManager.instance;
            if (am != null)
            {
                var voices = voicesField.GetValue(am) as List<AudioSource>;
                if (voices != null) foreach (var v in voices) if (v != null && v.isPlaying && v.clip != null) sfx.Add(v.clip.name);
                if (boss != null && am.musicSource.clip != null && res.bossMusic.Length == 0) res.bossMusic = am.musicSource.clip.name;
            }
        }
        catch { }

        if (st == GameState.Win) { res.outcome = "Thắng"; return false; }
        if (st == GameState.GameOver || (player != null && player.isDead && st != GameState.Pause)) { res.outcome = "Thua"; return false; }
        if (timer >= maxGameSeconds) { res.outcome = "Hết giờ (12 phút game)"; return false; }
        if (res.realSeconds > maxGameSeconds / Mathf.Max(1f, speedOverride > 0 ? speedOverride : 1f) + 120f) { res.outcome = "Hết giờ thực"; return false; }

        // time-scale control (levels other than the real-speed one)
        if (speedOverride > 0f && Time.timeScale > 0f && !Mathf.Approximately(Time.timeScale, speedOverride) && st == GameState.InGame)
            Time.timeScale = speedOverride;

        // level-up panel: choose the first interactable card through the UI
        var lvl = HUDSystem.Instance.GetActivePanel<PanelLevelUp>();
        if (lvl != null && lvl.gameObject.activeInHierarchy)
        {
            foreach (var card in lvl.GetComponentsInChildren<UpgradeStatUI>(false))
            {
                var b = card.GetComponentInChildren<Button>();
                if (b != null && b.IsInteractable()) { if (Kit.Click(b)) res.levelUps++; break; }
            }
            Drive(Vector2.zero);
            return true;
        }

        if (player == null || !player.gameObject.activeInHierarchy) return true;

        res.maxStarLevel = Mathf.Max(res.maxStarLevel, player.LevelStatIndex + 1);
        res.minHpPct = Mathf.Min(res.minHpPct, player.MaxHp > 0 ? 100f * player.CurrentHp / player.MaxHp : 100f);
        res.maxSatellites = Mathf.Max(res.maxSatellites, player.listSatellites.Count);

        if (Time.unscaledTime >= nextScan) { Scan(); nextScan = Time.unscaledTime + 0.1f; }

        if (boss != null && boss.isActiveAndEnabled)
        {
            if (res.bossAt < 0f) { res.bossAt = timer; res.bossName = boss.name; if (stopOnBoss) { res.outcome = "Boss xuất hiện"; return false; } }
            int s = (int)bossState.GetValue(boss);
            if (s != lastBossState) { if (s == (int)BossStates.DoAbility) res.bossAbilityStarts++; lastBossState = s; }
            if (lasType != null && UnityEngine.Object.FindFirstObjectByType(lasType) != null) res.laserFrames++;
            if (!shotBoss && timer - res.bossAt > 1f) { shotBoss = true; shot?.Invoke("boss_cutscene"); }
            if (!shotMid && timer - res.bossAt > 25f) { shotMid = true; shot?.Invoke("boss_fight"); }
            var cam = Camera.main; if (cam != null) res.cutsceneMaxOrtho = Mathf.Max(res.cutsceneMaxOrtho, cam.orthographicSize);
            var ip = HUDSystem.Instance.GetActivePanel<InGamePanel>();
            if (ip != null)
            {
                var bw = R.Get<GameObject>(ip, "bossWarning");
                if (bw != null && bw.activeInHierarchy) res.bossWarningSeen = true;
            }
            if (R.Get<GameObject>(StageSystem.instance, "currentArena") != null) res.arenaSeen = true;
        }
        if (dangerNow) res.dangerZoneFrames++;

        Vector2 p = player.tf.position;
        Vector2 force = Vector2.zero;
        float speed = Mathf.Max(player.maxSpeed, 0.1f);

        // repel from enemies and bullets
        foreach (var ch in chars)
        {
            if (ch == null || ch == player || !ch.gameObject.activeInHierarchy || ch.isDead) continue;
            if (!IsEnemy(ch)) continue;
            Vector2 d = p - (Vector2)ch.tf.position;
            float dist = d.magnitude;
            if (ch.characterType == CharacterType.Boss) continue; // handled below
            float danger = ch.characterType == CharacterType.EnemyShooter ? 11f : 8f;
            if (dist < danger && dist > 0.01f)
                force += d / dist * Mathf.Pow(1f - dist / danger, 1.5f) * 2.5f;
        }
        int n = Physics2D.OverlapCircleNonAlloc(p, 7f, hits);
        for (int i = 0; i < n; i++)
        {
            var col = hits[i];
            if (col == null) continue;
            var b = col.GetComponent<BulletEnemy>();
            bool isBoss = false;
            var bossBullet = col.GetComponent<UbhBullet>();
            if (b == null && bossBullet == null && !(lasType != null && col.GetComponent(lasType) != null)) continue;
            Vector2 d = p - (Vector2)col.transform.position;
            float dist = d.magnitude;
            if (dist > 0.01f) force += d / dist * Mathf.Pow(1f - dist / 7f, 1.2f) * 3.5f;
            if (isBoss) { }
        }

        Attribute(p, n);
        if (boss != null && boss.isActiveAndEnabled)
        {
            Vector2 bp = boss.transform.position;
            Vector2 d = bp - p;
            float dist = d.magnitude;
            float want = Mathf.Max(3f, (player.stats != null ? player.stats.bulletRange : 5f) * 0.75f);
            Vector2 dn = d / Mathf.Max(dist, 0.01f);
            force += dn * Mathf.Clamp((dist - want) * 0.4f, -2f, 2f);
            force += new Vector2(-dn.y, dn.x) * circleSign * 0.9f;
            if (UnityEngine.Random.value < 0.002f) circleSign = -circleSign;
        }
        else
        {
            // go for the nearest stardust
            var sd = StardushSpawner.ins != null ? StardushSpawner.ins.CreatedMasses : null;
            float best = 30f; Vector2 tgt = Vector2.zero; bool have = false;
            if (sd != null)
                for (int i = 0; i < sd.Count; i++)
                {
                    var o = sd[i];
                    if (o == null || !o.activeInHierarchy) continue;
                    float dd = Vector2.Distance(p, o.transform.position);
                    if (dd < best) { best = dd; tgt = o.transform.position; have = true; }
                }
            if (have) force += (tgt - p).normalized * 1.1f;
            else
            {
                if (Time.unscaledTime > nextWander) { wander = UnityEngine.Random.insideUnitCircle.normalized; nextWander = Time.unscaledTime + 2f; }
                force += wander * 0.5f;
            }
        }

        if (consumeBelowHpPct > 0f && player.MaxHp > 0f && 100f * player.CurrentHp / player.MaxHp < consumeBelowHpPct && player.listSatellites.Count > 0
            && Time.unscaledTime - lastShot > 1.2f && player.TapBt != null && player.TapBt.gameObject.activeInHierarchy)
        { if (Kit.Click(player.TapBt)) res.consumePresses++; lastShot = Time.unscaledTime; }
        if (autoConsume && Time.unscaledTime - lastShot > 1.5f && player.TapBt != null && player.TapBt.gameObject.activeInHierarchy)
        { Kit.Click(player.TapBt); lastShot = Time.unscaledTime; }

        Drive(force.sqrMagnitude < 0.0001f ? Vector2.zero : force.normalized * Mathf.Min(1f, force.magnitude + 0.3f));
        if (frameCount > 0) res.avgFrameMs = frameSum / frameCount * 1000f;
        res.sfxSeen = sfx.ToList();
        return true;
    }

    public void End()
    {
        Drive(Vector2.zero);
        if (frameCount > 0) res.avgFrameMs = frameSum / frameCount * 1000f;
        res.sfxSeen = sfx.ToList();
        res.damageBy = string.Join(", ", dmgBy.OrderByDescending(k => k.Value).Select(k => k.Key + "=" + k.Value.ToString("F0")));
        res.aliveSnaps = string.Join(" | ", snaps);
        if (res.bossAt >= 0f && res.outcome == "Thắng") res.bossFightSeconds = res.gameSeconds - res.bossAt;
        res.stardust = StageSystem.instance.currentStageData.TryGetValue(StageDataTypes.CollectStardust, out var v) ? (int)v : res.stardust;
    }
}
