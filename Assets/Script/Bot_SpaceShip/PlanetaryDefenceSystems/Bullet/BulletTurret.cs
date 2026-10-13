using UnityEngine;

public class BulletTurret : MonoBehaviour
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
        damage = GameManager.instance.DPSParameters.damageAOT;
        AudioManager.instance.PlaySFX(Tags.Pistol, this.gameObject);
    }

    private void Update()
    {
        timeActive += Time.deltaTime;
        if (timeActive > GameManager.instance.DPSParameters.timeActiveAOT)
        {
            this.gameObject.SetActive(false);
        }
        tf.position += tf.up * (speed * Time.deltaTime);
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        ShootTarget shootTarget = Cache.GetShootTargetCollider(collision);
        if (shootTarget != null)
        {
            if (shootTarget.hostAlien.myFamily != owner.myFamily)
            {
                shootTarget.heart -= damage;
                if (shootTarget.heart <= 0)
                {
                    VfxManager.instance.AirSpaceDestroyVfx(shootTarget.transform.position, shootTarget.transform.rotation);
                    AudioManager.instance.PlaySFX(Tags.Destroy, this.gameObject);
                    Destroy(shootTarget.gameObject);
                    owner.Kill++;
                }
            }
            this.gameObject.SetActive(false);
        }


        Character character = Cache.GetCharacterCollider(collision);
        if (character != null)
        {
            if (character.myFamily != owner.myFamily)
            {
                character.TakeDamage(damage);
            }

            this.gameObject.SetActive(false);
        }
    }
}
