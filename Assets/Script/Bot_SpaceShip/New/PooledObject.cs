using UnityEngine;

public class PooledObject : MonoBehaviour
{
    public CharacterType characterType;
    public Character character;

    public void SetPool(CharacterType type)
    {
        characterType = type;
    }

    public void ReturnToPool()
    {
        ObjectPool.Instance.ReturnToPool(characterType, character);
    }
}