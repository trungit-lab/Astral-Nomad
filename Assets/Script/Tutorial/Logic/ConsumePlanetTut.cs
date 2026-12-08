using System.Collections;
using NQTrung;
public class ConsumePlanetTut : BaseLogicTut
{
    private bool _onConsume = false;
    private int _lastSatelliteCount;
    private Player _player;

    public override IEnumerator Run(StepData stepData)
    {
        var stageData = StageData;
        _player = stageData.player;

        // wait
        while (_player.listSatellites.Count < stepData.minSatelliteRequired)
        {
            yield return null;
        }

        _onConsume = false;
        _lastSatelliteCount = _player.listSatellites.Count;

        var consumeBtn = stageData.inGamePanel.consumeBtn;
        // InGamePanel registers its absorb listener first, so by the time this runs
        // the satellite has already been removed if the consume actually happened.
        consumeBtn.onClick.AddListener(OnConsumeClicked);
        consumeBtn.gameObject.SetActive(true);

        try
        {
            while (false == _onConsume)
            {
                _lastSatelliteCount = _player.listSatellites.Count;
                yield return null;
            }
        }
        finally
        {
            consumeBtn.onClick.RemoveListener(OnConsumeClicked);
        }

        Logs.Info("ConsumePlanetTut Done");
        consumeBtn.gameObject.SetActive(false);
    }

    private void OnConsumeClicked()
    {
        if (_player.listSatellites.Count < _lastSatelliteCount)
            _onConsume = true;
    }
}
