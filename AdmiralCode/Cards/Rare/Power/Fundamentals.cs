using Admiral.AdmiralCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Admiral.AdmiralCode.Cards.Rare.Power;

public class Fundamentals() : AdmiralCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<FundamentalsPower>(2M)];
    protected override void OnUpgrade() => this.DynamicVars["FundamentalsPower"].UpgradeValueBy(1M);
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<FundamentalsPower>(choiceContext, this.Owner.Creature, this.DynamicVars["FundamentalsPower"].BaseValue, this.Owner.Creature, this);
    }
}