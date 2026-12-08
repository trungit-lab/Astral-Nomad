using System.Collections;
using System.Collections.Generic;
using NQTrung;
using Solar;
using UnityEngine;

public class TutorialStageSystem
{
    private readonly string _tutorialStepSaveKey = "__CurrentTutorialStep";
    private int _tutorialStep;

    private readonly DataForMode _dataForMode;
    private InGamePanel _inGamePanel;

    // private readonly MonoBehaviour _handle;
    private readonly TutorialStageData _stageData;
    private readonly Dictionary<TutorialLogicStep, ITutorialStepLogic> _tutorialStepLogics;

    public TutorialStageSystem(TutorialStageData stageData)
    {
        _stageData = stageData;

        _tutorialStepLogics = new()
        {
            { TutorialLogicStep.ShowText, new ShowTutorialText() { StageData = _stageData } },
            { TutorialLogicStep.Movement, new MovementTut() { StageData = _stageData } },
            { TutorialLogicStep.ConsumePlanet, new ConsumePlanetTut() { StageData = _stageData } },
            { TutorialLogicStep.LinkPlanet, new LinkPlanetTut() { StageData = _stageData } },
            { TutorialLogicStep.DestroyMeteorite, new DestroyMeteoroidTut() { StageData = _stageData } },
            { TutorialLogicStep.EatStardust, new EatStardustTut() { StageData = _stageData } },
            { TutorialLogicStep.ChooseBuff, new ChooseBuffTut() { StageData = _stageData } },
            { TutorialLogicStep.PlantLevelUp, new PlanetLevelUpTut() { StageData = _stageData } },
            { TutorialLogicStep.NextStage, new NextStageTut() { StageData = _stageData } },
            { TutorialLogicStep.SetStageIndex, new SetStageIndex() { StageData = _stageData } },
            { TutorialLogicStep.LinkMorePlanet, new StarLevelup() { StageData = _stageData } },
            { TutorialLogicStep.AttackEnemy, new AttackEnemyTut() { StageData = _stageData } },
            { TutorialLogicStep.BossFighting, new BossFightingTut() { StageData = _stageData } },
            { TutorialLogicStep.Spotlight, new SpotlightTut() { StageData = _stageData } },
        };
    }

    private int TutorialStep {

        set {
            PlayerPrefs.SetInt(_tutorialStepSaveKey, value);
            PlayerPrefs.Save();
        }
        get => PlayerPrefs.GetInt(_tutorialStepSaveKey, 0);

    }

    public bool IsCompleted => TutorialStep == -1;

    public void ResetTutorial(int step = 0)
        => TutorialStep = step;

    /// <summary>
    /// Prepare before run tutorial
    /// </summary>
    private void PrepareTutorial()
    {
        // resume from the saved step; fall back to the first step if the save is invalid
        _tutorialStep = TutorialStep;
        if (_tutorialStep < 0 || _tutorialStep >= _stageData.configData.steps.Length) _tutorialStep = 0;

        _inGamePanel = HUDSystem.Instance.Show<InGamePanel>();
        _inGamePanel.joystick.gameObject.SetActive(false);
        _inGamePanel.consumeBtn.gameObject.SetActive(false);
    }

    /// <summary>
    /// Run the tutorial
    /// </summary>
    public void Start()
    {
        PrepareTutorial();

        Logs.Info($"Start Tutorial Step: {_tutorialStep}");
        StageSystem.instance.StartCoroutine(RunTutorial());
    }


    private IEnumerator RunTutorial()
    {
        _stageData.inGamePanel = _inGamePanel;

        while (_tutorialStep > -1)
        {
            yield return null;

            var stepData = _stageData.configData.steps[_tutorialStep];

            PrepareForStep(stepData);

            yield return RunTutorialStep(stepData);

            // next step
            NextStep();
        }

        // tutorial step is completed
        _tutorialStep = -1;
        TutorialStep = _tutorialStep;

        _stageData.inGamePanel.tutorialPanel.gameObject.SetActive(false);
        
        StageSystem.instance.StopGame();
        
        Logs.Info("TUTORIAL HAVE BEEN COMPLETED!!!");
        GameManager.instance.ChangeGameState(GameState.Win);
    }

    private void NextStep()
    {
        ++_tutorialStep;

        Logs.Info($"Next To Tutorial Step: {_tutorialStep}/ max step: {_stageData.configData.steps.Length}");

        if (_tutorialStep >= _stageData.configData.steps.Length)
            _tutorialStep = -1;

        TutorialStep = _tutorialStep;
    }

    private IEnumerator RunTutorialStep(StepData stepData)
    {
        if (null != stepData.logicSteps)
            for (int i = 0; i < stepData.logicSteps.Count; i++)
            {
                Logs.Info($"Run TutorialStep...#{_tutorialStep}/{stepData.logicSteps[i]}");
                if (!_tutorialStepLogics.TryGetValue(stepData.logicSteps[i], out var logic))
                {
                    Debug.LogWarning($"No tutorial logic registered for {stepData.logicSteps[i]} at step #{_tutorialStep}, skipping.");
                    continue;
                }
                yield return logic.Run(stepData);
            }
    }


    private void PrepareForStep(StepData stepData)
    {
        Logs.Info($"Prepare For Step: #{_tutorialStep}");
        _inGamePanel.joystick.gameObject.SetActive(stepData.canMove);
        _inGamePanel.consumeBtn.gameObject.SetActive(stepData.canConsume);

        _stageData.inGamePanel.tutorialText.gameObject.SetActive(false);
        _stageData.inGamePanel.tutorialPanel.gameObject.SetActive(true);
        
        _stageData.player.gameObject.SetActive(stepData.activePlayer);
    }
}