using Solar;
using UnityEngine;

[CreateAssetMenu(fileName = "BuffMassGain", menuName = "Buff/BuffMassGain")]
public class BuffMassGain : BaseBuff
{
    protected override void OnBuffTrigger(Player player)
    {
        base.OnBuffTrigger(player);

        float massGainPercent = (float)LevelConfig[_context.buffData.buffLevel].buffValue / 100;
        player.BuffMassGain(massGainPercent);
    }
}
