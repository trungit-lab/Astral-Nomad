using UnityEngine;
using System.Collections.Generic;
using NQTrung;



public class ShootTarget : MonoBehaviour
{
    public enum OwnerShotType
    {
        Alien,
        Enemy
    };

    [Header("0-Bullet === 1-Laser === 2-Missile")]
    public OwnerShotType ownerType;
    [SerializeField] private GameObject childObject; // Có thể Null với Enemy mới
    [SerializeField] private Transform firePoint;
    public CharStats data;

    private float bulletFireInterval;
    public float heart;
    private float nextFireTime = 0f; 
    public Character hostAlien;
    private List<GameObject> ignoredTargets = new List<GameObject>();
    private RandomMovement moveRandom;
    private Collider2D childCollider;

    private void Start()
    {

        moveRandom = GetComponent<RandomMovement>();
        if (moveRandom != null && data != null)
        {
            moveRandom.moveSpeed = data.moveSpeed;
        }


        if (childObject != null)
        {
            childCollider = childObject.GetComponent<Collider2D>();
            if (childCollider != null)
            {
                var ch = childCollider.gameObject.GetComponent<ChildTriggerHandler>();
                if (!ch) ch = childCollider.gameObject.AddComponent<ChildTriggerHandler>();
                ch.parentHandler = this;
            }
        }

        InitData();
    }

    private void OnEnable()
    {
        if (data != null)
        {
            heart = data.baseHp;
        }
    }

    private void InitData()
    {
        if (data == null) return;
        heart = data.baseHp;
  
        bulletFireInterval = data.bulletRate > 0 ? data.bulletRate : 1f;
    }

    public void UpdateStats(CharStats newStats, Character owner)
    {
        data = newStats;
        hostAlien = owner;
        InitData();
    }

    public bool ForceShoot(Character target)
    {
     

        if (Time.time < nextFireTime) return false;

        SpawnBulletLogic();

  
        nextFireTime = Time.time + bulletFireInterval;
        return true;
    }

    public void SetIgnoredTargets(List<GameObject> targets, Character HostBase)
    {
        ignoredTargets = targets;
        hostAlien = HostBase;
    }

    public void OnChildTriggerEnter(Collider2D other)
    {
        if (Time.time >= nextFireTime)
        {
            if (other.gameObject.CompareTag(Tags.Planet)
                || other.gameObject.CompareTag(Tags.Player)
                || other.gameObject.CompareTag(Tags.Alien))
            {
            
                if (moveRandom != null)
                {
                    switch (moveRandom.type)
                    {
                        case RandomMovement.AirSpaceType.Fighter:
                            Shoot(0, bulletFireInterval, other);
                            break;
                    }
                }
            }
        }
    }

    private void Shoot(int bulletIndex, float fireInterval, Collider2D hit)
    {
        if (ignoredTargets.Contains(hit.gameObject)) return;
        Character target = hit.gameObject.GetComponent<Character>();

        if (!target || (hostAlien && target.IsSameParent(hostAlien)))
            return;

        SpawnBulletLogic();
        nextFireTime = Time.time + fireInterval;
    }

    private void SpawnBulletLogic()
    {
        if (firePoint == null)
        {
            Debug.LogError($"[ShootTarget] {gameObject.name} thiếu FirePoint");
            return;
        }

        GameObject a;

        if (ownerType == OwnerShotType.Alien)
        {
            a = PoolingBulletEntity.Instance.GetBulletFromPool(firePoint.position, firePoint.rotation);
        }
        else
        {
            a = PoolingBulletEntity.Instance.GetEnemyBulletFromPool(firePoint.position, firePoint.rotation);

            if (a == null) return;

            if (a.TryGetComponent<BulletEnemy>(out var enemyBullet))
            {
                if (hostAlien != null)
                {
                    enemyBullet.InitEnemyBullet(
                        hostAlien,
                        hostAlien.VisualIndex
                    );
                }
                enemyBullet.useRigidbodyMovement = true;
            }
        }


        if (a == null) return;

        var bullet = a.GetComponent<Bullet>();
       

        if (bullet != null)
        {

            bullet.SetBulletType(false, true);
            bullet.shooter = transform;
            bullet.characterOwner = hostAlien;


            float speed = 10f;
            if (data != null)
            {
                speed = data.bulletSpeed > 0 ? data.bulletSpeed : 10f;
                bullet.speed = speed;
                bullet.TimeLimit = data.bulletTime;
                bullet.damage = (int)data.bulletDamage;
            }
            else
            {
                bullet.speed = 10f;
                bullet.damage = 10;
                bullet.TimeLimit = 3f;
            }

            bullet.SetupVfx();
         

            Rigidbody2D rb = a.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                
                rb.linearVelocity = firePoint.up * speed;
            }
            
        }
    }
}