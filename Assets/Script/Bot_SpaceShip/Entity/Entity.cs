using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public enum AlienLevel
{
    Level1,
    Level2,
    Level3
}

public class AlienEntity : MonoBehaviour
{
    public AlienLevel level;
    private Transform player;
    private Rigidbody2D rb;

    [Header("===== Other")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float speedRotate = 10f;
    [SerializeField] private int hitDamage;
    [SerializeField] private GameObject TheWorld;
    [SerializeField] private float RadiusMove = 4f;
    [SerializeField] private float distancePlayer = 7f;
    [SerializeField] private GameObject hpbarPrefab;
    [SerializeField] private int MaxHP;
    public int hp;

    private float distance;
    private float currentRotationSpeed;
    private bool isChasing = true;
    private bool hasSpawnedTheWorld = false;
    private Vector3 centerPosition, direction, targetPosition, targetDirection, currentDirection;
    private Vector3 randomDir;

    private BulletFire bulletFire;
    private ShipSpawner shipSpawner;

    private Transform hpbarParent;
    private Image hpbar;
    public GameObject hpbarInstance, WorldClone;
    private Vector3 hpbarOffset;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        bulletFire = GetComponent<BulletFire>();
        shipSpawner = GetComponent<ShipSpawner>();

        currentRotationSpeed = Random.value < 0.5f ? speedRotate : -speedRotate;
        StartCoroutine(CheckDistance());
        bulletFire.enabled = false;
        shipSpawner.enabled = false;

        hpbarInstance = Instantiate(hpbarPrefab, transform.position, Quaternion.identity);
        hpbar = hpbarInstance.transform.GetChild(1).GetComponent<Image>();
        hpbarParent = hpbarInstance.transform;
        hpbarOffset = hpbarParent.position - transform.position;
    }

    void Update()
    {
        if (isChasing)
        {
            ChasePlayer();
        }
        else
        {
            MoveRandomlyAroundCenter();
        }
        transform.Rotate(0, 0, currentRotationSpeed * Time.deltaTime);

        hpbarParent.position = transform.position + hpbarOffset;
        hpbar.fillAmount = (float)hp / MaxHP;
    }

    void ChasePlayer()
    {
        if (player != null)
        {
            direction = (player.position - transform.position).normalized;
            transform.position += direction * speed * Time.deltaTime;
        }
    }

    private void SetRandomTargetPos()
    {
        randomDir = Random.insideUnitCircle * RadiusMove;
        targetPosition = centerPosition + randomDir;
    }

    void MoveRandomlyAroundCenter()
    {
        targetDirection = (targetPosition - transform.position).normalized;
        currentDirection = Vector3.Lerp(currentDirection, targetDirection, Time.deltaTime * 1f);
        rb.linearVelocity = currentDirection * speed;

        if (Vector3.Distance(transform.position, targetPosition) < 0.5f)
        {
            SetRandomTargetPos();
        }
    }

    IEnumerator CheckDistance()
    {
        while (true)
        {
            if (player != null)
            {
                distance = Vector3.Distance(transform.position, player.position);
                if (distance <= distancePlayer)
                {
                    isChasing = false;
                    bulletFire.enabled = true;
                    shipSpawner.enabled = true;
                    AudioManager.instance.PlayLoopingSFX(Tags.EntitySound, this.gameObject);

                    if (!hasSpawnedTheWorld)
                    {
                        WorldClone = Instantiate(TheWorld, transform.position, Quaternion.identity);
                        GameManager.instance.ChangeGameState(GameState.FightBoss);
                        //SpawnPlanets.instance.DeActiveAllCharacter();
                        centerPosition = transform.position;
                        SetRandomTargetPos();
                        hasSpawnedTheWorld = true;
                    }
                }
            }
            yield return new WaitForSeconds(0.5f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag(Tags.Player))
        {
            Character playerCharacter = collision.gameObject.GetComponent<Character>();
            Shield shield = collision.GetComponent<Shield>();

            if (playerCharacter.characterType == CharacterType.LifePlanet)
            {
                if (shield.ShieldPlanet > 0)
                {
                    shield.ShieldPlanet -= hitDamage;
                    shield.TakeDamage = true;
                }
                else
                    playerCharacter.TakeDamage(hitDamage);
            }
            else
                playerCharacter.TakeDamage(hitDamage);
        }
    }

    public void SetPlayer(Transform playerTransform)
    {
        player = playerTransform;
    }
}
