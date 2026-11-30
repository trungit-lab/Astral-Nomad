using UnityEngine;
using System.Collections;
using NQTrung;

public class EnemyChaser : BaseEnemy
{
    [Header("Chaser Settings")]
    [SerializeField] private float _damagePerSecond = 20f;
    [SerializeField] private float _spinSpeed = 720f; // Xoay cực nhanh
    [SerializeField] private float _rushMultiplier = 1.2f; // Tăng tốc gấp đôi khi lao vào

    protected override void InitializeEnemy()
    {
        base.InitializeEnemy();
        _attackRange = 10f;
        _character.canRotate = true;
        

    }

    protected override void BehaviorMoving()
    {
        if (!_player) return;

        
        Vector2 dir = (_player.tf.position - _character.tf.position).normalized;
        float speed = _character.stats ? _character.stats.moveSpeed : 3f;
        _character.velocity = ApplySeparation(dir * speed);
    }

    protected override IEnumerator BehaviorAttacking()
    {
        // --- (RUSH) ---

        transform.Rotate(Vector3.forward * _spinSpeed * Time.deltaTime);

        if (_player)
        {
           
            Vector2 dir = (_player.tf.position - _character.tf.position).normalized;
            float baseSpeed = _character.stats ? _character.stats.moveSpeed : 3f;

           
            _character.velocity = ApplySeparation(dir * (baseSpeed * _rushMultiplier));
        }

        yield return null;
    }

    // Logic damage
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(Tags.Player))
        {
            var target = collision.gameObject.GetComponent<Character>();
            if (target && !target.isDead)
            {
                target.TakeDamage(_damagePerSecond * Time.deltaTime);
                _character.TakeDamage(1000);
            }
        }
    }
}