using Solar;
using UnityEngine;

[CreateAssetMenu(fileName = "BuffSolarFlare", menuName = "Buff/BuffSolarFlare")]
public class BuffSolarFlare : BaseBuff
{
    protected override void OnBuffTrigger(Player player)
    {
        base.OnBuffTrigger(player);

        int level = _context.buffData.buffLevel;
        player.AddAbility(id, level);

        if(player.flareEffect != null) player.flareEffect.CaculateStatsByLevel(level);
    }
}


