using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Admiral.AdmiralCode.Cards.Uncommon.Skill;

public sealed class FieldExperience() : AdmiralCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(0)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override void OnUpgrade() => AddKeyword(CardKeyword.Retain);
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VigorPower>()];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(this.Owner.Creature, "Cast", this.Owner.Character.CastAnimDelay);
        await CardPileCmd.Draw(choiceContext, (Decimal) CombatManager.Instance.History.Entries.OfType<PowerReceivedEntry>().Count(p => p.Power is VigorPower), this.Owner);
    }

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        this.DynamicVars.Cards.BaseValue = CombatManager.Instance.History.Entries.OfType<PowerReceivedEntry>()
            .Count(p => p.Power is VigorPower);
        return base.AfterCardEnteredCombat(card);
    }

    public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if (this.Owner != power.Owner.Player || power is not VigorPower || amount <= 0)
            return base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);
        this.DynamicVars.Cards.BaseValue += 1;
        return base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);
    }
}