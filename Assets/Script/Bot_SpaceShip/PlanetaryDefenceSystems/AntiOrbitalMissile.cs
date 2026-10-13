using System.Collections.Generic;
using UnityEngine;

public class AntiOrbitalMissile : MonoBehaviour
{
    [HideInInspector] public Character OwnerCharacter;
    public MissileDef MissileDefPrefab;
    [HideInInspector] public Transform shootPoint;
    public List<MissileDef> lstMissile;
    GameObject target;
    float timeShoot;

    void Start()
    {
        timeShoot = 0;
    }

    void Update()
    {
        if (timeShoot > 0)
        {
            timeShoot -= Time.deltaTime;
        }

        if (target != null && timeShoot <= 0)
        {
            Shoot(target);
        }
    }

    public void Shoot(GameObject target)
    {
        MissileDef missile = GetMissile();
        missile.transform.position = shootPoint.position;
        missile.gameObject.gameObject.SetActive(true);
        missile.SetTarget(target.gameObject);
        timeShoot = GameManager.instance.DPSParameters.cooldownAOM;   // reset cooldown
    }

    private MissileDef GetMissile()
    {
        MissileDef missile = lstMissile.Find(m => !m.gameObject.activeSelf); // Tìm phần tử không active      
        if (missile == null)
        {
            // Nếu không có phần tử nào không active, tạo mới một MissileDef
            missile = Instantiate(MissileDefPrefab, shootPoint.position, shootPoint.rotation);
            missile.characterOwner = OwnerCharacter;
            lstMissile.Add(missile); // Thêm vào danh sách
        }
        return missile;
    }


    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.AirSpace1) || collision.CompareTag(Tags.Alien))
        {
            ShootTarget shootTarget = Cache.GetShootTargetCollider(collision);
            if (shootTarget != null && shootTarget.gameObject.activeSelf && OwnerCharacter != null && this.gameObject.activeSelf)
            {
                if (shootTarget.hostAlien == null)
                {
                    if (target == null)
                        target = shootTarget.gameObject;
                }
                else
                {
                    if (shootTarget.hostAlien.myFamily != OwnerCharacter.myFamily)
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
            if (alienEntity != null && alienEntity.gameObject.activeSelf && OwnerCharacter != null && this.gameObject.activeSelf)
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
