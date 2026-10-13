using UnityEngine;

public class BulletAOT : MonoBehaviour
{
    public Transform tf;
    public float speed = 5f;
    private float timeActive;
    [HideInInspector] public Character owner;
    bool start;
    int damage;

    private void OnEnable()
    {
        OnInit();
    }

    public void OnInit()
    {
        timeActive = 0;
        damage = GameManager.instance.DPSParameters.damageAOT;
        AudioManager.instance.PlaySFX(Tags.Pistol, this.gameObject);
        start = false;
    }

    private void Update()
    {

        if ((speed * timeActive) >= GameManager.instance.DPSParameters.distanceTraveledAOT)
        {
            this.gameObject.SetActive(false);
        }
        tf.position += tf.up * (speed * Time.deltaTime);
        if (start)
        {
            timeActive += Time.deltaTime;
        }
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
                gameObject.SetActive(false);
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
                gameObject.SetActive(false);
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

                gameObject.SetActive(false);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Character character = Cache.GetCharacterCollider(collision);
        if (character != null && character == owner)
        {
            start = true;
        }
    }
}
