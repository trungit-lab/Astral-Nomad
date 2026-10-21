using System.Collections;
using System.Collections.Generic;
using NQTrung;
using UnityEngine;
public class AttackEnemyTut : BaseLogicTut
{

    public override IEnumerator Run(StepData stepData)
    {
        QuestCounterIds.DestroySpaceship.ResetQuestAmountData();
        
        //while (QuestCounterIds.DestroySpaceship.GetQuestData().questAmount < stepData.killSpaceship)
        //{
        //    yield return null;
        //}

        yield return new WaitForSeconds(8);

        Logs.Info("AttackEnemyTut Done");

    }
}