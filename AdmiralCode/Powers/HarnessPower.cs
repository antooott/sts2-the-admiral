using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Admiral.AdmiralCode.Powers;

public sealed class HarnessPower : AdmiralPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
    protected override bool IsVisibleInternal => false;

    private CardModel? _linkedCard = null;

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        if (this.Owner.Player == null)
        {
            await PowerCmd.Remove(this);
            return;
        }
        this._linkedCard = this.Owner.Player.RunState.Rng.CombatCardSelection.NextItem<CardModel>((IEnumerable<CardModel>) PileType.Hand.GetPile(this.Owner.Player).Cards.Where(c => c.Type == CardType.Attack));
        if (this._linkedCard == null)
            await PowerCmd.Remove(this);
    }

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource,
        CardPlay? cardPlay)
    {
        return this._linkedCard == null || cardSource != this._linkedCard
            ? base.ModifyDamageAdditive(target, amount, props, dealer, cardSource, cardPlay)
            : this.Amount;
    }
}