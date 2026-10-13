using UnityEngine;

public class Missile : MonoBehaviour
{
    [SerializeField] private float Minspeed = 4f;
    [SerializeField] private float MaxSpeed = 6f;
    [SerializeField] private float rotationSpeed = 200f; // Tốc độ quay của tên lửa để điều chỉnh hướng
    [SerializeField] private float TimeLimit = 3f;

    private float timeAppear = 0f;
    private GameObject target;
    [HideInInspector] public Character characterOwner;
    public int damage;

    private Vector2 direction;
    private float angle, speed;
    private Quaternion targetRotation;
    private Rigidbody2D rb;

    public Vector2 velocity;
    public Vector2 externalVelocity;
    public Vector2 mainVelocity;

    private void Start()
    {
        AudioManager.instance.PlaySFX(Tags.Missile, this.gameObject);
        speed = Minspeed;
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        timeAppear += Time.deltaTime;
        if (timeAppear > TimeLimit)
            Destroy(gameObject);

        speed = Mathf.Lerp(Minspeed, MaxSpeed, timeAppear / 3f);
        mainVelocity = velocity + externalVelocity;
        rb.linearVelocity = mainVelocity;

        MoveTowardsTarget();
    }

    private void MoveTowardsTarget()
    {
        if (target != null)
        {
            direction = (target.transform.position - transform.position).normalized;

            // Điều chỉnh hướng bay của tên lửa dựa trên hướng đến target
            angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            targetRotation = Quaternion.Euler(new Vector3(0, 0, angle - 90));
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // Di chuyển tên lửa theo hướng đã điều chỉnh
            velocity = transform.up * speed;
        }
        else
        {
            velocity = transform.up * speed;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.Planet) || collision.CompareTag(Tags.Player))
        {
            Character target = collision.gameObject.GetComponent<Character>();
            Shield shieldTarget = collision.gameObject.GetComponent<Shield>();

            if (target == null) return;

            if (target != characterOwner)
            {
                VfxManager.instance.HitNotDieVFX(transform.position, transform.rotation);
                if (target.characterType == CharacterType.LifePlanet)
                {
                    if (shieldTarget.ShieldPlanet > 0)
                    {
                        shieldTarget.ShieldPlanet -= damage;
                        shieldTarget.TakeDamage = true;
                    }
                    else
                        target.TakeDamage(damage);
                }
                else
                    target.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }

    public void SetTarget(GameObject newTarget)
    {
        target = newTarget;
    }
}
