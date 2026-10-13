using System.Collections;
using Skybull;
using UnityEngine;
using Random = UnityEngine.Random;

public class DeathStarBoss : BaseBoss
{
    protected override void MoveToPlayer()
    {
        if (_player == null)
            return;
            
        _character.velocity = (_player.tf.position - _character.tf.position).normalized * _character.stats.moveSpeed;
    }
}
