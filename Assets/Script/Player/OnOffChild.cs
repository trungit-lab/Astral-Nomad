using UnityEngine;

public class OnOffChild : MonoBehaviour
{
    [SerializeField] Character owner;
    // [SerializeField] GameObject orbit1, orbit2;

    [Header("for Player")]
    public GameObject WaringAirSpace;
    public GameObject ArrowPlanet;

    private void OnEnable()
    {
        if (owner == null) return;

        // CheckTypeOwner();
        CheckForWaringAirSpace();
        CheckArrowPlanet();

        // owner.changeGener += CheckTypeOwner;
        owner.changeGener += CheckForWaringAirSpace;
        owner.increaseRank += CheckArrowPlanet;
        owner.decreaseRank += CheckArrowPlanet;
    }

    private void OnDisable()
    {
        if (owner == null) return;

        // owner.changeGener -= CheckTypeOwner;
        owner.changeGener -= CheckForWaringAirSpace;
        owner.increaseRank -= CheckArrowPlanet;
        owner.decreaseRank -= CheckArrowPlanet;
    }

    // public void CheckTypeOwner()
    // {
        // if (owner == null) return;
        //
        // switch (owner.generalityType)
        // {
        //     case GeneralityType.Planet:
        //         orbit1?.SetActive(true);
        //         orbit2?.SetActive(false);
        //         break;
        //     case GeneralityType.Star:
        //         orbit1?.SetActive(true);
        //         orbit2?.SetActive(true);
        //         break;
        //     default:
        //         orbit1?.SetActive(false);
        //         orbit2?.SetActive(false);
        //         break;
        // }
    // }

    private void CheckForWaringAirSpace()
    {
        if (owner == null || WaringAirSpace == null) return;

        // bool isActive = owner.generalityType is GeneralityType.Planet or GeneralityType.Star;
        // WaringAirSpace.SetActive(isActive);
    }

    private void CheckArrowPlanet()
    {
        if (owner == null || ArrowPlanet == null || SaveManager.Instance?.save == null) return;

        bool isFirstTime = SaveManager.Instance.save.TheFirstTimePlayGame;
        bool activeArrow = !isFirstTime || (isFirstTime && owner.characterType >= CharacterType.NeutronStar);

        ArrowPlanet.SetActive(activeArrow);
    }
}
