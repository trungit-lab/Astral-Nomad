using System.Collections;
using System.Collections.Generic;
using Skybull;
using UnityEngine;

public class DestroyMeteoroidTut : BaseLogicTut
{

    private readonly WaitForSeconds _wait = new WaitForSeconds(0.3f);
    
    public override IEnumerator Run(StepData stepData)
    {
        for (int i = 0; i < stepData.destroyMeteoriteRequired ; i++)
        {
            SpawnCharacter(CharacterType.Meteoroid);
            yield return _wait;
        }
        
        var player = StageData.player;
        while (player.killCounter.GetValueOrDefault(CharacterType.Meteoroid, 0) < stepData.destroyMeteoriteRequired)
        {
            yield return null;
        }

        Logs.Info("DestroyPlanetTut Done");
    }
}