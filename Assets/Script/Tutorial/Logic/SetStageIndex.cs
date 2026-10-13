    using System.Collections;
    public class SetStageIndex : BaseLogicTut
    {

        public override IEnumerator Run(StepData stepData)
        {
            yield return null;
            StageSystem.instance.SetStageIndex(stepData.stageIndex);
        }
    }
