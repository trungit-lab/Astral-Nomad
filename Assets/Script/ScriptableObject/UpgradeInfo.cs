using UnityEngine;

public enum StatToUpgradeTypes
{
    speed,
    controllability,
    massGained,
    dmgResistance,
    shieldPower,
    shieldRecoverRate,
    technologyBoost,
    moreUnit,
    pointRate
}

public enum UpgradeTypes
{
    Percentage,                 // for example: 20 -> 20%
    FixedAmount                 // for example: 2 -> 2 planets
}

[CreateAssetMenu(fileName = "UpgradeInfo", menuName = "Scriptable Objects/UpgradeInfo")]

public class UpgradeInfo : ScriptableObject
{
    public string name;
    public Sprite icon;
    public StatToUpgradeTypes statType;
    public UpgradeTypes upgradeType;
    public string description;
}
