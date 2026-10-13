using UnityEngine;

public class RandomMovement : MonoBehaviour
{
    [SerializeField] private float wanderRadius = 5f;
    public float moveSpeed;
    [SerializeField] private float rotationSpeed = 50f;
    private bool isAvoidingObstacle = false;
    private float avoidDuration = 1f;
    private float avoidTime = 0f;
    private Vector2 avoidDirection, randomDirection, currentDirection, targetPosition;
    private float randomAngle, angleRandom, angle;
    public Vector2 velocity;
    public Vector2 externalVelocity;
    public Vector2 mainVelocity;

    public enum AirSpaceType
    {
        Fighter = 0,
        Cruiser = 1,
        MissileBoat = 2,
    };

    public AirSpaceType type;
    [HideInInspector] public Transform centerPoint;

    void OnEnable()
    {
        SetRandomTargetPosition();
        externalVelocity = Vector2.zero;
    }

    void Update()
    {
        if (isAvoidingObstacle)
            AvoidingMovement();
        else
            Move();

        mainVelocity = velocity + externalVelocity;
        transform.position += (Vector3)mainVelocity * Time.deltaTime;
    }

    void SetRandomTargetPosition(Transform hostTransform = null)
    {
        if (centerPoint == null)
        {
            randomAngle = Random.Range(0f, 360f);
            randomDirection = new Vector2(Mathf.Cos(randomAngle * Mathf.Deg2Rad), Mathf.Sin(randomAngle * Mathf.Deg2Rad));
            targetPosition = hostTransform == null ? (Vector2)transform.position + randomDirection * wanderRadius
                                                   : (Vector2)hostTransform.position + randomDirection * wanderRadius;
        }
        else
        {
            randomDirection = Random.insideUnitCircle * wanderRadius;
            targetPosition = (Vector2)centerPoint.position + randomDirection;
        }
    }

    private void Move()
    {
        Vector2 targetDirection = (targetPosition - (Vector2)transform.position).normalized;
        currentDirection = Vector2.Lerp(currentDirection, targetDirection, Time.deltaTime * moveSpeed);
        velocity = currentDirection * moveSpeed;

        angle = Mathf.Atan2(currentDirection.y, currentDirection.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle - 90));
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);

        if (Vector2.Distance(transform.position, targetPosition) < 0.5f)
        {
            SetRandomTargetPosition();
        }
    }

    public void SetCenterPoint(Transform newCenterPoint)
    {
        centerPoint = newCenterPoint;
    }

    public void AvoidObstacle()
    {
        if (!isAvoidingObstacle)
        {
            isAvoidingObstacle = true;
            avoidTime = 0f;
            angleRandom = Random.value > 0.5f ? Random.Range(60, 135) : Random.Range(-60, -135);
            avoidDirection = Quaternion.Euler(0, 0, angleRandom) * currentDirection;
        }
    }

    void AvoidingMovement()
    {
        avoidTime += Time.deltaTime;
        if (avoidTime < avoidDuration)
        {
            currentDirection = Vector2.Lerp(currentDirection, avoidDirection, Time.deltaTime * rotationSpeed);
            velocity = currentDirection * moveSpeed;

            angle = Mathf.Atan2(currentDirection.y, currentDirection.x) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle - 90));
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
        }
        else
        {
            isAvoidingObstacle = false;
            SetRandomTargetPosition();
        }
    }
}