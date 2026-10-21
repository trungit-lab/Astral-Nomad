using System.Collections;
using UnityEngine;
using NQTrung;
using Random = UnityEngine.Random;
using Spine;
using Spine.Unity;

public class VoidLeviathanBoss : BaseBoss
{
    [Header("Arc Movement")]
    [SerializeField] private float _orbitRadius = 6f;             // short radius to orbit around the player
    [SerializeField] private float _arcHalfAngleDeg = 60f;         // each side 60, total 120
    [SerializeField] private float _arcTraverseSpeedDeg = 60f;     // degrees per second when traversing arc
    
    [Header("Animation")]
    [SerializeField] private SkeletonAnimation skeletonAnimation; // SkeletonAnimation component

    private float _currentArcAngleDeg; // current angle relative to the boss->player line, clamped to [-arcHalfAngleDeg, +arcHalfAngleDeg]
    private int _arcDirection = 1;     // 1 or -1 to ping-pong along the arc

    protected override void InitializeBoss()
    {
        base.InitializeBoss();
        
        if (skeletonAnimation != null)
        {
            skeletonAnimation.AnimationState.SetAnimation(0, AnimationState.Idle, true);
        }

        // Initialize arc angle near edges so it starts moving clearly
        _currentArcAngleDeg = Random.Range(-_arcHalfAngleDeg, _arcHalfAngleDeg);
        _arcDirection = Random.value < 0.5f ? -1 : 1;
    }

    protected override void MoveToPlayer()
    {
        if (_player == null)
            return;
            
        _character.canRotate = true;
        
        // Calculate direction from boss to player
        var bossPos = _character.tf.position;
        var playerPos = _player.tf.position;
        var toPlayer = (playerPos - bossPos);

        Vector2 baseDir;
        if (toPlayer.sqrMagnitude > 0.0001f)
            baseDir = new Vector2(toPlayer.x, toPlayer.y).normalized;
        else
            baseDir = Vector2.right;

        // Update current angle within [-arcHalfAngleDeg, +arcHalfAngleDeg] and ping-pong at edges
        _currentArcAngleDeg += _arcTraverseSpeedDeg * _arcDirection * Time.deltaTime;
        if (_currentArcAngleDeg > _arcHalfAngleDeg)
        {
            _currentArcAngleDeg = _arcHalfAngleDeg;
            _arcDirection = -1;
        }
        else if (_currentArcAngleDeg < -_arcHalfAngleDeg)
        {
            _currentArcAngleDeg = -_arcHalfAngleDeg;
            _arcDirection = 1;
        }

        // Rotate base direction by current arc angle around Z
        var rot = Quaternion.AngleAxis(_currentArcAngleDeg, Vector3.forward);
        var arcDir = rot * baseDir;

        // Target point on arc centered at boss with radius around player line
        // We want the boss to move to a point offset from the player along arcDir at _orbitRadius
        var targetPos = (Vector2)playerPos + (Vector2)arcDir * _orbitRadius;

        // Set boss velocity towards target point with its moveSpeed
        var toTarget = (targetPos - (Vector2)bossPos);
        var desired = toTarget.normalized * _character.stats.moveSpeed;

        _character.velocity = desired;
    }

    protected override void StopMoving()
    {
        base.StopMoving();
        _character.canRotate = false;
    }

    public void ChangeState(string state)
    {
        if (skeletonAnimation == null) return;
        skeletonAnimation.AnimationState.SetAnimation(0, state, false);
        if(state == AnimationState.Idle)
            return;
        skeletonAnimation.AnimationState.AddAnimation(0, AnimationState.Idle, true, 0f);
    }
}
