using Solar;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class SolarFlareEffect : MonoBehaviour
{
    [Header("Base Settings")]
    [SerializeField] private AbilitySolarFlare _statsConfig;

    [Header("Visual")]
    [SerializeField] private GameObject fireRingPrefab;
    [SerializeField] float expandTime = 10f;

    private Player player;
    private float counter = 0;
    private float currentRadius;
    private int currentDamage;
    private float cooldownTimer;
    
    private CircleCollider2D damageCollider;
    private Coroutine _triggerCoroutine = null;
    public List<Character> damagedTargets = new();

    private void Awake()
    {
        player = GameManager.instance.Player;
        damageCollider = GetComponent<CircleCollider2D>();
    }

    private void Update()
    {
        //TriggerAbility();
    }

    private void OnDisable()
    {
        EndFireRing();

        if(_triggerCoroutine != null)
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
                target.myFamily == player.myFamily || 
                damagedTargets.Contains(target)) 
                return;

            target.TakeDamage(currentDamage);
            damagedTargets.Add(target);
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

        switch (level)
        {
            case 1:
                break;
            case 2:
                rangeMultiplier += 0.1f;
                break;
            case 3:
                cooldownReduction += 0.5f;
                break;
            case 4:
                rangeMultiplier += 0.1f;
                break;
            case 5:
                rangeMultiplier += 0.1f;
                damageMultiplier += 0.1f;
                break;
        }

        currentRadius = _statsConfig.baseRadius * rangeMultiplier;
        currentDamage = Mathf.RoundToInt(_statsConfig.baseDamage * damageMultiplier);
        cooldownTimer = Mathf.Max(0.5f, _statsConfig.baseCooldown - cooldownReduction);

        TriggerAbility();
    }

    private void TriggerAbility()
    {
        if (player == null || 
            player.isDead ||
            !StageSystem.isGameRunning ||
            !_statsConfig.HasAbility())
            return;

        //counter -= Time.deltaTime;

        //if (counter <= 0f)
        //{
        //    if (_triggerCoroutine != null)
        //    {
        //        StopCoroutine(_triggerCoroutine);
        //        _triggerCoroutine = null;
        //    }

        //    if (_triggerCoroutine == null) _triggerCoroutine = StartCoroutine(ExpandAndContract());
        //    counter = cooldownTimer;
        //}

        if (_triggerCoroutine != null) return;

        _triggerCoroutine = StartCoroutine(FlareLoop());
    }

    private IEnumerator FlareLoop()
    {
        while (true)
        {
            if(GameManager.instance.Player.isDead)
            {
                EndFireRing();
                yield break;
            }

            yield return StartCoroutine(ExpandAndContract());

            yield return new WaitForSeconds(cooldownTimer);
        }
    }


    private IEnumerator ExpandAndContract()
    {
        damagedTargets.Clear();
        damageCollider.enabled = true;
        fireRingPrefab.SetActive(true);

        float elapsed = 0f;
        Vector3 startScale = Vector3.zero;
        Vector3 targetScale = Vector3.one * currentRadius;

        transform.localScale = startScale;

        while (elapsed < _statsConfig.baseCooldown)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / _statsConfig.baseCooldown;
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            yield return null;
        }

        transform.localScale = targetScale;

        damageCollider.enabled = false;
        fireRingPrefab.SetActive(false);
    }

    private void EndFireRing()
    {
        if (damageCollider != null)
            damageCollider.enabled = false;
        if (fireRingPrefab != null)
            fireRingPrefab.SetActive(false);
    }

    //private void OnDrawGizmos()
    //{
    //    Gizmos.color = Color.red;
    //    Gizmos.DrawWireSphere(transform.position, transform.localScale.z * 0.47f);
    //}
}

