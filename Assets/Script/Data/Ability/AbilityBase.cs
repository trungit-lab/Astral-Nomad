using Solar;
using UnityEngine;

public abstract class AbilityBase : ScriptableObject
{
    public string abilityId;
    public Sprite icon;

    public float baseCooldown;

    public bool HasAbility()
    {
        var player = GameManager.instance.Player;
        if (player.BuffAbility.Count <= 0) return false;

        return player.BuffAbility.ContainsKey(abilityId);
    }
}

//public abstract class AbilityInstance
//{
//    protected AbilityBase data;
//    protected Character owner;

//    protected int level = 1;
//    protected float cooldownRemaining;

//    public bool IsReady => cooldownRemaining <= 0f;

//    public AbilityInstance(AbilityBase data, Character owner)
//    {
//        this.data = data;
//        this.owner = owner;
//    }

//    public virtual void Tick(float dt)
//    {
//        if (cooldownRemaining > 0)
//            cooldownRemaining -= dt;
//    }

//    public void TryExecute()
//    {
//        if (!IsReady) return;

//        Execute();
//        cooldownRemaining = GetCooldown();
//    }

//    protected abstract void Execute();
//    protected virtual float GetCooldown() => data.baseCooldown;
//}


