using Solar;
using UnityEngine;

[CreateAssetMenu(fileName = "BuffMaxHP", menuName = "Buff/BuffMaxHP")]
public class BuffMaxHP : BaseBuff
{
    protected override void OnBuffTrigger(Player player)
    {
        base.OnBuffTrigger(player);

        float hpPercent = (float)LevelConfig[_context.buffData.buffLevel].buffValue / 100;
        player.BuffHP(hpPercent);
    }
}
