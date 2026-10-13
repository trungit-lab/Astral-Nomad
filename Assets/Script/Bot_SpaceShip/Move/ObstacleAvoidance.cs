using System.Collections;
using UnityEngine;

public class ObstacleAvoidance : MonoBehaviour
{
    private RandomMovement parentRandomMovement;
    private AttackTarget parentAttackTarget;
    private float lastAvoidTime;
    private bool isInvincible = true;
    [SerializeField] private float invincibilityDuration = 1f; // Thời gian bất tử
    [SerializeField] private float avoidCooldown = 2f;
    [SerializeField] private ShootTarget parentShootTarget;

    void Start()
    {
        StartCoroutine(InvincibilityCoroutine());
        parentRandomMovement = GetComponentInParent<RandomMovement>();
        parentAttackTarget = GetComponentInParent<AttackTarget>();
        lastAvoidTime = -avoidCooldown;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Character character = collision.GetComponent<Character>();
        ShootTarget tg = collision.GetComponent<ShootTarget>();
        AlienEntity alienEntity = collision.GetComponent<AlienEntity>();

        if (!isInvincible)
        {
            if (tg != null && tg.hostAlien != null && parentShootTarget.hostAlien != null && tg.hostAlien == parentShootTarget.hostAlien) return;

            if (character != null || (tg != null && Time.time >= lastAvoidTime + avoidCooldown) || alienEntity != null)
            {
                if (parentRandomMovement != null)
                    parentRandomMovement.AvoidObstacle();

                if (parentAttackTarget != null)
                    parentAttackTarget.AvoidObstacle();

                lastAvoidTime = Time.time;
            }
        }
    }

    private IEnumerator InvincibilityCoroutine()
    {
        yield return new WaitForSeconds(invincibilityDuration);
        isInvincible = false;
    }
}
