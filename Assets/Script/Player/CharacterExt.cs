using System.Collections.Generic;
using Skybull;
using UnityEngine;

public static class CharacterExt
{
    public static void InitVelocity(this Character character, float limit1 = 0.5f, float limit2 = 0.75f)
    {
        character.velocity = SpawnPlanets.instance.RandomInitialVelocity(limit1, limit2);
        character.externalVelocity = Vector2.zero;
    }

    public static void CountPlayerKill(this Character c1, Character c2)
    {
        // Logs.Info($"CountPlayerKill: {c1.name}/{c1.isPlayer} - {c2.name}/{c2.isPlayer}");

        if (c1.isPlayer == false && c2.isPlayer == false)
            return;

        if (false == c1.isPlayer)
        {
            (c1, c2) = (c2, c1);
        }

        if (c2.isDead == false)
        {
            // Logs.Warning($"CountPlayerKill called but enemy ({c2.name}) is not dead yet! Ignoring...");
            return;
        }

        var counter = c1.GetComponent<Player>().killCounter;
        var count = counter.GetValueOrDefault(c2.characterType, 0);

        counter[c2.characterType] = count + 1;
        if(c2.characterType == CharacterType.EnemyChaser ||
            c2.characterType == CharacterType.EnemyDeployer ||
            c2.characterType == CharacterType.EnemyShooter)
        {
            QuestCounterIds.DestroyEnemyStar.UpdateQuestData(1);
        }
        // Logs.Info($"Player Killed: {c2.characterType}/ Total: {count + 1}");
    }

    public static Character GetRootParent(this Character character)
    {
        var r = character;
        while (r.host)
            r = r.host;

        return r;
    }

    public static bool IsSameParent(this Character c1, Character c2)
    {
        return c2 && c1.GetInstanceID() == c2.GetInstanceID() || GetRootParent(c1) == GetRootParent(c2);
    }
}