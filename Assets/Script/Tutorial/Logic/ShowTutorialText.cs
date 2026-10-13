using System.Collections;
using UnityEngine;

public class ShowTutorialText : BaseLogicTut
{

    /// <summary>
    /// Show the text
    /// </summary>
    /// <returns></returns>
    public override IEnumerator Run(StepData stepData)
    {
        var text = stepData.helpText;
        var stageData = StageData;
        // Stop player movement
        StageData.player.velocity = Vector2.zero;
        StageData.player.externalVelocity = Vector2.zero;
        StageData.player.rb.linearVelocity = Vector2.zero;
        StageData.player.joystick.ForceReset();
        StageData.player.joystick.gameObject.SetActive(false);
        var tutText = stageData.inGamePanel.tutorialText;

        tutText.text = string.Empty;
        tutText.gameObject.SetActive(true);

        for (var i = 0; i < text.Length; i++)
        {
            tutText.text = text.Substring(0, i + 1);
            yield return new WaitForSeconds(stageData.configData.textCharacterDelay);
        }
        StageData.player.joystick.gameObject.SetActive(stepData.canMove);
    }
}