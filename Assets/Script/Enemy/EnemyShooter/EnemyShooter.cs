using UnityEngine;
using System.Collections;
using NQTrung;

[RequireComponent(typeof(ShootTarget))] 
public class EnemyShooter : BaseEnemy
{
    [Header("Components")]
    [SerializeField] private ShootTarget _gun; 

    [Header("Movement")]
    [SerializeField] private float _orbitSpeed = 3f;
    [SerializeField] private float _adjustSpeed = 2f;
    [SerializeField] private float _keepDistance = 6f;
    [SerializeField] private float _damagePerSecond = 20f;
    [SerializeField] private bool _clockwise = true;

    protected override void InitializeEnemy()
    {
        base.InitializeEnemy();

        _clockwise = Random.value > 0.5f;

        // Tự động lấy component súng
        if (_gun == null) _gun = GetComponent<ShootTarget>();

       
        if (_gun != null && _character.stats != null)
        {
            _gun.UpdateStats(_character.stats, _character);
        }

        
        if (_attackRange < _keepDistance) _attackRange = _keepDistance + 2f;
    }

    protected override void BehaviorMoving()
    {
        if (!_player) return;


        Vector2 dir = (_player.tf.position - transform.position).normalized;
        float speed = _character.stats ? _character.stats.moveSpeed : 3f;

        _character.velocity = Vector2.Lerp(_character.velocity, ApplySeparation(dir * speed), Time.deltaTime * 5f);

        RotateTowards(_player.tf.position);
    }

    protected override IEnumerator BehaviorAttacking()
    {
       
        yield return new WaitForSeconds(Random.Range(0f, 0.5f));

        while (_player)
        {
            
            HandleOrbitMovement();

           
            RotateTowards(_player.tf.position);

            if (_gun)
            {
                
                _gun.ForceShoot(_player);
            }

            yield return null;
        }
    }

    private void HandleOrbitMovement()
    {
        Vector2 toPlayer = _player.tf.position - transform.position;
        float distance = toPlayer.magnitude;
        Vector2 dirToPlayer = toPlayer.normalized;

        Vector2 tangent = _clockwise
            ? new Vector2(-dirToPlayer.y, dirToPlayer.x)
            : new Vector2(dirToPlayer.y, -dirToPlayer.x);

        Vector2 targetVelocity = tangent * _orbitSpeed;

        if (distance < _keepDistance - 1f)
            targetVelocity -= dirToPlayer * _adjustSpeed;
        else if (distance > _keepDistance + 1f)
            targetVelocity += dirToPlayer * _adjustSpeed;

        _character.velocity = Vector2.Lerp(_character.velocity, ApplySeparation(targetVelocity), Time.deltaTime * 5f);
    }

    private void RotateTowards(Vector3 targetPos)
    {
        Vector2 dir = targetPos - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        
        Quaternion targetRotation = Quaternion.AngleAxis(angle - 90f, Vector3.forward);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
    }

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