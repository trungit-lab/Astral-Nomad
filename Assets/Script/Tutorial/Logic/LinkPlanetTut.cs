using NQTrung;
using Solar;
using System.Collections;

public class LinkPlanetTut : BaseLogicTut
{
    public override IEnumerator Run(StepData stepData)
    {
        var listSatellites = StageData.player.listSatellites;

        var planet = SpawnCharacter(CharacterType.Planet,10f,5);
        var pos = planet.transform.position;
        HUDSystem.Instance.GetActivePanel<InGamePanel>().SpotlightEffect.ShowSpotlight(pos, 0.5f);

        while (listSatellites.Count < stepData.minSatelliteRequired)
        {
            yield return null;
        }

        if (listSatellites.Count > 0)
            listSatellites[0].stats.gainExpPerSecond = 0;

        Logs.Info("LinkPlanetTut Done");
    }
}