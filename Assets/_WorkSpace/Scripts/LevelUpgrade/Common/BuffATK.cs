using Solar;
using UnityEngine;

[CreateAssetMenu(fileName = "BuffATK", menuName = "Buff/BuffATK")]
public class BuffATK : BaseBuff
{
    protected override void OnBuffTrigger(Player player)
    {
        base.OnBuffTrigger(player);
        float atkPercent = (float)LevelConfig[_context.buffData.buffLevel].buffValue / 100;
        player.BuffATK(atkPercent);
    }
}
