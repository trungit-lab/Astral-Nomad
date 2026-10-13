using DG.Tweening;
using Solar;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEatStardush : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private float pullRadius = 3f; 
    [SerializeField] private float pullDuration = 0.5f;
    [SerializeField] private Ease pullEase = Ease.InOutSine; 

    private void Start()
    {
        InvokeRepeating(nameof(Check), 0, 0.1f);
    }

    private void Check()
    {
        EatCheck(StardushSpawner.ins.CreatedMasses, false);
        EatCheck(StardushSpawner.ins.explosionStarDushes, false);
        EatCheck(StardushSpawner.ins.tutorialStarDushes, true);
    }

    private void EatCheck(List<GameObject> masses, bool isTutorial)
    {
      
        for (int i = masses.Count - 1; i >= 0; i--)
        {
            if (masses[i] == null || !masses[i].activeInHierarchy) continue;

            Transform m = masses[i].transform;
            float distance = Vector2.Distance(transform.position, m.position);

            if (distance <= pullRadius)
            {
                PullMass(m);
            }

            if (distance <= transform.localScale.x * 1.5f)
            {
                GameObject massObj = masses[i];
                LogicEat();
                
                if (isTutorial)
                {
                    StardushSpawner.ins.tutorialStarDushes.Remove(massObj);
                }
                else
                {
                    StardushSpawner.ins.RemoveMass(massObj);
                }
                
                StardushSpawner.ins.ReturnToPool(massObj);
            }
        }
    }

    private void PullMass(Transform mass)
    {
        mass.DOKill();

        mass.DOMove(transform.position, pullDuration)
            .SetEase(pullEase);
    }

    private void LogicEat()
    {
        int exp = (int)(1 + player.MassGainAmplification);
        //exp = 40;
        //player.rb.mass += exp;
        player.GainNewMass(exp);
        player.UpdatePlanetsUI(exp);

        QuestCounterIds.AbsorbStardust.UpdateQuestData(1);
        //CollectedResourcesManager.instance.CollectingDarkMatter(1);

        StageDataTypes.CollectStardust.AddStageData(1);
        GameManager.instance.OnGainExp?.Invoke();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, pullRadius);
    }
}
