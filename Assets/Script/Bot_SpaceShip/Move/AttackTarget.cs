using System.Collections;
using UnityEngine;

public class AttackTarget : MonoBehaviour
{
    private Transform target;
    private Vector2 currentDirection;
    private float moveSpeed = 1.5f;
    private float rotationSpeed = 50f;
    private bool stopFollow = false;
    public Vector2 velocity;
    public Vector2 externalVelocity;
    public Vector2 mainVelocity;
    private ShootTarget shootTarget;

    void Start()
    {
        externalVelocity = Vector2.zero;
        shootTarget = GetComponent<ShootTarget>();
        if(shootTarget != null)
        {
            moveSpeed = shootTarget.data.moveSpeed;
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    void Update()
    {
        if (target != null && !stopFollow)
        {
            MoveTowardsTarget();
        }
        mainVelocity = velocity + externalVelocity;
        transform.position += (Vector3)mainVelocity * Time.deltaTime;
    }

    void MoveTowardsTarget()
    {
        Vector2 targetDirection = ((Vector2)target.position - (Vector2)transform.position).normalized;
        currentDirection = Vector2.Lerp(currentDirection, targetDirection, Time.deltaTime * moveSpeed);
        velocity = currentDirection * moveSpeed;

        float angle = Mathf.Atan2(currentDirection.y, currentDirection.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle - 90));
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
    }

    public void AvoidObstacle()
    {
        stopFollow = true;

        if (gameObject.activeSelf)
            StartCoroutine(StopFollowTime(1.5f));

        float angleRandom = Random.value > 0.5f ? 60 : -60;
        currentDirection = Quaternion.Euler(0, 0, angleRandom) * currentDirection;
        velocity = currentDirection * moveSpeed;

        float angle = Mathf.Atan2(currentDirection.y, currentDirection.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle - 90));
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
    }

    private IEnumerator StopFollowTime(float time)
    {
        yield return new WaitForSeconds(time);
        stopFollow = false;
    }
}