using UnityEngine;

public class MissileFollow : MonoBehaviour
{
    public float chaseTime;
    public int damage;
    [SerializeField] private float MoveSpeed = 5f;

    private Vector2 randomDirection;
    private GameObject target;
    private float elapsedTime;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnEnable()
    {
        elapsedTime = 0f;
        target = null;
        Invoke(nameof(StopChasing), chaseTime);
        SetRandomDirection();
    }

    void OnDisable()
    {
        CancelInvoke();
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;

        if (elapsedTime >= 4f)
        {
            gameObject.SetActive(false);
            elapsedTime = 0;
        }

        if (target != null)
        {
            Vector2 direction = (Vector2)target.transform.position - (Vector2)transform.position;
            transform.up = direction.normalized;
            rb.linearVelocity = transform.up * MoveSpeed;
        }
        else
        {
            rb.linearVelocity = randomDirection * MoveSpeed;
            transform.up = randomDirection.normalized;
            if (Random.Range(0f, 1f) < 0.01f)
            {
                SetRandomDirection();
            }
        }
    }

    void StopChasing()
    {
        target = null;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.Player) || collision.CompareTag(Tags.AirSpace1))
        {
            target = collision.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject == target)
        {
            target = null;
        }
    }

    private void SetRandomDirection()
    {
        float angle = Random.Range(0f, 360f);
        randomDirection = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)).normalized;
    }

    public void HandleCollision(Collider2D other)
    {
        if (other.gameObject.CompareTag(Tags.Player))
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

        if (other.gameObject.CompareTag(Tags.AirSpace1))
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
