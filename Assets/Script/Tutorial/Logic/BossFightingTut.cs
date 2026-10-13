using System.Collections;
using UnityEngine;
public class BossFightingTut : BaseLogicTut
{
    public override IEnumerator Run(StepData stepData)
    {
        var boss = Object.FindObjectOfType<DeathStarBoss>();
        // GameManager.instance.ChangeGameState(GameState.FightBoss);

        while (!boss)
        {
            yield return null;

            boss = Object.FindObjectOfType<DeathStarBoss>();
        }

        // boss.Character.rb.mass = 5;

        // wait for fighting boss
        while (boss.gameObject.activeSelf)
        {
            yield return null;
        }
    }
}