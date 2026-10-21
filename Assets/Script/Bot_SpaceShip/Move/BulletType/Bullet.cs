using System.Collections.Generic;
using NQTrung;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [HideInInspector] public float speed;
    [HideInInspector] public float TimeLimit = 5;
    //public bool isLaser;
    public float timeAppear = 0f;
    public int damage;
    public Character characterOwner;

    [SerializeField] GameObject vfxBUllet;
    [SerializeField] List<GameObject> vfxPrefab;

    [SerializeField]
    private bool _enableUpdate = true;
    private float techBoostFactor;

    private bool forPlanet = false;
    private bool forAirSpace = false;
    public UbhBullet ubhBullet;

    [SerializeField]
    private bool _isBoss = false;

    public Transform shooter;

    private void Start()
    {
        //if (!isLaser)
        //    AudioManager.instance.PlaySFX(Tags.Pistol, this.gameObject);
        //else

        SetupVfx();

        (int upgradeValue, _) = StatToUpgradeTypes.technologyBoost.GetStatValue();
        if (upgradeValue != -1) techBoostFactor = upgradeValue / 100f;
    }
    private void OnEnable() {
        timeAppear = 0;
    }

    public void SetBulletType(bool isForPlanet, bool isForAirSpace)
    {
        forPlanet = isForPlanet;
        forAirSpace = isForAirSpace;
    }

    public void SetupVfx()
    {
        AudioManager.instance.PlaySFX(Tags.Pistol, this.gameObject);
        foreach (var vfx in vfxPrefab)
        {
            vfx.SetActive(false);
        }

        if (vfxBUllet)
            vfxBUllet.SetActive(false);

        if (forPlanet)
        {
            if (characterOwner.LevelStatIndex >= 0 && characterOwner.LevelStatIndex < vfxPrefab.Count)
            {
                vfxPrefab[characterOwner.LevelStatIndex].SetActive(true);
            }
        } else if (forAirSpace)
        {
            if (vfxBUllet)
                vfxBUllet.SetActive(true);
        }
    }
    public void Update()
    {
        if (!_enableUpdate)
            return;

        timeAppear += Time.deltaTime;
        if (timeAppear > TimeLimit)
        {
            PoolingBulletEntity.Instance.ReturnToPool(gameObject);
            return;
        }

        transform.Translate(Vector2.right * (speed * Time.deltaTime));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // if (collision.CompareTag(Tags.Planet) || collision.CompareTag(Tags.Player))
        // {
            Character target = Cache.GetCharacterCollider(collision);
            Shield shieldTarget = collision.gameObject.GetComponent<Shield>();

            // Logs.Info("OnTriggerEnter2D Planet & Player");
            if (target == null || characterOwner && characterOwner.IsSameParent(target) || (target.isBoss && _isBoss) )
                return;

            // if (target == null
            //     || (target.isBoss && _isBoss) 
            //     || (characterOwner && (target == characterOwner || characterOwner.host && target == characterOwner.host)))
            //     return;

            //if (target.generalityType != GeneralityType.BlackHole)
            //{
            if (characterOwner == null || target.myFamily != characterOwner.myFamily)
            {
                if (shieldTarget && shieldTarget.ShieldPlanet >= 1)
                {
                    shieldTarget.ShieldTakeDamage(damage);
                } else
                {
                    bool isDead = target.TakeDamage(damage);
                    // Logs.Info($"On Damage: {damage}/ Target: {target.name}/characterOwner: {(characterOwner ? characterOwner.name : "NULL")}");
                    if (isDead && characterOwner)
                    {
                        if(characterOwner.isPlayer)
                            characterOwner.CountPlayerKill(target);
                        else if (characterOwner.host && characterOwner.host.isPlayer)
                        {
                            characterOwner.host.CountPlayerKill(target);
                        }
                    }
                }

                VfxManager.instance.AirSpaceDestroyVfx(transform.position, transform.rotation);
            }

            if (_enableUpdate)
                PoolingBulletEntity.Instance.ReturnToPool(gameObject);

            if (ubhBullet)
            {
                // Logs.Info("Release Bullet....");
                UbhObjectPool.instance.ReleaseBullet(ubhBullet);
                // ubhBullet.GetComponent<UbhBulletSimpleSprite2d>()?.SetActive(false);
            }


            //if (!isLaser)
            //    gameObject.SetActive(false);
            //}
        // }
    }
}