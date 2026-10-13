using System.Collections;
using UnityEngine;
using Skybull;
using DG.Tweening;

public class RogueGravityAbility : MonoBehaviour, IBossAbility
{
    [Header("Gravity Well Settings")]
    [SerializeField] private GameObject gravityVfxPrefab;
    [SerializeField] private float duration = 5f;
    [SerializeField] private float pullForce = 10f; 
    [SerializeField] private CircleCollider2D _rangeCollider;
    private float scaleDefault = 1.5f;
    
    private Character _owner;
    private Player _player;
    private RogueGravityBoss _rogueGravityBoss;
    private bool _isActive = false;
    private bool _isPlayerInside = false;
    private Character _playerCharacter;

    void Awake()
    {
        if (gravityVfxPrefab != null)
        {
            gravityVfxPrefab.transform.localScale = Vector3.zero;
        }
    }

    public void InitSpawner(Character owner)
    {
        _owner = owner;
        _rogueGravityBoss = _owner.GetComponent<RogueGravityBoss>();
        if (_player == null)
        {
            var pGo = GameObject.FindGameObjectWithTag(Tags.Player);
            _player = pGo ? pGo.GetComponent<Player>() : null;
        }
    }

    public IEnumerator DoAction()
    {
        _owner.canRotate = false;
        _rogueGravityBoss.ChangeState(AnimationState.Attack_1, false);
        
        if (gravityVfxPrefab != null)
        {
            gravityVfxPrefab.transform.DOScale(scaleDefault, 0.2f).SetEase(Ease.OutBack).SetDelay(0.5f).OnComplete(() =>
            {
                _isActive = true;
            });
        }
        
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        if (gravityVfxPrefab != null)
        {
            gravityVfxPrefab.transform.DOScale(0f, 0.2f).SetEase(Ease.InBack).OnComplete(() =>
            {
                _isActive = false;
                _owner.canRotate = true;
            });
        }
        _isPlayerInside = false;
        _playerCharacter = null;
        _rogueGravityBoss.ChangeState(AnimationState.Idle, true);
        yield return null;
    }

    private void FixedUpdate()
    {
        if (!_isActive || !_isPlayerInside || _playerCharacter == null || _owner == null)
            return;

        if (_playerCharacter.isDead)
        {
            _isPlayerInside = false;
            _playerCharacter = null;
            return;
        }

        ApplyGravityPull(_playerCharacter);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.Player))
        {
            var character = collision.GetComponent<Character>();
            if (character != null && !character.isDead)
            {
                _isPlayerInside = true;
                _playerCharacter = character;
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.Player))
        {
            var character = collision.GetComponent<Character>();
            if (character != null && !character.isDead)
            {
                _isPlayerInside = true;
                _playerCharacter = character;
            }
            else
            {
                _isPlayerInside = false;
                _playerCharacter = null;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.Player))
        {
            _isPlayerInside = false;
            _playerCharacter = null;
        }
    }

    private void ApplyGravityPull(Character target)
    {
        if (target == null || target.isDead || _owner == null)
            return;
        Vector2 direction = ((Vector2)_owner.tf.position - (Vector2)target.tf.position).normalized;
        target.velocity += direction * pullForce * Time.fixedDeltaTime;
    }
}
