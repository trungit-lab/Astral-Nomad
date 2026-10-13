using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Tower : MonoBehaviour
{
    [SerializeField] private Character _owner;
    [SerializeField] private float detectionRadius = 5f;
    [SerializeField] private float fireRate = 3f;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float rotationSpeed = 5f;

    private float _bulletSpeed = 1;
    private float _bulletTime = 1;
    private int _bulletDamage;

    private int _levelIndex = -1;

    private Transform target;

    private readonly Collider2D[] _collider2Ds = new Collider2D[50];

    private IEnumerator ScanAndFire()
    {
        while (_owner.host || (_owner.isPlayer && !_owner.isDead))
        {
            yield return new WaitForSeconds(fireRate);

            FindTarget();

            if (target)
                Shoot();
        }
    }

    public void StartScanAndFire()
    {
        if (gameObject.activeSelf)
            StartCoroutine(ScanAndFire());
    }

    private void InitData()
    {
        if (_levelIndex == _owner.LevelStatIndex)
            return;

        fireRate = _owner.stats.bulletRate;
        detectionRadius = _owner.stats.bulletRange;
        _bulletSpeed = _owner.stats.bulletSpeed;
        _bulletTime = _owner.stats.bulletTime;
        _bulletDamage = _owner.stats.bulletDamage;

        _levelIndex = _owner.LevelStatIndex;
    }

    private void FindTarget()
    {
        var size = Physics2D.OverlapCircleNonAlloc(transform.position, detectionRadius, _collider2Ds);

        float closestDistance = Mathf.Infinity;
        Transform closestTarget = null;

        // foreach (var col in colliders)
        for (int i = 0; i < size; i++)
        {
            ref var col = ref _collider2Ds[i];

            if (col.gameObject.CompareTag(Tags.Alien) || col.gameObject.CompareTag(Tags.Planet))
            {
                var ch = col.GetComponent<Character>();

                if (_owner.circleCollider2D.GetInstanceID() == col.GetInstanceID()
                    || _owner.host && _owner.host.circleCollider2D.GetInstanceID() == col.GetInstanceID()
                    || (ch && ch.GetRootParent() == _owner.GetRootParent()))
                    continue;

                float distance = Vector2.Distance(transform.position, col.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestTarget = col.transform;
                }
            }
        }

        target = closestTarget;
    }

    private void Shoot()
    {
        if (!firePoint)
            return;
        
        InitData();

        float atkAmplify = 1;
        if(_owner is Player player)
        {
            atkAmplify = player.AtkAmplification;
        }

        Vector3 direction = (target.position - firePoint.position).normalized;
        direction.z = 0;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        var r = Quaternion.Euler(new Vector3(0, 0, angle));

        var bullet = PoolingBulletEntity.Instance.GetBulletFromPool(firePoint.position, r);
        var b = bullet.GetComponent<Bullet>();
        b.SetBulletType(true, false);
        b.shooter = transform;
        b.characterOwner = _owner;
        b.speed = _bulletSpeed;
        b.TimeLimit = _bulletTime;
        b.timeAppear = 0;
        b.damage = (int)(_bulletDamage * atkAmplify);
        b.SetupVfx();

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}