using System;
using Spine.Unity;
using UnityEngine;
[RequireComponent(typeof(Character))]
public class SolarEaterBoss : BaseBoss
{
    [SerializeField] private SkeletonAnimation skeletonAnimation; 
    
    protected override void InitializeBoss()
    {
        base.InitializeBoss();
        _character.canRotate = false;
        
        if (skeletonAnimation != null)
        {
            ChangeState(AnimationState.SolarEater_Rotate, true);
        }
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
