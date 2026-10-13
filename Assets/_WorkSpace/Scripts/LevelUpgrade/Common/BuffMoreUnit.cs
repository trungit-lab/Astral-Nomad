using Solar;
using UnityEngine;

[CreateAssetMenu(fileName = "BuffMoreUnit", menuName = "Buff/BuffMoreUnit")]
public class BuffMoreUnit : BaseBuff
{
    protected override void OnBuffTrigger(Player player)
    {
        base.OnBuffTrigger(player);
        int unitBonus = LevelConfig[_context.buffData.buffLevel].buffValue;
        player.BuffUnit(unitBonus);
    }
}

