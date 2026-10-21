using System.Collections;
using NQTrung;
using UnityEngine;

public class StarLevelup : BaseLogicTut
{
    public override IEnumerator Run(StepData stepData)
    {
        var player = StageData.player;
        //player.rb.mass = 245;

        //while (player.LevelStatIndex < stepData.minStarLevelIndex)
        //{
        //    yield return null;
        //}
        yield return new WaitForSeconds(20);

            
        Logs.Info("Eat more dust Done!!!");
    }
}
