using UnityEngine;

public class CharacterTrail : MonoBehaviour
{
    [SerializeField] private GameObject AsteroidTrail;
    [SerializeField] private GameObject PlanetTrail;
    [SerializeField] private GameObject GasGainTrail;
    [SerializeField] private GameObject LifePlanetTrail;
    [SerializeField] private GameObject StarTrail;
    [SerializeField] private GameObject NeutronStarTrail;
    [SerializeField] private GameObject BlackHoleFX;

    [SerializeField] private TrailRenderer asteroidTrailRenderer;
    [SerializeField] private TrailRenderer planetTrailRenderer;
    [SerializeField] private TrailRenderer lifePlanetTrailRenderer;
    [SerializeField] private TrailRenderer gasGainTrailRenderer;
    [SerializeField] private TrailRenderer starTrailRenderer;
    [SerializeField] private TrailRenderer neutronStarTrailRenderer;

    [SerializeField] GameObject TrailParanet;

    public Character owner;
    int type;
    bool isCapture;
    

    private void Update()
    {
        OnChangeType((int)owner.characterType);
        OnChangeStateOwner(owner.isCapture);
    }

    public void InitTrail()
    {
        type = (int)owner.characterType;
        isCapture = owner.isCapture;
        TrailParanet.SetActive(!isCapture);
        SetTrail(type);
        
        Invoke(nameof(ActiveTraiRederer), 1);
    }


    void SetTrail(int type)
    {
        switch (type)
        {
            case (int)CharacterType.Asteroid:
                DisableAll();
                AsteroidTrail.SetActive(true);
                break;
            case (int)CharacterType.Planet:
                DisableAll();
                PlanetTrail.SetActive(true);
                break;
            case (int)CharacterType.LifePlanet:
                DisableAll();
                LifePlanetTrail.SetActive(true);
                break;
            case (int)CharacterType.GasGiant:
                DisableAll();
                GasGainTrail.SetActive(true);
                break;
            case (int)CharacterType.Star:
                DisableAll();
                StarTrail.SetActive(true);
                break;
            case (int)CharacterType.NeutronStar:
                DisableAll();
                NeutronStarTrail.SetActive(true);
                break;
            case (int)CharacterType.BlackHole:
                DisableAll();
                BlackHoleFX.SetActive(true);
                break;
            default:
                DisableAll();
                break;
        }
    }

    void OnChangeType(int newType)
    {
        if (type != newType)
        {
            SetTrail(newType);
            type = newType;
        }
    }

    void OnChangeStateOwner(bool newState)
    {
        if (isCapture != newState)
        {
            if (newState)
                TrailParanet.SetActive(!newState);
            else
                TrailParanet.SetActive(!newState);
            isCapture = newState;
        }
    }


    private void OnDisable()
    {
        SetTrail(-1);
        SetTrailRenderer(false);
    }

    private void DisableAll()
    {
        AsteroidTrail.SetActive(false);
        PlanetTrail.SetActive(false);
        LifePlanetTrail.SetActive(false);
        GasGainTrail.SetActive(false);
        StarTrail.SetActive(false);
        NeutronStarTrail.SetActive(false);
    }

    private void SetTrailRenderer(bool active)
    {
        asteroidTrailRenderer.enabled = active;
        planetTrailRenderer.enabled = active;
        lifePlanetTrailRenderer.enabled = active;
        gasGainTrailRenderer.enabled = active;
        starTrailRenderer.enabled = active;
        neutronStarTrailRenderer.enabled = active;
    }

    void ActiveTraiRederer()
    {
        asteroidTrailRenderer.enabled = true;
        planetTrailRenderer.enabled = true;
        lifePlanetTrailRenderer.enabled = true;
        gasGainTrailRenderer.enabled = true;
        starTrailRenderer.enabled = true;
        neutronStarTrailRenderer.enabled = true;
    }
}
