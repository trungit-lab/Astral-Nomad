using System;
using TMPro;
[Serializable]
public class TutorialStageData
{
    // public TMP_Text tutorialText;
    public TutorialConfigData configData;
    [NonSerialized] public Player player;
    [NonSerialized] public InGamePanel inGamePanel;
    [NonSerialized] public StageSystem stageSystem;
}