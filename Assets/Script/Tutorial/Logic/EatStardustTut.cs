using Skybull;
using Solar;
using System.Collections;
using System.Drawing;
using UnityEngine;
public class EatStardustTut : BaseLogicTut
{
    
    private readonly WaitForSeconds _wait = new WaitForSeconds(0.5f);
    public override IEnumerator Run(StepData stepData)
    {
        var rb = StageData.player.rb;
        StageData.player.ResetVelocity();
        var currentMass = Mathf.FloorToInt(rb.mass);
        StardushSpawner.ins.StopSpawning();
        int toSpawn = Mathf.Max(1, stepData.starDustEatenRequired);

        if (toSpawn > 1)
        {
            float dirDeg = 150f;
            float length = 20f;
            float curveAmount = 10f;
            float startOffset = 8f; 

            float rad = dirDeg * Mathf.Deg2Rad;
            Vector2 startDir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)).normalized;

            Vector2 startPos = (Vector2)StageData.player.tf.position;

            float step = toSpawn > 1 ? length / (toSpawn - 1) : 0f;

            for (int i = 0; i < toSpawn; i++)
            {
                float t = (float)i / (toSpawn - 1); 
                float currentAngle = dirDeg + curveAmount * (t - 0.5f) * 2f; 
                float currentRad = currentAngle * Mathf.Deg2Rad;
                Vector2 currentDir = new Vector2(Mathf.Cos(currentRad), Mathf.Sin(currentRad)).normalized;
                Vector2 spawnPos = startPos + currentDir * (startOffset + step * i);
                StardushSpawner.ins.SpawnTutorialStardust(spawnPos, 1, null);
            }

        }
        else
        {
            var stardustPos = SpawnStardust(4, 1, 2);
            HUDSystem.Instance.GetActivePanel<InGamePanel>().SpotlightEffect.ShowSpotlight(stardustPos);
            yield return _wait;
        }

        while (Mathf.FloorToInt(rb.mass) - currentMass < stepData.starDustEatenRequired)
        {
            yield return null;
        }


        Logs.Info("EatStardustTut Done");
    }
}