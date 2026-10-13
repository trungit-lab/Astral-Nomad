using System.Collections;
using DG.Tweening;
using Spine.Unity;
using UnityEngine;

public class LockAndDashAbility : MonoBehaviour, IBossAbility
{
    [Header("Lock & Line")]
    [SerializeField] private float lockDuration = 3f;
    [SerializeField] private LineRenderer lineRenderer;         // assign in inspector
    [SerializeField] private float pauseAfterLock = 1f;

    [Header("Dash")]
    [SerializeField] private float dashSpeedMultiplier = 4f;    // speed factor for dash relative to boss moveSpeed

    [Header("Knockback on hit")]
    [SerializeField] private float knockbackForce = 6f;         // how strong to push the player

    [Header("Tentacle Sweep Attack")]
    [SerializeField] private float sweepRange = 8f;
    [SerializeField] private float damage = 20f;

    private Character _boss;
    private Player _player;
    private VoidLeviathanBoss _voidLeviathanBoss;

    public void InitSpawner(Character owner)
    {
        _boss = owner;
        if (_player == null)
        {
            var pGo = GameObject.FindGameObjectWithTag(Tags.Player);
            _player = pGo ? pGo.GetComponent<Player>() : null;
        }
        _voidLeviathanBoss = _boss.GetComponent<VoidLeviathanBoss>();
        if (lineRenderer != null)
        {
            lineRenderer.positionCount = 2;
            lineRenderer.enabled = false;
            lineRenderer.useWorldSpace = true;
        }
    }

    public IEnumerator DoAction()
    {
        if (_boss == null || _player == null || _player.isDead)
            yield break;

        // Only trigger when player is stationary
        var playerVel = _player.rb.linearVelocity;

        // Phase 1: lock on to player, update line endpoints
        if (lineRenderer) lineRenderer.enabled = true;

        float t = 0f;
        Vector2 target = _player.tf.position;

        while (t < lockDuration && _player && !_player.isDead)
        {
            var bossPos = (Vector2)_boss.tf.position;
            target = _player.tf.position;

            if (lineRenderer)
            {
                lineRenderer.SetPosition(0, bossPos);
                lineRenderer.SetPosition(1, target);
            }

            t += Time.deltaTime;
            yield return null;
        }

        // Phase 2: pause, keep line fixed
        _boss.velocity = Vector2.zero;
        _boss.externalVelocity = Vector2.zero;

        var frozenBossPos = (Vector2)_boss.tf.position;
        var frozenTargetPos = target;

        if (lineRenderer)
        {
            lineRenderer.SetPosition(0, frozenBossPos);
            lineRenderer.SetPosition(1, frozenTargetPos);
        }

        yield return new WaitForSeconds(pauseAfterLock);

        // Phase 3: dash to last locked position
        Vector2 dashTarget = frozenTargetPos;
        float dashSpeed = _boss.stats.moveSpeed * dashSpeedMultiplier;

        bool appliedKnockback = false;
        int safety = 0;
        // Hide line
        if (lineRenderer) lineRenderer.enabled = false;
        while (_player && !_player.isDead && safety < 1200)
        {
            var bossPos = (Vector2)_boss.tf.position;
            var toTarget = dashTarget - bossPos;
            var dist = toTarget.magnitude;

            float combinedRadius = _boss.circleCollider2D.radius + _player.circleCollider2D.radius;
            float stopThreshold = combinedRadius + 0.1f; // stop slightly before colliding

            if (dist <= stopThreshold)
                break;

            var dir = toTarget.normalized;
            _boss.velocity = dir * dashSpeed;

            // Knockback on contact - only when boss is close to player
            var toPlayer = (Vector2)_player.tf.position - bossPos;
            var collideDist = toPlayer.magnitude;
            float contactRadius = _boss.circleCollider2D.radius + _player.circleCollider2D.radius;
            float contactThreshold = contactRadius + 0.2f; // Apply knockback when within this distance

            // Apply knockback when boss gets close enough to player
            if (!appliedKnockback && collideDist <= contactThreshold)
            {
                // var toPlayerNorm = toPlayer.normalized;
                // ApplyKnockback(toPlayerNorm);
                // appliedKnockback = true;
            }

            safety++;
            yield return null;
        }

        // Stop on arrival
        _boss.velocity = Vector2.zero;
        _boss.externalVelocity = Vector2.zero;

        // Temporarily make boss collider a trigger to avoid collision bounce jitter
        var bossCollider = _boss.circleCollider2D;
        bool prevIsTrigger = bossCollider.isTrigger;
        bossCollider.isTrigger = true;

        // Small settle delay optional (e.g., 0.05s) then sweep
        // yield return new WaitForSeconds(0.05f);
        PerformTentacleSweep();

        // Play Attack animation from VoidLeviathanBoss
        if (_voidLeviathanBoss != null)
        {
            _voidLeviathanBoss.ChangeState(AnimationState.Attack_1);
        }

        // restore collider
        bossCollider.isTrigger = prevIsTrigger;


    }

    private void ApplyKnockback(Vector2 directionToPlayer)
    {
        if (_player == null || _player.isDead || _boss == null)
            return;
        
        Vector2 knock = directionToPlayer.normalized * knockbackForce;
        _player.velocity = _player.velocity + knock;
    }

    private void PerformTentacleSweep()
    {
        if (_player == null) return;

        Vector2 playerPos = _player.tf.position;
        Vector2 bossPos = _boss.tf.position;

        float dist = Vector2.Distance(playerPos, bossPos);
        if (dist > sweepRange)
            return;

        LogicMassDamage.instance.OnDamage(_player, _boss);

        var toPlayerNorm = (playerPos - bossPos).normalized;
        DOVirtual.DelayedCall(.4f, () =>
        {
            ApplyKnockback(toPlayerNorm);
        });
    }
}
