using UnityEngine;

public class DestroyOutCam : MonoBehaviour
{
    private Player player => GameManager.instance.Player;
    [SerializeField] private CircleCollider2D m_CircleCollider;
    [SerializeField] private float sizePlanet;

    private void Update()
    {
        
        if(player.isDead)
            return;
        
        if (player.characterType < CharacterType.Planet)
        {
            m_CircleCollider.radius = 0;
        }
        else
        {
            float levelDifference = (player.characterType - CharacterType.Planet) * (sizePlanet / 3);
            m_CircleCollider.radius = sizePlanet + levelDifference;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.AirSpace1) || collision.CompareTag(Tags.Alien))
        {
            Destroy(collision.gameObject);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.AirSpace1) ||
            collision.CompareTag(Tags.Alien) ||
            collision.CompareTag(Tags.Planet) ||
            collision.CompareTag(Tags.Bullet))
        {
            if (GameManager.instance.IsGameState(GameState.Win))
            {
                collision.gameObject.SetActive(false);
            }
        }
    }
}
