using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NQTrung;

public enum EnemyState
{
    Moving,
    Attacking
}

[RequireComponent(typeof(Character))]
public abstract class BaseEnemy : MonoBehaviour
{
    [Header("Base Settings")]
    [SerializeField] protected float _attackRange = 60f;
    [SerializeField] protected float _attackCooldown = 1f;

    [Header("Separation")]
    [SerializeField] private bool _participateInSeparation;

    private const float NeighborRefreshInterval = 0.1f;
    private const float SeparationPadding = 0.5f;
    private const float NeighborSearchPadding = 0.75f;
    private const float SeparationStrength = 1.5f;
    private const float DirectionEpsilonSquared = 0.000001f;

    private static readonly List<BaseEnemy> ActiveEnemies = new();
    private static Vector2[] _snapCenters = new Vector2[64];
    private static float[] _snapRadii = new float[64];
    private static bool[] _snapValid = new bool[64];
    private static int _snapFrame = -1;
    private int _activeIndex = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        ActiveEnemies.Clear();
        _snapFrame = -1;
    }
    private readonly List<BaseEnemy> _separationNeighbors = new();
    private float _nextNeighborRefresh;

    [Header("Debug")]
    [SerializeField] protected EnemyState _state = EnemyState.Moving;

    protected Character _character;
    protected Player _player;
    protected IBossAbility _ability;

    private Coroutine _initCoroutine = null;

    protected virtual void Awake()
    {
        _character = GetComponent<Character>();
        _ability = GetComponent<IBossAbility>();
        _player = GameManager.instance.Player;
    }

    private void OnEnable()
    {
        if (_participateInSeparation && _activeIndex < 0)
        {
            _activeIndex = ActiveEnemies.Count;
            ActiveEnemies.Add(this);
            _snapFrame = -1;
        }
        _nextNeighborRefresh = Time.time + (GetInstanceID() & 15) * (NeighborRefreshInterval / 16f);
        if (_initCoroutine == null) _initCoroutine = StartCoroutine(Init());
    }

    private void OnDisable()
    {
        if (_activeIndex >= 0)
        {
            int last = ActiveEnemies.Count - 1;
            var moved = ActiveEnemies[last];
            ActiveEnemies[_activeIndex] = moved;
            moved._activeIndex = _activeIndex;
            ActiveEnemies.RemoveAt(last);
            _activeIndex = -1;
            _snapFrame = -1;
        }
        _separationNeighbors.Clear();
        if (_initCoroutine != null) StopCoroutine(_initCoroutine);
        _initCoroutine = null;
    }

    protected void Start()
    {
        if (_initCoroutine == null) _initCoroutine = StartCoroutine(Init());
    }
    private IEnumerator Init()
    {
        InitializeEnemy();
        
        while (_player && !_player.isDead)
        {
            yield return null;

            // --- CHECK STATE ---
            float dist = Vector2.Distance(transform.position, _player.tf.position);

            if (dist <= _attackRange - 5)
            {
                _state = EnemyState.Attacking;
                // Debug.Log("on Attack enemy ");
                _character.canRotate = false;
            }
            else
            {
                _state = EnemyState.Moving;
                // Debug.Log("on Moving enemy ");
                _character.canRotate = true;
            }

            // --- EXECUTE ---
            if (_state == EnemyState.Moving)
            {
                BehaviorMoving();
            }
            else if (_state == EnemyState.Attacking)
            {
                yield return BehaviorAttacking();
            }
        }

        StopMoving();
    }

    protected virtual void InitializeEnemy()
    {
        _character.isDead = false;
        _character.velocity = Vector2.zero;
        _character.currentHp = _character.maxHp;
    }

    protected void StopMoving()
    {
        _character.velocity = Vector2.zero;
    }

    // Logic di chuyển cơ bản 
    protected virtual void BehaviorMoving()
    {
        if (!_player) return;

        Vector2 dir = (_player.tf.position - _character.tf.position).normalized;
        _character.velocity = ApplySeparation(dir * _character.stats.moveSpeed);

    }

    protected Vector2 ApplySeparation(Vector2 desiredVelocity)
    {
        if (!TryGetSeparationBody(out var center, out var radius))
            return desiredVelocity;

        if (Time.time >= _nextNeighborRefresh)
        {
            _nextNeighborRefresh = Time.time + NeighborRefreshInterval;
            RefreshSeparationNeighbors(center, radius);
        }

        Vector2 separation = Vector2.zero;
        Vector2 deepestOverlap = Vector2.zero;
        float maxOverlap = 0f;
        foreach (var neighbor in _separationNeighbors)
        {
            // A cached neighbour may have been destroyed since the last refresh.
            if (!neighbor || !TryGetSnapshot(neighbor, out var neighborCenter, out var neighborRadius))
                continue;

            Vector2 offset = center - neighborCenter;
            float safeDistance = radius + neighborRadius + SeparationPadding;
            float distanceSquared = offset.sqrMagnitude;
            if (distanceSquared >= safeDistance * safeDistance)
                continue;

            float distance = Mathf.Sqrt(distanceSquared);
            // Coincident bodies must choose opposite directions.
            Vector2 direction = distanceSquared > DirectionEpsilonSquared
                ? offset / distance
                : (GetInstanceID() < neighbor.GetInstanceID() ? Vector2.left : Vector2.right);
            Vector2 push = direction * (1f - distance / safeDistance);
            separation += push;

            float overlap = radius + neighborRadius - distance;
            if (overlap > maxOverlap)
            {
                maxOverlap = overlap;
                deepestOverlap = push;
            }
        }

        if (separation.sqrMagnitude <= DirectionEpsilonSquared)
            separation = deepestOverlap;

        if (separation == Vector2.zero)
            return desiredVelocity;

        float maxSpeed = Mathf.Max(desiredVelocity.magnitude, 1f);
        Vector2 correction = Vector2.ClampMagnitude(separation, 1f) * (maxSpeed * SeparationStrength);
        return Vector2.ClampMagnitude(desiredVelocity + correction, maxSpeed);
    }

    private void RefreshSeparationNeighbors(Vector2 center, float radius)
    {
        _separationNeighbors.Clear();
        foreach (var enemy in ActiveEnemies)
        {
            if (!enemy || enemy == this || !TryGetSnapshot(enemy, out var neighborCenter, out var neighborRadius))
                continue;

            float searchDistance = radius + neighborRadius + SeparationPadding + NeighborSearchPadding;
            if ((center - neighborCenter).sqrMagnitude <= searchDistance * searchDistance)
                _separationNeighbors.Add(enemy);
        }
    }

    // Snapshot every active enemy's body once per frame so the pair loops avoid collider.bounds calls.
    private static bool TryGetSnapshot(BaseEnemy enemy, out Vector2 center, out float radius)
    {
        int count = ActiveEnemies.Count;
        if (_snapFrame != Time.frameCount)
        {
            _snapFrame = Time.frameCount;
            if (_snapCenters.Length < count)
            {
                int size = Mathf.Max(count, _snapCenters.Length * 2);
                _snapCenters = new Vector2[size];
                _snapRadii = new float[size];
                _snapValid = new bool[size];
            }
            for (int i = 0; i < count; i++)
                _snapValid[i] = ActiveEnemies[i] && ActiveEnemies[i].TryGetSeparationBody(out _snapCenters[i], out _snapRadii[i]);
        }

        int index = enemy._activeIndex;
        if (index < 0 || index >= count || !_snapValid[index])
        {
            center = Vector2.zero;
            radius = 0f;
            return false;
        }
        center = _snapCenters[index];
        radius = _snapRadii[index];
        return true;
    }

    private bool TryGetSeparationBody(out Vector2 center, out float radius)
    {
        center = Vector2.zero;
        radius = 0f;
        if (!_participateInSeparation || !isActiveAndEnabled || !_character || _character.isDead)
            return false;

        var collider = _character.circleCollider2D;
        if (!collider || !collider.isActiveAndEnabled)
            return false;

        Bounds bounds = collider.bounds;
        center = bounds.center;
        radius = Mathf.Max(bounds.extents.x, bounds.extents.y);
        return radius > 0f;
    }

    protected abstract IEnumerator BehaviorAttacking();
}