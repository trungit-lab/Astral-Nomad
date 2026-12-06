using System.Collections.Generic;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [HideInInspector] public ShootTarget target;
    public List<BulletTurret> bullets;
    [SerializeField] Transform shotPoint;
    [SerializeField] BulletTurret bulletPrefab;
    public float timeColdown = 1;
    [HideInInspector] public Character OwnerCharacter;

    [SerializeField] private GameObject GunMiniCam;
    public Transform gun;
    public Transform baseGun;
    [SerializeField] float rotateSharpness = 9.2f; // ~4.6 / 0.5s (old tween duration)
    Vector3 correctPos;
    float timeShoot;


    private void OnEnable()
    {
        timeShoot = 0;
        timeColdown = GameManager.instance.DPSParameters.cooldownAOT;
        correctPos = gun.up;
    }

    private void Update()
    {
        if (timeShoot > 0)
        {
            timeShoot -= Time.deltaTime;
        }
        if (target != null)
        {
            Vector3 directionGun = (target.transform.position - baseGun.position).normalized;
            if (timeShoot <= 0)
            {
                Shoot(directionGun);
            }
            RotateTowards(directionGun);
        }
        else
        {
            RotateTowards(correctPos);
        }

    }



    private void RotateTowards(Vector3 dir)
    {
        float t = 1f - Mathf.Exp(-rotateSharpness * Time.deltaTime);
        gun.up = Vector3.Slerp(gun.up, dir, t);
        if (GunMiniCam != null)
            GunMiniCam.transform.up = Vector3.Slerp(GunMiniCam.transform.up, dir, t);
    }

    public void Shoot(Vector3 dir)
    {
        BulletTurret bullet = GetBullet();
        bullet.transform.position = shotPoint.position;
        bullet.tf.up = dir;
        timeShoot = GameManager.instance.DPSParameters.cooldownAOT;   // reset cooldown
    }

    private BulletTurret GetBullet()
    {
        BulletTurret bullet = bullets.Find(m => !m.gameObject.activeSelf); // Tìm phần tử không active      
        if (bullet == null)
        {
            // Nếu không có phần tử nào không active, tạo mới một MissileDef
            bullet = Instantiate(bulletPrefab, shotPoint.position, shotPoint.rotation);
            bullet.owner = OwnerCharacter;
            bullets.Add(bullet); // Thêm vào danh sách
        }
        return bullet;
    }


    private void OnTriggerStay2D(Collider2D collision)
    {
        ShootTarget shootTarget = Cache.GetShootTargetCollider(collision);
        if (shootTarget != null && shootTarget.gameObject.activeSelf && shootTarget.hostAlien.myFamily != OwnerCharacter.myFamily)
        {
            if (target == null)
                target = shootTarget;
        }
        else
        {
            target = null;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        ShootTarget shootTarget = Cache.GetShootTargetCollider(collision);
        if (shootTarget != null && target == shootTarget)
        {
            target = null;
        }
    }


}
