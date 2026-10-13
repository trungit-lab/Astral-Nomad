using UnityEngine;
using Skybull;
using Random = UnityEngine.Random;
using Spine.Unity;
using System;

public class RogueGravityBoss : BaseBoss
{
    [SerializeField] private SkeletonAnimation skeletonAnimation; 
    protected override void InitializeBoss()
    {
        base.InitializeBoss();
        _character.canRotate = true;
        if (skeletonAnimation != null)
            ChangeState(AnimationState.Idle, true);
    }

    protected override void MoveToPlayer()
    {
        if (_player == null)
            return;
            
        _character.velocity = (_player.tf.position - _character.tf.position).normalized * _character.stats.moveSpeed;
    }
    public void ChangeState(string state,bool loop = false,Action callback = null)
    {
        if (skeletonAnimation == null) return;
        var entry = skeletonAnimation.AnimationState.SetAnimation(0, state, loop);
        if (!loop && callback != null)
            entry.Complete += _ => callback.Invoke();
    }
}
