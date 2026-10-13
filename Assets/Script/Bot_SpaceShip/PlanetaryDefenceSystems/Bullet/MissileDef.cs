using UnityEngine;

public class MissileDef : MonoBehaviour
{
    [SerializeField] private float Minspeed = 4f;
    [SerializeField] private float MaxSpeed = 6f;
    [SerializeField] private float rotationSpeed = 200f; // Tốc độ quay của tên lửa để điều chỉnh hướng
    private float timeActive, speed;
    private GameObject target;
    [HideInInspector] public Character characterOwner;
    int damage;

    private void OnEnable()
    {
        timeActive = 0;
        damage = GameManager.instance.DPSParameters.damageAOM;
        AudioManager.instance.PlaySFX(Tags.Missile, this.gameObject);
    }

    private void Update()
    {
        timeActive += Time.deltaTime;
        if (timeActive > GameManager.instance.DPSParameters.timeActiveAOM)
        {
            this.gameObject.SetActive(false);
        }

        speed = Mathf.Lerp(Minspeed, MaxSpeed, 3f);

        MoveTowardsTarget();
    }

    private void OnDisable()
    {
        target = null;
    }

    private void MoveTowardsTarget()
    {
        if (target != null)
        {
            Vector2 direction = (target.transform.position - transform.position).normalized;

            // Điều chỉnh hướng bay của tên lửa dựa trên hướng đến target
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle - 90));
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // Di chuyển tên lửa theo hướng đã điều chỉnh
            transform.Translate(Vector2.up * speed * Time.deltaTime, Space.Self);
        }
        else
            transform.Translate(Vector2.up * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.AirSpace1) || collision.CompareTag(Tags.Alien))
        {
            ShootTarget shootTarget = Cache.GetShootTargetCollider(collision);
            if (shootTarget != null)
            {
                if (shootTarget.hostAlien == null || shootTarget.hostAlien.myFamily != characterOwner.myFamily)
                {
                    shootTarget.heart -= damage;
                    if (shootTarget.heart <= 0)
                    {
                        VfxManager.instance.AirSpaceDestroyVfx(shootTarget.transform.position, shootTarget.transform.rotation);
                        AudioManager.instance.PlaySFX(Tags.Destroy, this.gameObject);
                        Destroy(shootTarget.gameObject);
                        characterOwner.Kill++;
                    }
                    else
                        VfxManager.instance.HitNotDieVFX(collision.transform.position, collision.transform.rotation);
                }
                this.gameObject.SetActive(false);
            }
        }

        if (collision.CompareTag(Tags.Player) || collision.CompareTag(Tags.Planet))
        {
            Character character = Cache.GetCharacterCollider(collision);
            Shield shieldTarget = collision.gameObject.GetComponent<Shield>();
            if (character != null && character != characterOwner)
            {
                if (characterOwner != null && character.myFamily != characterOwner.myFamily)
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

                this.gameObject.SetActive(false);
            }
        }
    }

    public void SetTarget(GameObject newTarget)
    {
        target = newTarget;
    }
}
