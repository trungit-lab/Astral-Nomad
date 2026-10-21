using System.Collections;
using NQTrung;

public class PlanetLevelUpTut : BaseLogicTut
{
    public override IEnumerator Run(StepData stepData)
    {
        var stageData = StageData;

        while (stageData.player.LevelStatIndex < 1)
        {
            yield return null;
        }

        //var planet = stageData.player.listSatellites[0];
        //planet.stats.gainExpPerSecond = stepData.satellitesExpPerSecond;
        //var levelStatIndex = planet.LevelStatIndex;

        //while (levelStatIndex == planet.LevelStatIndex)
        //{
        //    yield return null;
        //}

        Logs.Info("PlanetLevelUpTut Done!!!");
    }
}