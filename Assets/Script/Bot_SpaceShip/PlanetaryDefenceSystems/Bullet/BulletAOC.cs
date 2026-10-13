using UnityEngine;

public class BulletAOC : MonoBehaviour
{
    public Transform tf;
    public float speed = 5f;
    private float timeActive;
    [HideInInspector] public Character owner;
    int damage;

    private void OnEnable()
    {
        OnInit();
    }

    public void OnInit()
    {
        timeActive = 0;
        damage = GameManager.instance.DPSParameters.damageAOC;
        AudioManager.instance.PlaySFX(Tags.Pistol, this.gameObject);
    }

    private void Update()
    {
        timeActive += Time.deltaTime;
        if (timeActive > GameManager.instance.DPSParameters.timeActiveAOC)
        {
            this.gameObject.SetActive(false);
        }
        tf.position += tf.up * (speed * Time.deltaTime);
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.AirSpace1) || collision.CompareTag(Tags.Alien))
        {
            ShootTarget shootTarget = Cache.GetShootTargetCollider(collision);
            if (shootTarget != null)
            {
                if (shootTarget.hostAlien == null || shootTarget.hostAlien.myFamily != owner.myFamily)
                {
                    shootTarget.heart -= damage;
                    if (shootTarget.heart <= 0)
                    {
                        VfxManager.instance.AirSpaceDestroyVfx(shootTarget.transform.position, shootTarget.transform.rotation);
                        AudioManager.instance.PlaySFX(Tags.Destroy, this.gameObject);
                        Destroy(shootTarget.gameObject);
                        owner.Kill++;
                    }
                    else
                        VfxManager.instance.HitNotDieVFX(collision.transform.position, collision.transform.rotation);
                }
                //this.gameObject.SetActive(false);
            }
        }

        if (collision.CompareTag(Tags.Player) || collision.CompareTag(Tags.Planet))
        {
            Character character = Cache.GetCharacterCollider(collision);
            Shield shieldTarget = collision.gameObject.GetComponent<Shield>();
            if (character != null && character != owner)
            {
                if (owner != null && character.myFamily != owner.myFamily)
                {
                    if (shieldTarget != null && shieldTarget.ShieldPlanet > 0 && character.characterType == CharacterType.LifePlanet)
                    {
                        shieldTarget.ShieldPlanet -= damage;
                        shieldTarget.TakeDamage = true;
                    }
                    else
                    {
                        character.TakeDamage(damage);
                        VfxManager.instance.HitNotDieVFX(collision.transform.position, collision.transform.rotation);
                    }
                }
            }
        }

        if (collision.CompareTag(Tags.Entity))
        {
            AlienEntity alienEntity = collision.GetComponent<AlienEntity>();
            if (alienEntity != null)
            {
                alienEntity.hp -= damage;
                if (alienEntity.hp <= 0)
                    LogicSpawnEntity.Instance.SetEntityDie();
                else
                    VfxManager.instance.HitNotDieVFX(collision.transform.position, collision.transform.rotation);
                //this.gameObject.SetActive(false);
            }
        }
    }


}
