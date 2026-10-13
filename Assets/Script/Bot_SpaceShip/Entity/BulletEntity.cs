using UnityEngine;

public class BulletEntity : MonoBehaviour
{
    public int damage;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(Tags.Player))
        {
            gameObject.SetActive(false);
            VfxManager.instance.HitNotDieVFX(other.transform.position, other.transform.rotation);
            Character player = other.GetComponent<Character>();
            Shield shield = other.GetComponent<Shield>();

            if (player.characterType == CharacterType.LifePlanet)
            {
                if (shield.ShieldPlanet > 0)
                {
                    shield.ShieldPlanet -= damage;
                    shield.TakeDamage = true;
                }
                else
                    player.TakeDamage(damage);
            }
            else
                player.TakeDamage(damage);
        }

        if (other.CompareTag(Tags.AirSpace1))
        {
            gameObject.SetActive(false);
            ShootTarget target = other.GetComponent<ShootTarget>();
            target.heart -= damage;
            if (target.heart <= 0)
            {
                Destroy(target.gameObject);
                VfxManager.instance.AirSpaceDestroyVfx(transform.position, transform.rotation);
                AudioManager.instance.PlaySFX(Tags.Destroy, this.gameObject);
            }
            else
                VfxManager.instance.HitNotDieVFX(other.transform.position, other.transform.rotation);
        }
    }
}
