using UnityEngine;

public class CameraWall : MonoBehaviour
{
    private Character character;
    private AsteroidGroup asteroidGroup;
    private ShootTarget target;
    private GroupPlanet groupPlanet;
    private BulletAOC bulletAOC;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.Planet))
        {
            character = Cache.GetCharacterCollider(collision);
            if (character != null)
            {
                if (!character.isPlayer && !character.isBoss)
                    SpawnPlanets.instance.DeActiveCharacter(character);
            }
        }

        //if (collision.CompareTag(Tags.GroupAsteroid))
        //{
        //    asteroidGroup = Cache.GetAsteroidGroupCollider(collision);
        //    if (asteroidGroup != null)
        //    {
        //        //asteroidGroup.transform.position = SpawnPlanets.instance.ReSpawnerAsterrooidGroup();
        //        asteroidGroup.transform.localPosition = SpawnPlanets.instance.RespawnPointList[asteroidGroup.id].transform.position;
        //        asteroidGroup.OnInit();
        //    }
        //}


        target = Cache.GetShootTargetCollider(collision);
        if (target != null)
        {
            Destroy(target.gameObject);
        }

        //if (collision.CompareTag(Tags.GroupPlanet))
        //{
        //    groupPlanet = Cache.GetGroupPlanetCollider(collision);
        //    if (groupPlanet != null)
        //    {
        //        groupPlanet.transform.position = SpawnPlanets.instance.SpawnerCharacter2();
        //        groupPlanet.OnInit();
        //    }
        //}


        if (collision.CompareTag(Tags.Bullet))
        {
            bulletAOC = collision.GetComponent<BulletAOC>();
            if (bulletAOC != null)
            {
                bulletAOC.gameObject.SetActive(false);
            }
        }

    }
}
