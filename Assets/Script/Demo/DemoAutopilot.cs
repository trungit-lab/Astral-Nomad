using System;
using System.Collections.Generic;
using System.Reflection;
using Solar;
using UnityEngine;
using UnityEngine.UI;

// Plays level 1 on its own for the recorded defense demo.
// It does nothing unless the game is started with the -astralDemo command-line argument.
public class DemoAutopilot : MonoBehaviour
{
    public const string Arg = "-astralDemo";
    public const string TutorialStepKey = "__CurrentTutorialStep";

    public static bool Active { get; private set; }
    public static Vector2 Direction { get; private set; }

    private static readonly FieldInfo SelectBtnField =
        typeof(UpgradeStatUI).GetField("_selectBtn", BindingFlags.Instance | BindingFlags.NonPublic);

    private Vector2 _dir;
    private Vector2 _goal;
    private float _retarget;
    private float _cardTimer;
    private float _consumeCooldown = 8f;
    private readonly List<BaseEnemy> _enemies = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
        Active = Array.IndexOf(Environment.GetCommandLineArgs(), Arg) >= 0;
        if (!Active)
            return;

        // Start straight into level 1 of the first galaxy and skip the tutorial.
        GameData.InGame = true;
        GameData.selectedLvIndex = 0;
        GameData.selectedMapIndex = 0;
        PlayerPrefs.SetInt(TutorialStepKey, -1);

        var go = new GameObject(nameof(DemoAutopilot));
        DontDestroyOnLoad(go);
        go.AddComponent<DemoAutopilot>();
    }

    private static Player PlayerRef => GameManager.instance ? GameManager.instance.Player : null;

    private void Update()
    {
        HandleLevelUp();

        var player = PlayerRef;
        if (player == null || !player.gameObject.activeInHierarchy || player.isDead)
        {
            Direction = Vector2.zero;
            return;
        }

        // Consume a satellite the way a player would: to heal when HP is low,
        // or to feed mass toward the next evolution once the orbit is full.
        _consumeCooldown -= Time.deltaTime;
        int count = player.listSatellites.Count;
        bool lowHp = player.maxHp > 0f && player.CurrentHp < player.maxHp * 0.55f;
        bool fullOrbit = count >= Mathf.Max(2, player.TotalUnit);
        // Always keep at least one satellite so there is something to fight with.
        if (_consumeCooldown <= 0f && count >= 2 && (lowHp || fullOrbit))
        {
            _consumeCooldown = lowHp ? 6f : 15f;
            player.AbsorbCharacterMin();
        }

        Vector2 pos = player.transform.position;
        _retarget -= Time.deltaTime;
        if (_retarget <= 0f)
        {
            _retarget = 0.25f;
            _goal = PickGoal(player, pos);
        }

        Vector2 desired = _goal - pos;
        desired = desired.sqrMagnitude > 0.36f ? desired.normalized : Vector2.zero;
        desired += Avoid(player, pos);
        if (desired.sqrMagnitude > 1f)
            desired.Normalize();

        // Smooth the stick so the movement looks like a person steering.
        _dir = Vector2.Lerp(_dir, desired, 1f - Mathf.Exp(-5f * Time.deltaTime));
        Direction = _dir;
    }

    private Vector2 PickGoal(Player player, Vector2 pos)
    {
        CollectEnemies();
        int satellites = player.listSatellites.Count;

        // With a few satellites, circle the nearest enemy so the satellites shoot it.
        var boss = FindFirstObjectByType<BaseBoss>();
        if (boss != null && boss.isActiveAndEnabled)
        {
            float a = Time.time * 0.6f;
            return (Vector2)boss.transform.position + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 11f;
        }

        var enemy = Nearest(_enemies, pos, 35f);
        if (enemy != null && satellites >= 2)
        {
            float angle = Time.time * 0.9f;
            return (Vector2)enemy.transform.position + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 8f;
        }

        // Otherwise grab a free planet to make it a satellite.
        if (satellites < player.TotalUnit)
        {
            var planet = NearestFreePlanet(player, pos, 45f);
            if (planet != null)
                return planet.transform.position;
        }

        // Then collect stardust.
        var dust = NearestStardust(pos, 30f);
        if (dust != null)
            return dust.transform.position;

        // Wander in a loose circle that stays near the middle of the map.
        float t = Time.time * 0.35f;
        Vector2 wander = new Vector2(Mathf.Cos(t), Mathf.Sin(t)) * 12f;
        return pos.magnitude > 30f ? Vector2.zero : pos + wander;
    }

    private Vector2 Avoid(Player player, Vector2 pos)
    {
        Vector2 push = Vector2.zero;
        float danger = player.listSatellites.Count >= 2 ? 4f : 7f;
        foreach (var e in _enemies)
        {
            Vector2 away = pos - (Vector2)e.transform.position;
            float d = away.magnitude;
            if (d > 0.01f && d < danger)
                push += away / d * ((danger - d) / danger) * 1.6f;
        }
        var boss = FindFirstObjectByType<BaseBoss>();
        if (boss != null && boss.isActiveAndEnabled)
        {
            Vector2 away = pos - (Vector2)boss.transform.position;
            float d = away.magnitude;
            if (d > 0.01f && d < 8f)
                push += away / d * ((8f - d) / 8f) * 2.5f;
        }
        return push;
    }

    private void CollectEnemies()
    {
        _enemies.Clear();
        foreach (var e in FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None))
            if (e.isActiveAndEnabled)
                _enemies.Add(e);
    }

    private static T Nearest<T>(List<T> list, Vector2 pos, float maxDist) where T : Component
    {
        T best = null;
        float bestSq = maxDist * maxDist;
        foreach (var c in list)
        {
            float sq = ((Vector2)c.transform.position - pos).sqrMagnitude;
            if (sq < bestSq) { bestSq = sq; best = c; }
        }
        return best;
    }

    private static Character NearestFreePlanet(Player player, Vector2 pos, float maxDist)
    {
        Character best = null;
        float bestSq = maxDist * maxDist;
        foreach (var c in FindObjectsByType<Character>(FindObjectsSortMode.None))
        {
            if (c == player || !c.isActiveAndEnabled || c.isDead || c.isCapture || c.isCapturing
                || c.host != null || c.stats == null || !c.stats.canBeAbsorbed
                || !c.CompareTag(Tags.Planet) || player.listSatellites.Contains(c))
                continue;
            float sq = ((Vector2)c.transform.position - pos).sqrMagnitude;
            if (sq < bestSq) { bestSq = sq; best = c; }
        }
        return best;
    }

    private static GameObject NearestStardust(Vector2 pos, float maxDist)
    {
        var spawner = StardushSpawner.ins;
        if (spawner == null)
            return null;
        GameObject best = null;
        float bestSq = maxDist * maxDist;
        foreach (var g in spawner.CreatedMasses)
        {
            if (g == null || !g.activeInHierarchy)
                continue;
            float sq = ((Vector2)g.transform.position - pos).sqrMagnitude;
            if (sq < bestSq) { bestSq = sq; best = g; }
        }
        return best;
    }

    // When the card panel opens, wait a moment so viewers can read it, then pick the first card.
    private void HandleLevelUp()
    {
        if (SelectBtnField == null)
            return;
        Button pick = null;
        foreach (var card in FindObjectsByType<UpgradeStatUI>(FindObjectsSortMode.None))
        {
            if (!card.isActiveAndEnabled)
                continue;
            var btn = SelectBtnField.GetValue(card) as Button;
            if (btn != null && btn.isActiveAndEnabled)
            {
                pick = btn;
                break;
            }
        }

        if (pick == null)
        {
            _cardTimer = 0f;
            return;
        }

        _cardTimer += Time.unscaledDeltaTime;
        if ((pick.interactable && _cardTimer > 1.6f) || _cardTimer > 4f)
        {
            _cardTimer = -100f; // one click per panel
            pick.onClick.Invoke();
        }
    }
}
