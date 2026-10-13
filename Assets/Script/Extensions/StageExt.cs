using System.Collections.Generic;
using System.Collections;
using UnityEngine;
public static class StageExt
{
    private static StageSystem _stageSystem;

    public static void Init(StageSystem stageSystem)
        => _stageSystem = stageSystem;

    public static void AddStageData(this StageDataTypes dataType, float bonusValue)
    {
        var v = _stageSystem.currentStageData.GetValueOrDefault(dataType, 0) + bonusValue;
        _stageSystem.currentStageData[dataType] = v;
    }

    public static void UpdateMaxData(this StageDataTypes dataType, float currentValue)
    {
        var v = _stageSystem.currentStageData.GetValueOrDefault(dataType, 0);
        _stageSystem.currentStageData[dataType] = Mathf.Max(v, currentValue);
    }
}