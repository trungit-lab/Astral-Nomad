using System.Collections.Generic;
using UnityEngine;

public class AntiOrbitalTurret : MonoBehaviour
{
    [HideInInspector] public Character owner;
    public BulletAOT BulletAOTPrefab;
    public List<BulletAOT> bulletAOTs;
    [HideInInspector] public Transform shootPoint;
    public GameObject target;
    float timeShoot;

    private void OnEnable()
    {
        timeShoot = 0;
    }

    private void Update()
    {
        if (timeShoot > 0)
        {
            timeShoot -= Time.deltaTime;
        }
        if (target != null)
        {
            Vector2 directionGun = (target.transform.position - shootPoint.transform.position).normalized;
            if (timeShoot <= 0)
            {
                Shoot(directionGun);
            }
        }

    }



    public void Shoot(Vector2 dir)
    {
        BulletAOT bullet = GetBullet();
        bullet.transform.position = shootPoint.position;
        bullet.gameObject.gameObject.SetActive(true);
        bullet.tf.up = dir;
        timeShoot = GameManager.instance.DPSParameters.cooldownAOT;   // reset cooldown
    }

    private BulletAOT GetBullet()
    {
        BulletAOT bullet = bulletAOTs.Find(m => !m.gameObject.activeSelf); // Tìm phần tử không active      
        if (bullet == null)
        {
            // Nếu không có phần tử nào không active, tạo mới một MissileDef
            bullet = Instantiate(BulletAOTPrefab, shootPoint.position, shootPoint.rotation);
            bullet.owner = owner;
            bulletAOTs.Add(bullet); // Thêm vào danh sách
        }
        return bullet;
    }


    private void OnTriggerStay2D(Collider2D collision)
    {

        if (collision.CompareTag(Tags.AirSpace1) || collision.CompareTag(Tags.Alien))
        {
            ShootTarget shootTarget = Cache.GetShootTargetCollider(collision);
            if (shootTarget != null && shootTarget.gameObject.activeSelf && owner != null && this.gameObject.activeSelf)
            {
                if (shootTarget.hostAlien == null)
                {
                    if (target == null)
                        target = shootTarget.gameObject;
                }
                else
                {
                    if (shootTarget.hostAlien.myFamily != owner.myFamily)
                    {
                        if (target == null)
                            target = shootTarget.gameObject;
                    }
                }
            }
            else
            {
                target = null;
            }
        }


        if (collision.CompareTag(Tags.Entity))
        {
            AlienEntity alienEntity = collision.GetComponent<AlienEntity>();
            if (alienEntity != null && alienEntity.gameObject.activeSelf && owner != null && this.gameObject.activeSelf)
            {
                if (target == null)
                    target = alienEntity.gameObject;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.AirSpace1) || collision.CompareTag(Tags.Alien))
        {
            ShootTarget shootTarget = Cache.GetShootTargetCollider(collision);
            if (shootTarget != null && target == shootTarget.gameObject)
            {
                target = null;
            }
        }


        if (collision.CompareTag(Tags.Entity))
        {
            AlienEntity alienEntity = collision.GetComponent<AlienEntity>();
            if (alienEntity != null && target == alienEntity.gameObject)
            {
                target = null;
            }
        }
    }

}
