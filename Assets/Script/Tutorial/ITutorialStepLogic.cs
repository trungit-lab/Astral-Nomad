using System.Collections;
public interface ITutorialStepLogic
{
    IEnumerator Run(StepData stepData);
    TutorialStageData  StageData { set; }
}