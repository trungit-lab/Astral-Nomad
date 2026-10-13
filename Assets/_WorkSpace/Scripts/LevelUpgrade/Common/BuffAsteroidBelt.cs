using Solar;
using UnityEngine;

[CreateAssetMenu(fileName = "BuffAsteroidBelt", menuName = "Buff/BuffAsteroidBelt")]
public class BuffAsteroidBelt : BaseBuff
{
    protected override void OnBuffTrigger(Player player)
    {
        base.OnBuffTrigger(player);

        int level = _context.buffData.buffLevel;
        player.AddAbility(id, level);
        player.GetComponent<Shield>().CaculateStatsByLevel(level);
        HUDSystem.Instance.GetActivePanel<InGamePanel>().SetShieldUI(true);
    }
}


