using System.Collections;
using Skybull;
using UnityEngine;

public class MovementTut : BaseLogicTut
{
    public override IEnumerator Run(StepData stepData)
    {
        
        var player = StageData.player;
        var playerPosition = player.transform.position;
        
        player.joystick.gameObject.SetActive(true);

        bool touched = false;

        yield return null;

        for(int i = 0; i < 3; i++)
        {
            SpawnStardust(10);
        }

        while (!touched)
        {
            if (Input.GetMouseButtonDown(0))
            {
                touched = true;
            }

            yield return null;
        }
        yield return new WaitForSeconds(5f);

        Logs.Info("MovementTut Done");
    }
}