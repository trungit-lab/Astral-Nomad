using System.Collections;
using UnityEngine;

public class AlienController : MonoBehaviour
{
    public enum BotType
    {
        Alien,
        SpaceShip
    }

    public enum BotState
    {
        StartMoveMent,
        RandomMovement,
        FollowEnemy,
        ReturnToCenter
    }

    public BotType type = BotType.SpaceShip;
    public BotState currentState = BotState.RandomMovement;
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

    [Header("Start Movement Settings")]
    [SerializeField] private float _startMoveDistance = 3f;
    [SerializeField] private float _startMoveSpeed = 3f;
    private Vector3 dirStartMove = Vector3.up; 
    private Vector3 _startMoveTarget;
    private bool _startMoveInitialized;

    void Start()
    {
        if (moveScript != null)
        {
            centerPoint = moveScript.centerPoint;
        }        
    }
    void OnEnable()
    {
        if (type == BotType.Alien)
        {
            circleCollider.radius = 50f;
            StartCoroutine(ScaleRadiusToDefeat());
            currentState = BotState.StartMoveMent;
            _startMoveInitialized = false;
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(currentState == BotState.StartMoveMent) return;
        if (other.CompareTag(Constant.TAG_AirSpace1) || other.CompareTag(Tags.Alien))
        {
            if (type == BotType.SpaceShip || !isTargetingPlayer)
            {
                ShootTarget target = Cache.GetShootTargetCollider(other);
                if (target.hostAlien != null && shootTarget.hostAlien != null && target.hostAlien.myFamily == shootTarget.hostAlien.myFamily)
                    return;
                else
                {
                    attackScript.SetTarget(other.transform);
                    currentTarget = other.transform;
                    SwitchToFollowEnemy();
                }
            }
        }

        if (other.CompareTag(Tags.Planet) || other.CompareTag(Tags.Player))
        {
            if (type == BotType.Alien && other.CompareTag(Tags.Player))
            {
                Character tg = Cache.GetCharacterCollider(other);
                if (tg != null)
                {
                    if (shootTarget.hostAlien != null && tg.myFamily == shootTarget.hostAlien.myFamily) return;
                    else
                    {
                        attackScript.SetTarget(tg.transform);
                        currentTarget = tg.transform;
                        isTargetingPlayer = true;
                        playerTargetTime = Time.time;
                        SwitchToFollowEnemy();
                    }
                }
            }
            else if (type == BotType.SpaceShip || !isTargetingPlayer)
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

        if (other.CompareTag(Tags.Entity))
        {
            if (type == BotType.SpaceShip || !isTargetingPlayer)
            {
                attackScript.SetTarget(other.transform);
                currentTarget = other.transform;
                SwitchToFollowEnemy();
            }
            else if (type == BotType.Alien)
                SwitchToRandomMovement();
        }
    }

    void Update()
    {
        switch (currentState)
        {
            case BotState.StartMoveMent:
                HandleStartMovement();
                break;
            case BotState.RandomMovement:
                moveScript.enabled = true;
                attackScript.enabled = false;
                CheckDistanceToCenterPoint();
                break;
            case BotState.FollowEnemy:
                moveScript.enabled = false;
                attackScript.enabled = true;
                CheckDistanceToCenterPoint();
                if (currentTarget == null || !currentTarget.gameObject.activeInHierarchy)
                {
                    SwitchToRandomMovement();
                }
                break;
            case BotState.ReturnToCenter:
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

    void SwitchToFollowEnemy()
    {
        currentState = BotState.FollowEnemy;
    }

    void SwitchToRandomMovement()
    {
        currentState = BotState.RandomMovement;
    }

    void SwitchToReturnToCenter()
    {
        currentState = BotState.ReturnToCenter;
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
    public void SetStartDirection(Vector2 dir)
    {
        if (dir == Vector2.zero)
            return;

        dirStartMove = dir.normalized;
    }

    private void HandleStartMovement()
    {
        if (type != BotType.Alien)
        {
            SwitchToRandomMovement();
            return;
        }
        if (moveScript != null) moveScript.enabled = false;
        if (attackScript != null) attackScript.enabled = false;

        if (!_startMoveInitialized)
        {
            var startDir = dirStartMove == Vector3.zero
                ? Vector3.up
                : dirStartMove.normalized;

            _startMoveTarget = transform.position + startDir * _startMoveDistance;
            _startMoveInitialized = true;
            transform.LookAt2D(_startMoveTarget);
        }

        Vector3 toTarget = _startMoveTarget - transform.position;

        if (toTarget.sqrMagnitude <= 0.05f * 0.05f)
        {
            rb.linearVelocity = Vector2.zero;
            velocity = Vector2.zero;
            externalVelocity = Vector2.zero;

            _startMoveInitialized = false;
            SwitchToRandomMovement();
            return;
        }

        Vector2 dir = toTarget.normalized;
        velocity = dir * _startMoveSpeed;
        mainVelocity = velocity + externalVelocity;
        rb.linearVelocity = mainVelocity;
    }

}
