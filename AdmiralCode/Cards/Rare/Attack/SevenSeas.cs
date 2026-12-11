using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Admiral.AdmiralCode.Cards.Rare.Attack;

public sealed class SevenSeas() : AdmiralCard(77, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7, ValueProp.Move)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override void OnUpgrade() => this.RemoveKeyword(CardKeyword.Exhaust);
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue).WithHitCount(7).FromCard(this, cardPlay).Targeting(cardPlay.Target).WithHitFx(VfxCmd.slashPath).Execute(choiceContext);
    }
    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card != this || this.IsClone)
            return Task.CompletedTask;
        
        int amount = 0;
        foreach (PowerReceivedEntry entry in CombatManager.Instance.History.Entries.OfType<PowerReceivedEntry>().Where(e => e.Power is VigorPower))
            amount +=  (int) entry.Amount;
        this.ReduceCostBy(amount);
        
        return Task.CompletedTask;
    }

    public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if (power is not VigorPower || power.Amount <= 0 || power.Owner != this.Owner.Creature)
            return base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);
        this.ReduceCostBy((int) amount);
        return Task.CompletedTask;
    }

    private void ReduceCostBy(int amount) => this.EnergyCost.AddThisCombat(-amount);
}