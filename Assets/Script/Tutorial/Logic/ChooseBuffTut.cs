using Skybull;
using Solar;
using System.Collections;
using UnityEngine;

public class ChooseBuffTut : BaseLogicTut
{
    public override IEnumerator Run(StepData stepData)
    {
        var stageData = StageData;
        var tutText = stageData.inGamePanel.tutorialText;

        tutText.gameObject.SetActive(false);

        while (LevelBattleSystem.instance.SelectedBuffs.Count <= 0)
        {
            yield return null;
        }

        
        //yield return new WaitForSeconds(30);

        Logs.Info("ChooseBuffTut Done!!!");
    }
}
