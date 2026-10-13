using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletFire : MonoBehaviour
{
    [Header("===== PlaceShotBullet")]
    [SerializeField] private List<Transform> bulletPlaces;
    [SerializeField] private List<Transform> missilePlaces;
    [SerializeField] private List<GameObject> laserPlaces;

    [Header("===== Other")]
    [SerializeField] private float bulletSpeed = 5f;
    [SerializeField] private float fireRate = 5f;
    [SerializeField] private int bulletDamage;
    [SerializeField] private int missileDamage;
    [SerializeField] private float missileChaseTime;
    [SerializeField] private int laserDamage;
    [SerializeField] private float laserActiveTime = 3f;
    [SerializeField] private float laserCooldownTime = 5f;

    public AlienLevel level;

    void OnEnable()
    {
        StartCoroutine(FireBullets());
        if (level != AlienLevel.Level1)
        {
            StartCoroutine(FireMissiles());
        }
        if (level == AlienLevel.Level3)
        {
            StartCoroutine(FireLasers());
        }
    }

    IEnumerator FireBullets()
    {
        while (true)
        {
            for (int i = 0; i < 10; i++)
            {
                foreach (Transform bulletPlace in bulletPlaces)
                {
                    GameObject bullet = PoolingBulletEntity.Instance.GetBulletFromPool(bulletPlace.position, bulletPlace.rotation);
                    if (bullet != null)
                    {
                        bullet.GetComponent<Rigidbody2D>().linearVelocity = bulletPlace.up * bulletSpeed;
                        bullet.GetComponent<BulletEntity>().damage = bulletDamage;
                    }
                }
                yield return new WaitForSeconds(0.5f);
            }
            yield return new WaitForSeconds(fireRate);
        }
    }

    IEnumerator FireMissiles()
    {
        while (true)
        {
            foreach (Transform missilePlace in missilePlaces)
            {
                GameObject missile = PoolingBulletEntity.Instance.GetMissileFromPool(missilePlace.position, missilePlace.rotation);
                if (missile != null)
                {
                    missile.GetComponent<Rigidbody2D>().linearVelocity = missilePlace.up * bulletSpeed;
                    missile.GetComponent<MissileFollow>().damage = missileDamage;
                    missile.GetComponent<MissileFollow>().chaseTime = missileChaseTime;
                }
            }
            yield return new WaitForSeconds(fireRate);
        }
    }

    IEnumerator FireLasers()
    {
        while (true)
        {
            AudioManager.instance.PlaySFX(Tags.EntityLaser, this.gameObject);
            foreach (GameObject laserPlace in laserPlaces)
            {
                laserPlace.SetActive(true);
                laserPlace.GetComponent<LaserEntity>().damage = laserDamage;
                StartCoroutine(DeactivateLaserAfterDelay(laserPlace, laserActiveTime));
            }
            yield return new WaitForSeconds(laserCooldownTime);
        }
    }

    IEnumerator DeactivateLaserAfterDelay(GameObject laser, float delay)
    {
        yield return new WaitForSeconds(delay);
        laser.SetActive(false);
    }
}
