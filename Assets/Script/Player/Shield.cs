using Solar;
using System.Collections;
using UnityEngine;

public class Shield : MonoBehaviour
{
    [SerializeField] private AbilityAsteroidBelt _statsConfig;
    [SerializeField] private GameObject ShieldObject;
    //[SerializeField] private float TimeToFullRecharge = 10f;
    [SerializeField] private float TimePlanetNotAllowTakeDam = 5f;
    [SerializeField] private Character character;

    [Header("Increase shield speed: add x unit into shield persecond")]
    [SerializeField] private float unitPerSecond = 5f;

    public float ShieldPlanet;
    public float MaxShield = 0f;
    public bool TakeDamage;

    private float lastDamageTime, rechargeRate;
    private bool isRecharging;
    private Coroutine rechargeCoroutine;

    private float shieldRecoverFactor = 1f;
    private float maxShieldFactor = 1f;

    private InGamePanel inGamePanel;

    //Buff
    [SerializeField] private float shieldCooldown = 8f;
    [SerializeField] private float count = 0f;
    public bool isShieldBroken;
    public float shieldBrokenTime;
    private bool firstTimeGain = false;

    private bool HasAbility()
    {
        if (!character.isPlayer || 
            _statsConfig == null || 
            character.isDead || 
            !StageSystem.isGameRunning)
            return false;

        Player player = character as Player;
        if (player == null)
            return false;

        return _statsConfig.HasAbility();
    }

    private void Start()
    {
        inGamePanel = HUDSystem.Instance.GetActivePanel<InGamePanel>();

        if (character.isPlayer)
        {
            //character.onSatteliteChange += MaxShieldUpdate;

            (int statValue, _) = StatToUpgradeTypes.shieldPower.GetStatValue();
            if (statValue != -1) maxShieldFactor = statValue / 100f;

            MaxShield = Mathf.RoundToInt(_statsConfig.baseHP * maxShieldFactor);
        }

        ShieldPlanet = 0;
        //MaxShield = 0;
        TakeDamage = false;
        lastDamageTime = 0f;
        isRecharging = false;
        if (character.isPlayer) ShieldUIUpdate();
    }

    private void OnDisable()
    {
        //character.onSatteliteChange -= MaxShieldUpdate;
    }

    private void Update()
    {

        //if (character.isDead || !StageSystem.isGameRunning)
        //    return;
        //if (character.isPlayer) ShieldUIUpdate();

        #region OLD CODE

        //if (character.characterType != CharacterType.LifePlanet)
        //{
        //    ShieldPlanet = 0;
        //    TakeDamage = false;
        //    lastDamageTime = 0f;
        //    isRecharging = false;

        //    if (rechargeCoroutine != null)
        //    {
        //        StopCoroutine(rechargeCoroutine);
        //    }
        //}

        //if (ShieldPlanet >= 0 && character.characterType == CharacterType.LifePlanet && character.EvolutionDone)
        //{
        //    if (ShieldObject != null)
        //        ShieldObject.SetActive(true);
        //}
        //else if (ShieldPlanet < 0 || character.characterType != CharacterType.LifePlanet || !character.EvolutionDone)
        //{
        //    if (ShieldObject != null)
        //        ShieldObject.SetActive(false);
        //}

        #endregion

        

        //ShieldLoop();

        //HandleShieldRecharge();

    }

    public void CaculateStatsByLevel(int level)
    {
        float hpMultiplier = 0f;
        float cooldownReduction = 0f;

        switch (level)
        {
            case 1:
                break;
            case 2:
                cooldownReduction += 2f;
                break;
            case 3:
                hpMultiplier += 3f;
                break;
            case 4:
                hpMultiplier += 5f;
                break;
            case 5:
                cooldownReduction += 3f;
                break;
        }

        //shieldBuffMaxHP = Mathf.RoundToInt(_statsConfig.baseHP + hpMultiplier);
        shieldCooldown = Mathf.Max(0.5f, _statsConfig.baseCooldown - cooldownReduction);

        MaxShield += hpMultiplier;
        //if (!firstTimeGain)
        //{
        //    count = 0;
        //    isShieldBroken = true;
        //    firstTimeGain = true;
        //}

        //if (rechargeCoroutine != null)
        //{
        //    StopCoroutine(rechargeCoroutine);
        //    rechargeCoroutine = null;
        //}

        //if (ShieldObject != null)
        //    ShieldObject.SetActive(false);
        TriggerAbility();
    }

    private Coroutine _activeCoroutine = null;

    private void TriggerAbility()
    {
        if (!HasAbility()) return;

        if (_activeCoroutine != null) return;

        _activeCoroutine = StartCoroutine(ShieldLoop());
    }

    private IEnumerator ShieldLoop()
    {
        while (true)
        {
            yield return StartCoroutine(ActiveShield());

            yield return new WaitUntil(() => isShieldBroken);

            yield return new WaitForSeconds(shieldCooldown);

            isShieldBroken = false;
        }

        //count -= Time.deltaTime;
        

        //if (ShieldPlanet > 0)
        //{
        //    if (ShieldObject != null)
        //        ShieldObject.SetActive(true);
        //}
        //else
        //{
        //    if (ShieldObject != null)
        //        ShieldObject.SetActive(false);
        //}
    }

    private IEnumerator ActiveShield()
    {
        ShieldPlanet = MaxShield;
        lastDamageTime = Time.time;
        if (ShieldObject != null)
            ShieldObject.SetActive(true);
        if (character.isPlayer) ShieldUIUpdate();

        while (!isShieldBroken)
        {
            HandleShieldRecharge();
            yield return null;
        }

        if (ShieldObject != null)
            ShieldObject.SetActive(false);

        if (rechargeCoroutine != null)
        {
            StopCoroutine(rechargeCoroutine);
            rechargeCoroutine = null;
        }

        isRecharging = false;
    }

    private void HandleShieldRecharge()
    {
        //if (character.EvolutionDone)
        //{
        //    if (!isRecharging && Time.time - lastDamageTime >= TimePlanetNotAllowTakeDam)
        //    {
        //        rechargeCoroutine = StartCoroutine(WaitAndRecharge());
        //    }
        //}
        if (isShieldBroken) return;
        if (ShieldPlanet <= 0) return;

        if (!isRecharging && 
            Time.time - lastDamageTime >= TimePlanetNotAllowTakeDam && 
            MaxShield > 0 && 
            rechargeCoroutine == null)
        {
            rechargeCoroutine = StartCoroutine(WaitAndRecharge());
        }
    }

    private IEnumerator WaitAndRecharge()
    {
        isRecharging = true;

        while (Time.time - lastDamageTime < TimePlanetNotAllowTakeDam)
        {
            yield return null;
        }

        if (character.isPlayer)
        {
            (int statValue, _) = StatToUpgradeTypes.shieldRecoverRate.GetStatValue();
            if (statValue != -1) shieldRecoverFactor = statValue / 100f;
        }

        //rechargeRate = MaxShield / TimeToFullRecharge * shieldRecoverFactor;
        rechargeRate = unitPerSecond * shieldRecoverFactor;
        while (ShieldPlanet < MaxShield)
        {
            ShieldPlanet += rechargeRate * Time.deltaTime;
            if (ShieldPlanet > MaxShield)
            {
                ShieldPlanet = MaxShield;
            }
            if (character.isPlayer) ShieldUIUpdate();
            yield return null;
        }

        isRecharging = false;
    }

    // Update shield everytime a sattelite is added, destroyed, consumed, leveling up by invoking onSatteliteChange action
    //public void MaxShieldUpdate()
    //{
    //    // Only update shield if asteroidBeltAbility is present
    //    if (!HasAsteroidBeltAbility())
    //    {
    //        MaxShield = 0;
    //        ShieldPlanet = 0;
    //        return;
    //    }

    //    float maxShieldValue = 0;

    //    foreach (Character sattelite in character.listSatellites)
    //    {
    //        // if the sattelites have level then use "switch case" on level of the sattelite to increase max shield
    //        switch (sattelite.LevelStatIndex)
    //        {
    //            case 2: maxShieldValue += 100; break; // planet lv 3
    //            case 3: maxShieldValue += 150; break; // planet lv 4
    //            case 4: maxShieldValue += 200; break; // planet lv 5
    //        }
    //    }
    //    MaxShield = maxShieldValue * maxShieldFactor;
    //    if (ShieldPlanet > MaxShield) ShieldPlanet = MaxShield;
    //}

    private void ShieldUIUpdate()
    {
        string shieldFillTxt = MaxShield > 0 ? $"{(int)ShieldPlanet}/{MaxShield}" : "Level up sattelites for shield!";
        inGamePanel?.ShiedBarUpdate(MaxShield > 0 ? ShieldPlanet / MaxShield : 0, shieldFillTxt);
    }

    public void ShieldTakeDamage(float dmgValue)
    {
        if (!HasAbility() || isShieldBroken)
            return;

        TakeDamage = true;
        ShieldPlanet -= dmgValue;
        lastDamageTime = Time.time;

        if (ShieldPlanet <= 0)
        {
            ShieldPlanet = 0;
            count = shieldCooldown;
            isShieldBroken = true;
        }

        if (rechargeCoroutine != null)
        {
            StopCoroutine(rechargeCoroutine);
            rechargeCoroutine = null;
        }

        if (character.isPlayer) ShieldUIUpdate();
    }
}