using Skybull;
using Solar;
using System.Collections;
using UnityEngine;

public class SpotlightTut : BaseLogicTut
{
    bool isDone = false;
    public override IEnumerator Run(StepData stepData)
    {
        var panel = HUDSystem.Instance.GetActivePanel<InGamePanel>();

        //while ()
        //{
        //    yield return null;
        //}
        //panel.SpotlightEffect.ShowSpotlight();

        yield return new WaitUntil(() => isDone);

        Logs.Info("SpotlightTut Done");
    }
}
