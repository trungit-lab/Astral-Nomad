using System.Collections;
using NQTrung;
public class ConsumePlanetTut : BaseLogicTut
{
    private bool _onConsume = false;

    public override IEnumerator Run(StepData stepData)
    {
        var stageData = StageData;

        // wait
        while (stageData.player.listSatellites.Count < stepData.minSatelliteRequired)
        {
            yield return null;
        }

        _onConsume = false;
        stageData.player.onSatteliteChange += OnConsume;
        
        stageData.inGamePanel.consumeBtn.gameObject.SetActive(true);

        while (false == _onConsume)
        {
            yield return null;
        }

        Logs.Info("ConsumePlanetTut Done");
        stageData.inGamePanel.consumeBtn.gameObject.SetActive(false);
        
    }

    private void OnConsume()
    {
        _onConsume = true;
    }
}