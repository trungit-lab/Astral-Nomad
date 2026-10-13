using System.Collections;
public class NextStageTut : BaseLogicTut
{
    public override IEnumerator Run(StepData stepData)
    {
        yield return null;
        StageSystem.instance.NextStage();
    }
}