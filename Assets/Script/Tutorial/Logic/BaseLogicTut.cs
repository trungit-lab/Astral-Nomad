using System.Collections;
using UnityEngine;
public abstract class BaseLogicTut : ITutorialStepLogic
{
    public TutorialStageData StageData { protected get; set; }

    public abstract IEnumerator Run(StepData stepData);

    protected Character SpawnCharacter(CharacterType charType = CharacterType.Planet, float radius = 5, int size = 5)
    {
        ObjectPool.Instance.InitializePools(charType, size);

        var dir = Random.insideUnitCircle.normalized * radius;

        Vector3 spawnPosition = (Vector2)StageData.player.tf.position + dir;
        Character c = ObjectPool.Instance.SpawnFromPool(charType, spawnPosition, Quaternion.identity);
        if (c == null)
        {
            Debug.LogError($"[Tutorial] Cannot spawn {charType}: no prefab/pool for this type");
            return null;
        }

        c.Init(charType);

        return c;
    }

    protected Vector2 SpawnStardust(float radius = 5, int level = 1, int size = 1)
    {
        Vector2 stardustPos = (Vector2)StageData.player.tf.position;
        stardustPos += Random.insideUnitCircle.normalized * radius;

        for (int i = 0; i < level; i++)
        {
            var stardust = StardushSpawner.ins.SpawnStardust(stardustPos, level, default, false);
            if(stardust != null)
                stardust.transform.localScale = Vector3.one * size;
        }

        return stardustPos;
    }
}