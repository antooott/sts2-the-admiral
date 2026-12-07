using Admiral.AdmiralCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Admiral.AdmiralCode.Cards.Uncommon.Power;

public sealed class SeaLegs() : AdmiralCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<SeaLegsPower>(2M)];
    protected override void OnUpgrade() => this.DynamicVars["SeaLegsPower"].UpgradeValueBy(1M);
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StrengthPower>(), HoverTipFactory.FromPower<DexterityPower>()];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SeaLegsPower>(choiceContext, this.Owner.Creature, DynamicVars["SeaLegsPower"].IntValue, this.Owner.Creature, this);
        if (this.Owner.PlayerCombatState!.TurnNumber % 2 == 0)
            await PowerCmd.Apply<SeaLegsDexterityPower>(choiceContext, this.Owner.Creature, DynamicVars["SeaLegsPower"].BaseValue, this.Owner.Creature, this);
        else
            await PowerCmd.Apply<SeaLegsStrengthPower>(choiceContext, this.Owner.Creature, DynamicVars["SeaLegsPower"].BaseValue, this.Owner.Creature, this);
    }
}