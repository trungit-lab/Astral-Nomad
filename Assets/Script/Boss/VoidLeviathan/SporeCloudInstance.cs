using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SporeCloudInstance : MonoBehaviour
{
    [System.Serializable]
    public struct Config
    {
        public float startRadius;
        public float targetRadius;
        public float rampDuration;
        public float persistDuration;
        public float damagePerSecond;
        public float tickInterval;
        public System.Action onDestroyed;
    }

    [Header("Children")]
    [SerializeField] private CircleCollider2D triggerCollider;     // child collider (isTrigger)
    [SerializeField] private ParticleSystem cloudParticles;        // child particles

    private readonly HashSet<Character> _victims = new HashSet<Character>();
    private float _tickTimer;
    private bool _active;
    private Config _cfg;

    private void Awake()
    {
        if (triggerCollider == null) triggerCollider = GetComponentInChildren<CircleCollider2D>();
        if (cloudParticles == null) cloudParticles = GetComponentInChildren<ParticleSystem>();

        if (triggerCollider != null)
        {
            triggerCollider.isTrigger = true;
            triggerCollider.radius = 0f;
        }

        if (cloudParticles != null)
        {
            cloudParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    public void Initialize(Config cfg)
    {
        _cfg = cfg;
        StartCoroutine(RunLifecycle());
    }

    private IEnumerator RunLifecycle()
    {
        _active = true;
        _victims.Clear();
        _tickTimer = 0f;

        // Play visuals (do not scale transform)
        if (cloudParticles != null)
        {
            var main = cloudParticles.main;
            main.duration = _cfg.rampDuration + _cfg.persistDuration;
            cloudParticles.Play(true);
        }

        // Ramp collider radius from start to target
        float t = 0f;
        SetRadius(0f);
        while (t < _cfg.rampDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / _cfg.rampDuration);
            float radius = Mathf.Lerp(_cfg.startRadius, _cfg.targetRadius, EaseOutCubic(k));
            SetRadius(radius);
            yield return null;
        }

        // Persist
        float persistT = 0f;
        while (persistT < _cfg.persistDuration)
        {
            persistT += Time.deltaTime;
            yield return null;
        }

        // Cleanup
        _active = false;
        SetRadius(0f);
        // if (cloudParticles != null)
        // {
        //     cloudParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        // }
        _victims.Clear();

        _cfg.onDestroyed?.Invoke();
        Destroy(gameObject);
    }

    private void SetRadius(float radius)
    {
        if (triggerCollider != null)
        {
            triggerCollider.radius = radius;
        }
    }

    private static float EaseOutCubic(float x)
    {
        return 1f - Mathf.Pow(1f - x, 3f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!_active) return;
        var target = other.GetComponent<Character>();
        if (target != null) _victims.Add(target);
        Vector2 hitPos = other.ClosestPoint(transform.position);
        VfxManager.instance.CrashVfx(hitPos,Quaternion.identity);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!_active) return;
        var target = other.GetComponent<Character>();
        if (target != null) _victims.Remove(target);
    }

    private void Update()
    {
        if (!_active || _victims.Count == 0) return;

        _tickTimer += Time.deltaTime;
        if (_tickTimer < _cfg.tickInterval) return;
        _tickTimer = 0f;

        float damagePerTick = _cfg.damagePerSecond * _cfg.tickInterval;
        foreach (var v in _victims)
        {
            if (v != null && !v.isDead && v is Player)
            {
                v.TakeDamage(damagePerTick);
                VfxManager.instance.CrashVfx(v.transform.position,Quaternion.identity);
            }
        }
    }
}
