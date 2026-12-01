using Admiral.AdmiralCode.Powers;
using Admiral.AdmiralCode.Variables;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Admiral.AdmiralCode.Cards.Rare.Power;

public sealed class SecondNature() : AdmiralCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new LoadVar(1)];
    protected override void OnUpgrade() => this.AddKeyword(CardKeyword.Innate);
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SecondNaturePower>(choiceContext, this.Owner.Creature, DynamicVars["Load"].IntValue, this.Owner.Creature, this);
    }
}