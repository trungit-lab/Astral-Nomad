using System.Collections.Generic;
using UnityEngine;

public class LogicMassDamage : MonoBehaviour
{
    public static LogicMassDamage instance;

    [SerializeField] private int MeteoroidDamage = 2;
    [SerializeField] private int AsteroidDamage = 4;
    [SerializeField] private int PlanetDamage = 8;
    [SerializeField] private int LifePlanetDamage = 16;
    [SerializeField] private int GasGiantDamage = 32;
    [SerializeField] private int StarDamage = 64;
    [SerializeField] private int NeutronDamage = 128;

    private SaveState saveState;
    private float dmgResistance = 0;

    private void Start()
    {
        instance = this;

        // Calculate mass gained factor based on upgrade level of mass gained
        // dmg resistance = 5 means the player only takes 95% of the original damage
        saveState = SaveManager.Instance.save;
        //dmgResistance = DataFields.upgradeStats[StatToUpgradeTypes.dmgResistance][saveState.dmgResistanceUpgradeLv];
    }

    public void OnDamage(Character c1, Character c2,int _dmg = 0)
    {
        if (c1.characterType == CharacterType.LifePlanet)
        {
            Shield shield = c1.gameObject.GetComponent<Shield>();
            if (shield.ShieldPlanet >= 1.0f)
            {
                logicMass(ref shield.ShieldPlanet, c2);
                shield.TakeDamage = true;
            } else
            {
                // LifePlanet without shield: damage HP
                if (null == c1.stats || c2.stats == null)
                    return;
                    
                float harness = c1.stats.hardness == 0 ? 100 : c1.stats.hardness;
                float damage = _dmg == 0 ? c2.stats.baseCollisionDamage * harness / 100 : _dmg;
                c1.TakeDamage(damage);
            }
        } else
        {
            // Check shield before damage
            if (c1.isPlayer)
            {
                Shield playerShield = c1.gameObject.GetComponent<Shield>();
                if (playerShield != null && playerShield.ShieldPlanet >= 1.0f)
                {
                    playerShield.ShieldTakeDamage(c2.stats.baseCollisionDamage);
                    return;
                }
            }

            // get Dmg resist upgrade value before damage calculation
            (int statValue, _) = StatToUpgradeTypes.dmgResistance.GetStatValue();
            if (statValue != -1) dmgResistance = statValue;

            if (null == c1.stats || c2.stats == null)
                return;

            float harness = c1.stats.hardness == 0 ? 100 : c1.stats.hardness;
            float damage = _dmg == 0 ? (c1.isPlayer 
                ? Mathf.Max(0, c2.stats.baseCollisionDamage * (harness - dmgResistance) / 100)
                : c2.stats.baseCollisionDamage * harness / 100) : _dmg;

            // Damage HP instead of mass
            if (damage > 0)
            {
                c1.TakeDamage(damage);
            }
        }

        if (c1.isPlayer || c2.isPlayer)
            c1.CountPlayerKill(c2);
    }

    // Shield loss of a shielded LifePlanet depends on what hits it; other colliders use their collision damage.
    private void logicMass(ref float target, Character c)
    {
        float loss;
        switch (c.characterType)
        {
            case CharacterType.Meteoroid: loss = MeteoroidDamage; break;
            case CharacterType.Asteroid: loss = AsteroidDamage; break;
            case CharacterType.Planet: loss = PlanetDamage; break;
            case CharacterType.LifePlanet: loss = LifePlanetDamage; break;
            case CharacterType.GasGiant: loss = GasGiantDamage; break;
            case CharacterType.Star: loss = StarDamage; break;
            case CharacterType.NeutronStar: loss = NeutronDamage; break;
            default: loss = c.stats != null ? c.stats.baseCollisionDamage : 0f; break;
        }
        target = Mathf.Max(0f, target - loss);
    }

    public void SetDmgResistance(float value)
    {
        dmgResistance = value;
    }
}