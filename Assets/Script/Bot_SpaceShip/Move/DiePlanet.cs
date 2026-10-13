using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using static AlienController;

public class DiePlanet : MonoBehaviour
{
    // private bool isInvincible = true;
    // [SerializeField] private float invincibilityDuration = 1f; // Thời gian bất tử
    [SerializeField] private AlienController alienController;
    [SerializeField] private ShootTarget ShootTarget;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool IsHost(Character character)
    {
        if (!character || !ShootTarget || !ShootTarget.hostAlien)
            return false;

        return ShootTarget.hostAlien == character || (ShootTarget.hostAlien.host && ShootTarget.hostAlien.host == character) || (ShootTarget.hostAlien.host == character.host);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.Planet) || collision.CompareTag(Tags.Player))
        {
            Character character = collision.GetComponent<Character>();

            if (IsHost(character))
                return;

            // if (character && character != ShootTarget.hostAlien && ShootTarget.hostAlien.host && character != ShootTarget.hostAlien.host)
            // {
            if (alienController.type == BotType.Alien || !ShootTarget.hostAlien )
                AlienSpawnManager.Instance.ReturnToPool(ShootTarget.gameObject);
            else
            {
                var a = ShootTarget.hostAlien.GetComponent<SpawnAirSpace>();
                a.RemoveAirplane(ShootTarget.gameObject);
            }

            Vfx_Music();

            if (character.isPlayer)
                QuestCounterIds.DestroySpaceship.UpdateQuestData(1);
            // }
        }

        //if (collision.CompareTag(Tags.Entity))
        //{
        //    AlienEntity alienEntity = collision.GetComponent<AlienEntity>();
        //    if (alienEntity != null && !isInvincible)
        //    {
        //        Vfx_Music();
        //        AlienSpawnManager.Instance.ReturnToPool(parentRandomMovement.gameObject);
        //        //Destroy(parentRandomMovement.gameObject);
        //    }
        //}
    }

    private void Vfx_Music()
    {
        VfxManager.instance.AirSpaceDestroyVfx(transform.position, transform.rotation);
        AudioManager.instance.PlaySFX(Tags.Destroy, this.gameObject);
    }
}