using System.Collections.Generic;
using UnityEngine;

public class LogicWaring : MonoBehaviour
{
    [SerializeField] private GameObject WaringPrefab;
    [SerializeField] private Player player;
    private CircleCollider2D _collider;
    private List<GameObject> nearbyObjects = new List<GameObject>();

    void Start()
    {
        //WaringPrefab.SetActive(false);
        _collider = GetComponent<CircleCollider2D>();

        player.increaseRank += CheckPlayer;
        player.decreaseRank += CheckPlayer;
    }

    private void OnDestroy()
    {
        if (player != null)
        {
            player.increaseRank -= CheckPlayer;
            player.decreaseRank -= CheckPlayer;
        }
    }

    private void CheckPlayer()
    {
        if (player.characterType == CharacterType.Planet)
            _collider.radius = 2;
        else if (player.characterType == CharacterType.LifePlanet)
            _collider.radius = 3.6f;
        else if (player.characterType == CharacterType.GasGiant)
            _collider.radius = 4.5f;
        else if (player.characterType >= CharacterType.Star)
            _collider.radius = 6;

        player.UpdateMoveSpeed();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!nearbyObjects.Contains(collision.gameObject) && (collision.CompareTag(Tags.Alien) || collision.CompareTag(Tags.AirSpace1)))
        {
            ShootTarget target = collision.GetComponent<ShootTarget>();

            if (target.hostAlien != null && target.hostAlien.myFamily == player.myFamily) return;
            else
            {
                nearbyObjects.Add(collision.gameObject);
                UpdateWaringStatus();
            }
               
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (nearbyObjects.Contains(collision.gameObject))
        {
            nearbyObjects.Remove(collision.gameObject);
            UpdateWaringStatus();
        }
           
    }

    private void UpdateWaringStatus()
    {
        //if (nearbyObjects.Count > 0 && GameManager.instance.gameCurrentState == GameState.InGame && player.generalityType != GeneralityType.BlackHole)
        //{
        //    WaringPrefab.SetActive(true);
        //}
        //else
        //{
        //    WaringPrefab.SetActive(false); 
        //}
    }
}
