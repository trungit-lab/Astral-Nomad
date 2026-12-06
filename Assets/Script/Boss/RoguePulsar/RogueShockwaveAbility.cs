using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NQTrung;
using DG.Tweening;

public class RogueShockwaveAbility : MonoBehaviour, IBossAbility
{
    [Header("Shockwave Settings")]
    [SerializeField] private GameObject shockwaveVfxPrefab;
    [SerializeField] private float duration = 5f;
    [SerializeField] private float disableDuration = 5f;
    [SerializeField] private CircleCollider2D _rangeCollider;
    [SerializeField] private float scaleDefault = 1f;

    private Character _owner;
    private Player _player;
    private RogueGravityBoss _rogueGravityBoss;
    private readonly HashSet<Tower> _disabledTowers = new HashSet<Tower>();
    private bool _isActive = false;

    private void Awake()
    {
        if (shockwaveVfxPrefab != null)
        {
            shockwaveVfxPrefab.transform.localScale = Vector3.zero;
        }

        if (_rangeCollider != null)
        {
            _rangeCollider.isTrigger = true;
            _rangeCollider.enabled = false;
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
        if (_player == null || _rangeCollider == null)
            yield break;

        _owner.canRotate = false;
        _rogueGravityBoss.ChangeState(AnimationState.Attack_1, false);

        _disabledTowers.Clear();
        if (shockwaveVfxPrefab != null)
        {
            shockwaveVfxPrefab.transform.DOScale(scaleDefault, 0.2f).SetEase(Ease.OutBack).SetDelay(0.5f).OnComplete(() =>
            {
                _isActive = true;
            });
        }
        _rangeCollider.enabled = true;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }
        yield return new WaitForSeconds(disableDuration);
        _rangeCollider.enabled = false;
        if (shockwaveVfxPrefab != null)
        {
            shockwaveVfxPrefab.transform.DOScale(0f, 0.2f).SetEase(Ease.InBack).OnComplete(() =>
            {
                _isActive = false;
                ReEnableTowers();
                _owner.canRotate = true;
                _rogueGravityBoss.ChangeState(AnimationState.Idle, true);
            });
        }
        
    }

    private void OnDisable()
    {
        if (shockwaveVfxPrefab != null)
            shockwaveVfxPrefab.transform.DOKill();
        if (_owner != null)
            _owner.canRotate = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!_isActive || _player == null)
            return;
        if(other.CompareTag(Tags.Player))
            DisableTower(_player.GetComponent<Tower>());
        TryDisableLinkedTower(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!_isActive || _player == null)
            return;
        if(other.CompareTag(Tags.Player))
            DisableTower(_player.GetComponent<Tower>());
        TryDisableLinkedTower(other);
    }

    private void TryDisableLinkedTower(Collider2D other)
    {
        var character = other.GetComponent<Character>();
        if (character == null || character.isDead || !character.gameObject.activeSelf)
            return;

        bool isLinked = false;
        if (_player.listSatellites != null)
        {
            foreach (var sat in _player.listSatellites)
            {
                if (sat != null && sat.gameObject == character.gameObject)
                {
                    isLinked = true;
                    break;
                }
            }
        }

        if (!isLinked)
            return;

        var tower = character.GetComponent<Tower>();
        DisableTower(tower);
    }

    private void ReEnableTowers()
    {
        foreach (var tower in _disabledTowers)
        {
            if (tower != null && tower.gameObject.activeSelf)
            {
                tower.enabled = true;
                tower.StartScanAndFire();
            }
        }

        _disabledTowers.Clear();
    }

    private void DisableTower(Tower tower)
    {
        if (tower == null || !tower.gameObject.activeSelf || _disabledTowers.Contains(tower))
            return;

        tower.StopAllCoroutines();
        tower.enabled = false;
        _disabledTowers.Add(tower);
    }
}