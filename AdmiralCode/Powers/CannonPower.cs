using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Admiral.AdmiralCode.Powers;

public sealed class CannonPower : AdmiralPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override Color AmountLabelColor => PowerModel._normalAmountLabelColor;
    public override bool ShouldPlayVfx => false;
    public override bool ShouldAllowHitting(Creature creature) => creature.IsAlive;
    public override bool ShouldPowerBeRemovedAfterOwnerDeath() => false;
    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        if (this.Owner is not { IsPet: true, Name: "Cannon" })
            await PowerCmd.Remove(this);
        this.GetInternalData<CannonPower.Data>().AbsorbedDamage = 0M;
    }
    
    protected override object InitInternalData() => (object) new CannonPower.Data();
    private class Data
    {
        public Decimal AbsorbedDamage;
    }
    
    public override Decimal ModifyHpLostAfterOsty(
        Creature target,
        Decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        DamagePreviewTiming timing)
    {
        if (!this.Owner.IsAlive || target != this.Owner.PetOwner?.Creature || this.Owner.IsDead || !props.IsPoweredAttack())
            return amount;

        Decimal cannonHp = this.Owner.CurrentHp;
        this.GetInternalData<CannonPower.Data>().AbsorbedDamage = Math.Min(cannonHp, amount);
        return Math.Max(0M, amount - this.GetInternalData<CannonPower.Data>().AbsorbedDamage);
    }

    public override async Task AfterModifyingHpLostAfterOsty()
    {
        if (this.GetInternalData<CannonPower.Data>().AbsorbedDamage <= 0)
            return;
        
        await CreatureCmd.Damage((PlayerChoiceContext) new ThrowingPlayerChoiceContext(), this.Owner, this.GetInternalData<CannonPower.Data>().AbsorbedDamage, ValueProp.Unblockable | ValueProp.Unpowered, null, null);
        this.GetInternalData<CannonPower.Data>().AbsorbedDamage = 0M;
    }

    public override bool ShouldCreatureBeRemovedFromCombatAfterDeath(Creature creature) => creature != this.Owner;
}