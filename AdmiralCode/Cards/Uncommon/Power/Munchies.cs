using Admiral.AdmiralCode.Cards.Common.Skill;
using Admiral.AdmiralCode.Keywords;
using Admiral.AdmiralCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Admiral.AdmiralCode.Cards.Uncommon.Power;

public sealed class Munchies() : AdmiralCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<MunchiesPower>(1M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(AdmiralKeywords.Catch), HoverTipFactory.FromCard<PondFishing>()];
    protected override void OnUpgrade() => this.EnergyCost.UpgradeBy(-1);
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat((CardModel) this.CombatState!.CreateCard<PondFishing>(this.Owner), PileType.Draw, this.Owner, CardPilePosition.Random));
        await PowerCmd.Apply<MunchiesPower>(choiceContext, Owner.Creature,
            DynamicVars["MunchiesPower"].IntValue, Owner.Creature, this);
    }
}