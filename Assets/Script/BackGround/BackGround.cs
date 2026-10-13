using UnityEngine;

public class BackGround : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private Renderer renderTerrain;
    [SerializeField] private float speed = 1f;

    private int previousLevel;

    [Header("Meteoroid Settings")]
    [SerializeField] private Vector3 meteoroidScale = new Vector3(1.0f, 1.0f, 1.0f);
    [SerializeField] private Vector2 meteoroidTiling = new Vector2(1.0f, 1.0f);

    [Header("Asteroid Settings")]
    [SerializeField] private Vector3 asteroidScale = new Vector3(1.5f, 1.5f, 1.5f);
    [SerializeField] private Vector2 asteroidTiling = new Vector2(2.0f, 2.0f);

    [Header("Planet Settings")]
    [SerializeField] private Vector3 planetScale = new Vector3(2.0f, 2.0f, 2.0f);
    [SerializeField] private Vector2 planetTiling = new Vector2(3.0f, 3.0f);

    [Header("Life Planet Settings")]
    [SerializeField] private Vector3 lifePlanetScale = new Vector3(2.0f, 2.0f, 2.0f);
    [SerializeField] private Vector2 lifePlanetTiling = new Vector2(3.0f, 3.0f);

    [Header("Gas Giant Settings")]
    [SerializeField] private Vector3 gasGiantScale = new Vector3(2.0f, 2.0f, 2.0f);
    [SerializeField] private Vector2 gasGiantTiling = new Vector2(3.0f, 3.0f);

    [Header("Star Settings")]
    [SerializeField] private Vector3 starScale = new Vector3(2.0f, 2.0f, 2.0f);
    [SerializeField] private Vector2 starTiling = new Vector2(3.0f, 3.0f);

    [Header("Neutron Star Settings")]
    [SerializeField] private Vector3 neutronStarScale = new Vector3(2.0f, 2.0f, 2.0f);
    [SerializeField] private Vector2 neutronStarTiling = new Vector2(3.0f, 3.0f);

    [Header("Black Hole Settings")]
    [SerializeField] private Vector3 blackHoleScale = new Vector3(2.0f, 2.0f, 2.0f);
    [SerializeField] private Vector2 blackHoleTiling = new Vector2(3.0f, 3.0f);

    private void Start()
    {
        previousLevel = (int)player.characterType;
    }

    private void Update()
    {
        if ((int)player.characterType > previousLevel)
        {
            speed += 0.2f;
            previousLevel = (int)player.characterType;
        }

        Vector3 newPosition = player.transform.position;
        newPosition.z = player.transform.position.z;
        transform.position = newPosition;

        switch (player.characterType)
        {
            case CharacterType.Meteoroid:
                transform.localScale = meteoroidScale;
                renderTerrain.material.mainTextureScale = meteoroidTiling;
                break;

            case CharacterType.Asteroid:
                transform.localScale = asteroidScale;
                renderTerrain.material.mainTextureScale = asteroidTiling;
                break;

            case CharacterType.Planet:
                transform.localScale = planetScale;
                renderTerrain.material.mainTextureScale = planetTiling;
                break;

            case CharacterType.LifePlanet:
                transform.localScale = lifePlanetScale;
                renderTerrain.material.mainTextureScale = lifePlanetTiling;
                break;

            case CharacterType.GasGiant:
                transform.localScale = gasGiantScale;
                renderTerrain.material.mainTextureScale = gasGiantTiling;
                break;

            case CharacterType.Star:
                transform.localScale = starScale;
                renderTerrain.material.mainTextureScale = starTiling;
                break;

            case CharacterType.NeutronStar:
                transform.localScale = neutronStarScale;
                renderTerrain.material.mainTextureScale = neutronStarTiling;
                break;

            case CharacterType.BlackHole:
                transform.localScale = blackHoleScale;
                renderTerrain.material.mainTextureScale = blackHoleTiling;
                break;
        }

        renderTerrain.material.mainTextureOffset = new Vector2(player.transform.position.x * -0.05f, player.transform.position.y * -0.05f) * speed;
    }
}
