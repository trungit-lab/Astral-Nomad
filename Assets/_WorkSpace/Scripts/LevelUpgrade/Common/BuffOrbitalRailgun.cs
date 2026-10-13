using Solar;
using UnityEngine;

[CreateAssetMenu(fileName = "BuffOrbitalRailgun", menuName = "Buff/BuffOrbitalRailgun")]
public class BuffOrbitalRailgun : BaseBuff
{
    protected override void OnBuffTrigger(Player player)
    {
        base.OnBuffTrigger(player);

        int level = _context.buffData.buffLevel;
        player.AddAbility(id, level);

        if(player.listSatellites != null && player.listSatellites.Count > 0)
        {
            foreach (var p in player.listSatellites)
            {
                var laser = p.orbitalRailgun;
                if (laser != null)
                {
                    laser.gameObject.SetActive(level > 0);
                    laser.CaculateStatsByLevel(level);
                }
            }
        }
    }
}


