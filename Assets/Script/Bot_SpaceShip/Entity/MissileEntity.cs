using UnityEngine;

public class MissileEntity : MonoBehaviour
{
    public MissileFollow parentMissileEntity;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (parentMissileEntity != null)
        {
            parentMissileEntity.HandleCollision(other);
        }
    }
}
