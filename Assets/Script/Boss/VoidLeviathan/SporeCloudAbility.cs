using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SporeCloudAbility : MonoBehaviour, IBossAbility
{
    [Header("Cloud Timing")]
    [SerializeField] private float sprayDuration = 3.0f;      // track time before spawn
    [SerializeField] private float persistDuration = 15.0f;    // cloud lifetime after spawn
    [SerializeField] private float waitBeforeCast = 1.0f;      // delay before cast (not used)

    [Header("Cloud Size")]
    [SerializeField] private float startRadius = 0.5f;
    [SerializeField] private float targetRadius = 6.0f;
    [SerializeField] private float rampDuration = 0.5f;        // collider growth time

    [Header("Damage")]
    [SerializeField] private float damagePerSecond = 10.0f;
    [SerializeField] private float tickInterval = 0.5f;

    [Header("Limits")]
    [SerializeField] private int maxClouds = 3;
    public bool Castable => s_activeClouds < maxClouds;

    [Header("Prefab")]
    [SerializeField] private SporeCloudInstance cloudPrefab;   // root A with collider child + particle child

    [Header("Tracking Indicator")]
    [SerializeField] private Transform trackingIndicator;      // red circle following player during cast
    [SerializeField] private float indicatorZ = 0f;
    [SerializeField] private Transform model;
    private VoidLeviathanBoss _voidLeviathanBoss;

    private Character _spawner;
    private static int s_activeClouds;

    public void InitSpawner(Character spawner)
    {
        _spawner = spawner;
        _voidLeviathanBoss = _spawner.GetComponent<VoidLeviathanBoss>();
    }

    public IEnumerator DoAction()
    {
        if (!Castable || cloudPrefab == null)
        {
            yield break;
        }

        var spawnerRb = _spawner != null ? _spawner.GetComponent<Rigidbody2D>() : null;
        var originalConstraints = spawnerRb != null ? spawnerRb.constraints : RigidbodyConstraints2D.None;
        if (spawnerRb != null)
        {
            spawnerRb.linearVelocity = Vector2.zero;
            spawnerRb.angularVelocity = 0f;
            spawnerRb.constraints = RigidbodyConstraints2D.FreezeAll;
        }

        Transform player = FindPlayerTransform();
        if (player == null)
        {
            if (spawnerRb != null) spawnerRb.constraints = originalConstraints;
            yield break;
        }

        Vector3 finalSpawnPos = transform.position;

        // Detach indicator to avoid inheriting parent transform noise
        Transform originalParent = null;
        if (trackingIndicator != null)
        {
            originalParent = trackingIndicator.parent;
            trackingIndicator.SetParent(null, true); // world-space

            var targetPos = new Vector3(player.position.x, player.position.y, indicatorZ);
            trackingIndicator.position = targetPos;

            trackingIndicator.gameObject.SetActive(true);
        }

        float castT = 0f;
        Vector3 velocity = Vector3.zero; // for SmoothDamp
        const float smoothTime = 0.05f;

        while (castT < sprayDuration)
        {
            castT += Time.deltaTime;

            if (trackingIndicator != null)
            {
                // Follow player precisely in world-space
                var targetPos = new Vector3(player.position.x, player.position.y, indicatorZ);
                // If you want zero smoothing, assign directly:
                // trackingIndicator.position = targetPos;
                trackingIndicator.position = Vector3.SmoothDamp(trackingIndicator.position, targetPos, ref velocity, smoothTime);
                finalSpawnPos = trackingIndicator.position;
                Vector2 dir = (Vector2)finalSpawnPos - (Vector2)_spawner.transform.position;
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

                model.transform.rotation =
                    Quaternion.Euler(0f, 0f, angle + 90f);

            }

            yield return null;
        }
        _voidLeviathanBoss.ChangeState(AnimationState.Attack_2);
        //wait for a brief moment before cast
        yield return new WaitForSeconds(waitBeforeCast);

        if (trackingIndicator != null)
        {
            trackingIndicator.gameObject.SetActive(false);
            // Restore original parent after tracking (optional)
            trackingIndicator.SetParent(originalParent, true);
        }

        // Spawn a separate cloud instance at the indicator position
        var cloud = Instantiate(cloudPrefab, finalSpawnPos, Quaternion.identity);
        cloud.gameObject.SetActive(true);
        s_activeClouds++;

        cloud.Initialize(new SporeCloudInstance.Config
        {
            startRadius = startRadius,
            targetRadius = targetRadius,
            rampDuration = rampDuration,
            persistDuration = persistDuration,
            damagePerSecond = damagePerSecond,
            tickInterval = tickInterval,
            onDestroyed = () => { s_activeClouds = Mathf.Max(0, s_activeClouds - 1); }
        });

        if (spawnerRb != null)
        {
            spawnerRb.constraints = originalConstraints;
        }
    }

    private Transform FindPlayerTransform()
    {
        var player = GameObject.FindWithTag("Player");
        if (player != null) return player.transform;

        var ch = FindObjectOfType<Player>();
        return ch != null ? ch.transform : null;
    }
}
