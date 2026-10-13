using UnityEngine;

public class LogicPointAbsore : MonoBehaviour
{
    public static LogicPointAbsore instance;

    private SaveState saveState;
    private float massGainedFactor = 1;

    #region OLD CODE
    // [SerializeField] private int Meteoroid = 2;
    // [SerializeField] private int Meteoroid2 = 6;
    // [SerializeField] private int Asteroid = 4;
    // [SerializeField] private int Asteroid2 = 12;
    // [SerializeField] private int Planet = 24;
    // [SerializeField] private int LifePlanet = 72;
    // [SerializeField] private int GasGiant = 108;
    // [SerializeField] private int Star = 324;
    // [SerializeField] private int Neutron = 1000;
    // [SerializeField] private int BlackHole = 10000;
    // public int totalPoint;
    #endregion

    private void Start()
    {
        instance = this;

        // Calculate mass gained factor based on upgrade level of mass gained
        saveState = SaveManager.Instance.save;
        //massGainedFactor = DataFields.upgradeStats[StatToUpgradeTypes.massGained][saveState.massGainedUpgradeLv] / 100f;
    }

    public void AddPoint(Character c1, Character c2)
    {
        // Gaining mass
        (int statValue, _) = StatToUpgradeTypes.massGained.GetStatValue();
        if (statValue != -1) massGainedFactor = statValue / 100f;
        int newMass = (int)(c2.stats.baseCollisionDamage * massGainedFactor);

        if(c1 is Player player) player.GainNewMass(newMass);

        GameManager.instance.OnGainExp?.Invoke();
        GameManager.instance.Player.UpdatePlanetsUI(newMass);
        
        // Collecting Dark Matter (collected dark matter = origin gained mass)
        //CollectedResourcesManager.instance.CollectingDarkMatter(Mathf.RoundToInt(c2.stats.darkMatterGiveAmount));

        #region OLD CODE
        // switch (c2.characterType)
        // {
        //     case CharacterType.Meteoroid:
        //         if (c1.characterType <= CharacterType.Planet)
        //         {
        //             if(c1.isPlayer)
        //             {
        //                 totalPoint += Meteoroid;
        //             }
        //             c1.rb.mass += Meteoroid;
        //         }
        //         else
        //         {
        //             if (c1.isPlayer)
        //             {
        //                 totalPoint += Meteoroid2;
        //             }
        //             totalPoint += Meteoroid2;
        //         }
        //         break;
        //     case CharacterType.Asteroid:
        //         if (c1.characterType <= CharacterType.Planet)
        //         {
        //             if (c1.isPlayer)
        //             {
        //                 totalPoint += Asteroid;
        //             }
        //             c1.rb.mass += Asteroid;
        //         }
        //         else
        //         {
        //             if (c1.isPlayer)
        //             {
        //                 totalPoint += Asteroid2;
        //             }
        //             c1.rb.mass += Asteroid2;
        //         }
        //         break;
        //     case CharacterType.Planet:
        //         {
        //             if (c1.isPlayer)
        //             {
        //                 totalPoint += Planet;
        //             }
        //             c1.rb.mass += Planet;
        //             break;
        //         }
        //     case CharacterType.LifePlanet:
        //         {
        //             if (c1.isPlayer)
        //             {
        //                 totalPoint += LifePlanet;
        //             }
        //             c1.rb.mass += LifePlanet;
        //             break;
        //         }
        //     case CharacterType.GasGiant:
        //         {
        //             if (c1.isPlayer)
        //             {
        //                 totalPoint += GasGiant;
        //             }
        //             c1.rb.mass += GasGiant;
        //             break;
        //         }
        //     case CharacterType.Star:
        //         {
        //             if (c1.isPlayer)
        //             {
        //                 totalPoint += Star;
        //             }
        //             c1.rb.mass += Star;
        //             break;
        //         }
        //     case CharacterType.NeutronStar:
        //         {
        //             if (c1.isPlayer)
        //             {
        //                 totalPoint += Neutron;
        //             }
        //             c1.rb.mass += Neutron;
        //             break;
        //         }
        //     case CharacterType.BlackHole:
        //         {
        //             if (c1.isPlayer)
        //             {
        //                 totalPoint += BlackHole;
        //             }
        //             c1.rb.mass += BlackHole;
        //             break;
        //         }
        // }
        #endregion
    }

    public void SetMassGainedFactor(float value)
    {
        massGainedFactor = value;
    }
}