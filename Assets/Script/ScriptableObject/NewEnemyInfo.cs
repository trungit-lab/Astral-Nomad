using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Character", menuName = "Scriptable Objects/New Enemy")]
public class NewEnemyInfo : CharacterInfo
{
    public List<Sprite> listCharVisual;
    public List<Sprite> listBullet;

    public (Sprite sprite, int index) GetRandomVisual()
    {
        int randomIndex = Random.Range(0, listCharVisual.Count);
        return (listCharVisual[randomIndex], randomIndex);
    }
}
