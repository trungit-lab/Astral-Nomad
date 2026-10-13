using System.Collections;
using UnityEngine;

public class SpaceshipController : MonoBehaviour
{
    //public enum BotType
    //{
    //    Alien,
    //    SpaceShip
    //}

    public enum ShipState
    {
        RandomMovement,
        FollowEnemy,
        ReturnToCenter
    }

    public CharacterType type = CharacterType.Spaceship;
    public ShipState currentState = ShipState.RandomMovement;
    [SerializeField] private AttackTarget attackScript;
    [SerializeField] private RandomMovement moveScript;
    [SerializeField] private ShootTarget shootTarget;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private CircleCollider2D circleCollider;
    public Vector2 velocity;
    public Vector2 externalVelocity;
    public Vector2 mainVelocity;
    public Transform currentTarget;
    public Transform centerPoint;
    private Vector2 currentDirection, direction;

    private float playerTargetTime;
    private bool isTargetingPlayer;
    private Character host;

    void Start()
    {
        if (moveScript != null)
        {
            centerPoint = moveScript.centerPoint;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // if the object is the player then we shoot the player
        if (other.CompareTag(Tags.Player))
        {
           if (!isTargetingPlayer)
           {
                Character tg = Cache.GetCharacterCollider(other);
                if (tg != null)
                {
                    if (shootTarget.hostAlien != null && tg.myFamily == shootTarget.hostAlien.myFamily) return;
                    else
                    {
                        attackScript.SetTarget(tg.transform);
                        currentTarget = tg.transform;
                        SwitchToFollowEnemy();
                    }
                }
           }
        }

        // if the object (star, plannet, ship) that isn't ally then assign it as a target
        if (other.gameObject.GetComponent<Character>() != null && other.gameObject.GetComponent<Character>().host != this.host)
        {
            if (!isTargetingPlayer)
            {
                attackScript.SetTarget(other.transform);
                currentTarget = other.transform;
                SwitchToFollowEnemy();
            }
        }
    }

    void Update()
    {
        switch (currentState)
        {
            case ShipState.RandomMovement:
                moveScript.enabled = true;
                attackScript.enabled = false;
                CheckDistanceToCenterPoint();
                break;
            case ShipState.FollowEnemy:
                moveScript.enabled = false;
                attackScript.enabled = true;
                CheckDistanceToCenterPoint();
                if (currentTarget == null || !currentTarget.gameObject.activeInHierarchy)
                {
                    SwitchToRandomMovement();
                }
                break;
            case ShipState.ReturnToCenter:
                moveScript.enabled = false;
                attackScript.enabled = false;
                mainVelocity = velocity + externalVelocity;
                rb.linearVelocity = mainVelocity;
                MoveToCenterPoint();
                break;
        }

        if (isTargetingPlayer && Time.time - playerTargetTime > 10f)
        {
            isTargetingPlayer = false;
        }
    }

    public void Initialize(Character _host)
    {
        host = _host;
    }

    void SwitchToFollowEnemy()
    {
        currentState = ShipState.FollowEnemy;
    }

    void SwitchToRandomMovement()
    {
        currentState = ShipState.RandomMovement;
    }

    void SwitchToReturnToCenter()
    {
        currentState = ShipState.ReturnToCenter;
    }

    void CheckDistanceToCenterPoint()
    {
        if (centerPoint != null && Vector2.Distance(transform.position, centerPoint.position) > 10f)
        {
            SwitchToReturnToCenter();
        }
    }

    void MoveToCenterPoint()
    {
        direction = (centerPoint.position - transform.position).normalized;
        currentDirection = direction;
        velocity = currentDirection * 3f;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle - 90));
        moveScript.transform.rotation = targetRotation;

        if (Vector2.Distance(transform.position, centerPoint.position) <= 3f)
        {
            SwitchToRandomMovement();
        }
    }

    private IEnumerator ScaleRadiusToDefeat()
    {
        yield return new WaitForSeconds(1f);
        circleCollider.radius = 13.37f;
    }
}
