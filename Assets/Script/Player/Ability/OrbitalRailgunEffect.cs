using Solar;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class OrbitalRailgunEffect : MonoBehaviour
{
    [SerializeField] private AbilityOrbitalRailgun _statsConfig;

    [Header("Visual")]
    [SerializeField] private GameObject laserVisual;

    private Player player;
    public float currentLength;
    public int currentDamage;
    public float cooldownTimer;
    public float durationTimer;

    private BoxCollider2D damageCollider;
    private Coroutine _triggerCoroutine = null;

    private void Awake()
    {
        player = GameManager.instance.Player;
        damageCollider = GetComponent<BoxCollider2D>();
    }

    private void OnEnable()
    {
        EndLaser();
    }

    private void OnDisable()
    {
        EndLaser();

        if (_triggerCoroutine != null)
        {
            StopCoroutine(_triggerCoroutine);
            _triggerCoroutine = null;
        }

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!damageCollider.enabled) return;

        if (other.CompareTag(Tags.Alien) || other.CompareTag(Tags.Planet))
        {
            Character target = other.GetComponent<Character>();
            if (target == null ||
                target == player ||
                player.listSatellites.Contains(target) ||
                target.myFamily == player.myFamily)
                return;

            target.TakeDamage(currentDamage);
            //damagedTargets.Add(target);
        }
    }

    //private void OnTriggerStay2D(Collider2D other)
    //{
    //    OnTriggerEnter2D(other);
    //}

    public void CaculateStatsByLevel(int level)
    {
        float rangeMultiplier = 1f;
        float damageMultiplier = 1f;
        float cooldownReduction = 0f;
        float durationIncrease = 0f;

        switch (level)
        {
            case 0:
                break;
            case 1:
                break;
            case 2:
                rangeMultiplier += 0.1f;
                damageMultiplier += 0.1f;
                break;
            case 3:
                durationIncrease += 2f;
                break;
            case 4:
                cooldownReduction += 1f;
                break;
            case 5:
                rangeMultiplier += 0.2f;
                damageMultiplier += 0.2f;
                break;
        }

        currentLength = _statsConfig.baseLength * rangeMultiplier;
        currentDamage = Mathf.RoundToInt(_statsConfig.baseDamage * damageMultiplier);
        cooldownTimer = Mathf.Max(0.5f, _statsConfig.baseCooldown - cooldownReduction);
        durationTimer = _statsConfig.baseDuration + durationIncrease;

        TriggerAbility();
    }

    private void TriggerAbility()
    {
        if (player == null ||
            player.isDead ||
            !StageSystem.isGameRunning ||
            !_statsConfig.HasAbility())
            return;

        //if (onFiring) return;
        if (_triggerCoroutine != null) return;

        _triggerCoroutine = StartCoroutine(LaserLoop());
    }

    private IEnumerator LaserLoop()
    {
        while (true)
        {
            if (GameManager.instance.Player.isDead)
            {
                EndLaser();
                yield break;
            }

            yield return StartCoroutine(FireLaser());

            yield return new WaitForSeconds(cooldownTimer);
        }
    }


    private IEnumerator FireLaser()
    {
        damageCollider.enabled = true;
        laserVisual.SetActive(true);
        AudioManager.instance?.PlaySFX(Tags.Laser, player.gameObject);

        laserVisual.transform.localScale = new Vector3(currentLength, laserVisual.transform.localScale.y, laserVisual.transform.localScale.z);
        laserVisual.transform.localPosition = new Vector3(currentLength / 1.9f, laserVisual.transform.localPosition.y, laserVisual.transform.localPosition.z);

        damageCollider.size = new Vector3(currentLength, damageCollider.size.y);
        damageCollider.offset = new Vector3(currentLength / 1.9f, damageCollider.offset.y);

        float count = durationTimer;

        while (count > 0)
        {
            var dir = this.transform.position - player.transform.position;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(new Vector3(0,0, angle));
            count -= Time.deltaTime;
            yield return null;
        }

        damageCollider.enabled = false;
        laserVisual.SetActive(false);
    }


    private void EndLaser()
    {
        if (damageCollider != null)
            damageCollider.enabled = false;
        if (laserVisual != null)
            laserVisual.SetActive(false);
    }
}

