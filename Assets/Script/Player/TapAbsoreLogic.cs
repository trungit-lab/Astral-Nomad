using DG.Tweening;
using System.Collections.Generic;
using NQTrung;
using UnityEngine;

public class TapAbsoreLogic : MonoBehaviour
{
    [SerializeField] private Character player;
    public float duration = 0.5f;
    private Character minCharacter, hostMinCharacter, targetCharacter;



    public void AbsorbMinSatellites()
    {
       FindSatelliteToAbsorb(out var index);
        if (0 > index)
        {
            Logs.Warning("Not Found satellites to Absorb");
            return;
        }

        var character = player.listSatellites[index];
        float healAmount = 2f * character.CurrentHp;
        if (player.isPlayer)
            AudioManager.instance?.PlaySFX(Tags.Eat, player.gameObject);

        Logs.Info($"Absorbing min satellites. target Index: {index}/ {character.name}/ host: {character.host.name}");

        character.circleCollider2D.enabled = false;

        player.listSatellites.RemoveAt(index);
        // player.AddToSatellitesList();

        character.circleCollider2D.enabled = false;
        character.tf.DOScale(Vector3.zero, duration);
        DOTween.To(() => character.radius, x => character.radius = x, 0, duration)
            .OnComplete(() =>
            {
                //if (host.isPlayer)
                //    MassGainUI.Instance.StartTween(host.transform);
                SpawnPlanets.instance.DeActiveCharacter(character);
                player.CanTaptoAbsore = true;
                if (!player.isDead)
                {
                    LogicPointAbsore.instance.AddPoint(player, character);
                    player.Heal(healAmount);
                }
                character.tf.DOScale(new Vector3(1f, 1f, 1f), 0);
                //character.circleCollider2D.enabled = true;

                player.SortSatellites();
            })
            .Play();

        // if (list.Count >= 2)
        // {
        //     float angleStart = Mathf.Atan2(character.tf.position.y - player.tf.position.y, character.tf.position.x - player.tf.position.x);
        //     player.SortSatellites(list, angleStart);
        //     player.ResetAngleSatellites1();
        // }

        if (player.isPlayer) player.onSatteliteChange?.Invoke();
    }

    private void FindSatelliteToAbsorb(out int index)
    {
        index = -1;
        if (player.listSatellites == null || player.listSatellites.Count == 0)
        {
            return;
        }

        index = 0;
        var list = player.listSatellites;
        var c = list[index];
        var levelPlanet = c.GetComponent<LevelPlanet>();

        for (int i = 1; i < list.Count; i++)
        {

            if (list[i].LevelStatIndex > c.LevelStatIndex)
            {
                continue;
            }

            if (list[i].LevelStatIndex < c.LevelStatIndex || levelPlanet.currentExp > list[i].GetComponent<LevelPlanet>().currentExp)
            {
                index = i;
                c = list[index];
                levelPlanet = c.GetComponent<LevelPlanet>();
            }
        }
    }

    // public void AbsorbMin()
    // {
    //     targetCharacter = GetCharacterWithMinimumMass();
    //     if (targetCharacter != null)
    //     {
    //         hostMinCharacter = targetCharacter.host;
    //         if (hostMinCharacter != null)
    //             AbsorbCharacter(hostMinCharacter, targetCharacter);
    //     }
    // }
    // public void AbsorbCharacter(Character host, Character character)
    // {
    //     if (character.satellites1.Count > 0)
    //     {
    //         if (character.satellites2.Count > 0)
    //         {
    //             if (host.satellites1.Contains(character))
    //             {
    //                 host.satellites1.Remove(character);
    //                 host.AddToSatellitesList();
    //                 if (host.satellites1.Count >= 2)
    //                 {
    //                     float angleStart = Mathf.Atan2(character.tf.position.y - host.tf.position.y, character.tf.position.x - host.tf.position.x);
    //                     host.SortSatellites(host.satellites1, angleStart);
    //                     host.ResetAngleSatellites1();
    //                 }
    //
    //             }
    //             if (host.satellites2.Contains(character))
    //             {
    //                 host.satellites2.Remove(character);
    //                 host.AddToSatellitesList();
    //                 if (host.satellites2.Count >= 2)
    //                 {
    //                     float angleStart = Mathf.Atan2(character.tf.position.y - host.tf.position.y, character.tf.position.x - host.tf.position.x);
    //                     host.SortSatellites(host.satellites2, angleStart);
    //                     host.ResetAngleSatellites2();
    //                 }
    //             }
    //             
    //             character.circleCollider2D.enabled = false;
    //             character.tf.DOScale(Vector3.zero, duration);
    //             DOTween.To(() => character.radius, x => character.radius = x, 0, duration)
    //                 .OnComplete(() =>
    //                 {
    //                     //if (host.isPlayer)
    //                     //    MassGainUI.Instance.StartTween(host.transform);
    //                     SpawnPlanets.instance.DeActiveCharacter(character);
    //                     player.CanTaptoAbsore = true;
    //                     LogicPointAbsore.instance.AddPoint(host, character);
    //                     character.tf.DOScale(new Vector3(1f, 1f, 1f), 0);
    //                     //character.circleCollider2D.enabled = true;
    //                 })
    //                 .Play();
    //         } else
    //         {
    //             AbsorbCharacter(character, character.satellites2[0]);
    //         }
    //     } else
    //     {
    //         Character supCharacter = GetCharacterWithMinimumMass();
    //         if (supCharacter != null)
    //         {
    //             AbsorbCharacter(character, supCharacter);
    //         }
    //     }
    // }

    // private readonly Queue<Character> _queue = new Queue<Character>();
    //
    // public Character GetCharacterWithMinimumMass()
    // {
    //     minCharacter = null;
    //     float minMass = float.MaxValue;
    //
    //     // Queue<Character> queue = new Queue<Character>();
    //     _queue.Clear();
    //
    //     foreach (var satellite in player.satellites1)
    //     {
    //         _queue.Enqueue(satellite);
    //     }
    //     foreach (var satellite in player.satellites2)
    //     {
    //         _queue.Enqueue(satellite);
    //     }
    //
    //     while (_queue.Count > 0)
    //     {
    //         var current = _queue.Dequeue();
    //
    //         foreach (var satellite in current.satellites1)
    //         {
    //             _queue.Enqueue(satellite);
    //         }
    //         foreach (var satellite in current.satellites2)
    //         {
    //             _queue.Enqueue(satellite);
    //         }
    //
    //         if (current.rb.mass < minMass)
    //         {
    //             minMass = current.rb.mass;
    //             minCharacter = current;
    //         }
    //     }
    //
    //     return minCharacter;
    // }
}
