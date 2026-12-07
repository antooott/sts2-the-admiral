using Admiral.AdmiralCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Admiral.AdmiralCode.Cards.Uncommon.Skill;

public sealed class HighTide() : AdmiralCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<RiptidePower>(1M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<RiptidePower>()];
    protected override void OnUpgrade() => DynamicVars["RiptidePower"].UpgradeValueBy(1M);
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await PowerCmd.Apply<RiptidePower>(choiceContext, cardPlay.Target, this.DynamicVars["RiptidePower"].BaseValue, this.Owner.Creature, (CardModel) this);
        int riptide = cardPlay.Target.GetPowerAmount<RiptidePower>();
        await PowerCmd.Apply<RiptidePower>(choiceContext, cardPlay.Target, riptide, this.Owner.Creature, (CardModel) this);
    }
}