using UnityEngine;

public class SolarLaserBullet : MonoBehaviour
{
    [SerializeField] private BoxCollider2D _boxCollider;
    [SerializeField] private float knockbackForce = 5f;
    float collisionCooldown = 1f;
    float collisionTimer;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(Tags.Player))
            return;

        var player = other.GetComponent<Player>();
        if (player == null)
            return;

        player.TakeDamage(10f);
        Vector2 playerPos = player.tf.position;
        Vector2 hitPos = other.ClosestPoint(transform.position);
        Vector2 dir = (playerPos - hitPos).normalized;
        player.velocity += dir * knockbackForce;
        VfxManager.instance.CrashVfx(hitPos,Quaternion.identity);
    }
    void OnTriggerStay2D(Collider2D collision)
    {
        if (!collision.CompareTag(Tags.Player))
            return;
        collisionTimer -= Time.deltaTime;
        if (collisionTimer > 0f)
            return;
        var player = collision.GetComponent<Player>();
        if (player == null)
            return;

        player.TakeDamage(10f);
        Vector2 playerPos = player.tf.position;
        Vector2 hitPos = collision.ClosestPoint(transform.position);
        Vector2 dir = (playerPos - hitPos).normalized;
        player.velocity += dir * knockbackForce;
        collisionTimer = collisionCooldown;
        VfxManager.instance.CrashVfx(hitPos,Quaternion.identity);
    }
}

