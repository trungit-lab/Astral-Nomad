using Skybull;
using UnityEngine;

public class DestroyTrigger : MonoBehaviour
{
    private ShootTarget target;
    private AlienEntity entity;
    private Bullet bullet;
    //private Missile missile;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var go = collision.gameObject;

        if (go.CompareTag(Tags.AirSpace1)
            || go.CompareTag(Tags.Alien)
           )
            //|| collision.gameObject.CompareTag(Tags.Entity))
        {
            target = collision.gameObject.GetComponent<ShootTarget>();
            //entity = collision.gameObject.GetComponent<AlienEntity>(); 
            bullet = GetComponent<Bullet>();
            
            if (bullet && target && target.hostAlien != bullet.characterOwner)
            {
                // Logs.Info("Bullet is destroyed. ");
                // if (target != null)
                // {
                //if (target.hostAlien != null && bullet.characterOwner != null && target.hostAlien == bullet.characterOwner) return;
                target.heart -= bullet.damage;
                if (target.heart <= 0)
                {
                    if (target.hostAlien != bullet.characterOwner && bullet.characterOwner != null)
                        bullet.characterOwner.Kill++;

                    if (bullet.characterOwner)
                    {
                        var root = bullet.characterOwner.GetRootParent();
                        
                        if(root && root.isPlayer)
                            QuestCounterIds.DestroySpaceship.UpdateQuestData(1);
                        
                    }
                    
                    LogicGameObjectDestroy();
                }
                //else
                //    VfxManager.instance.HitNotDieVFX(collision.transform.position, collision.transform.rotation);
                // }

                //if (entity != null)
                //{
                //    entity.hp -= bullet.damage;
                //    LogicEntityDestroy(collision);
                //}

                //if (!bullet.isLaser)
                //    Destroy(gameObject);
            }

            //if (missile != null)
            //{
            //    if (target != null)
            //    {
            //        if (target.hostAlien != null && missile.characterOwner != null && target.hostAlien == missile.characterOwner) return;

            //        target.heart -= missile.damage;
            //        if (target.heart <= 0)
            //        {
            //            if (target.hostAlien != missile.characterOwner && missile.characterOwner != null)
            //                missile.characterOwner.Kill++;

            //            LogicGameObjectDestroy();
            //        }
            //        else
            //            VfxManager.instance.HitNotDieVFX(collision.transform.position, collision.transform.rotation);
            //    }

            //    if (entity != null)
            //    {
            //        entity.hp -= missile.damage;
            //        LogicEntityDestroy(collision);
            //    }

            //    Destroy(gameObject);
            //}
        }
    }

    private void LogicGameObjectDestroy()
    {
        //VfxManager.instance.AirSpaceDestroyVfx(transform.position, transform.rotation);
        AudioManager.instance.PlaySFX(Tags.Destroy, this.gameObject);
        AirSpacePool.Instance.ReturnToPool(target.gameObject);
    }

    private void LogicEntityDestroy(Collider2D collision)
    {
        if (entity.hp <= 0)
            LogicSpawnEntity.Instance.SetEntityDie();
        else
            VfxManager.instance.HitNotDieVFX(collision.transform.position, collision.transform.rotation);
    }
}