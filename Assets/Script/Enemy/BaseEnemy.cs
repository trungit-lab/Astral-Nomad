using System.Collections;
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
        if (_initCoroutine == null) _initCoroutine = StartCoroutine(Init());
        Debug.Log(_character.currentHp);
    }

    private void OnDisable()
    {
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
        _character.velocity = dir * _character.stats.moveSpeed;

    }

    protected abstract IEnumerator BehaviorAttacking();
}