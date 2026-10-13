using UnityEngine;

namespace Solar
{
    public enum ProjectileType
    {
        Directional,
        NonDirectional
    }

    public enum SkillType
    {
        AOE,
        Range
    }

    //public enum CharacterName
    //{
    //    None,
    //    Planet1 = 1,
    //}

    //public enum EnemyName
    //{
    //    Demon,
    //    Zombie,
    //    Slime,
    //    Skeleton,
    //    Alien,
    //    Buffalo,
    //}

    //public enum BattleState
    //{
    //    Null,
    //    Attack,
    //    Waiting,
    //    EndBattle,
    //}

    //public enum BoosterName
    //{
    //    Healing,
    //    SpeedUp,
    //    //SpeedDown,
    //    DoubleDamage,
    //    Coin,
    //    ExpSmall,
    //    ExpMedium,
    //    ExpBig,
    //    Shield,
    //}

    public enum BuffStatType
    {
        AttackDmg,
        AttackSpeedRate,
        AttackRange,
        WeaponSpeed,
        WeaponSize,
        MaxHp,
        MoveSpeed,
        AttackTurn,
        BulletAmount,
        SpreadStepAngle,
        HorizontalSpacing,
        EXPGain,
        BoosterDuration,
        SharedHP,
        ReflectDame
    }

    public enum BuffTarget
    {
        All,
        AOE,
        Range,
        LowestHealth,
        HighestHealth,
        HighestPower,
        RandomCharater,
        Character
    }

    public enum Rarity
    {
        Common,
        Rare,
        Epic, 
        Legend
    }

    public enum RewardType
    {
        Gold,
        Gem,
        Armor,
        Weapon,
        Health,
        Energy,
        XP,
    }
}
