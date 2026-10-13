using Solar;
using UnityEngine;

[CreateAssetMenu(fileName = "BuffSpeed", menuName = "Buff/BuffSpeed")]
public class BuffSpeed : BaseBuff
{
    protected override void OnBuffTrigger(Player player)
    {
        base.OnBuffTrigger(player);
        float speedPercent = (float)LevelConfig[_context.buffData.buffLevel].buffValue / 100;
        player.BuffSpeed(speedPercent);
    }
}
