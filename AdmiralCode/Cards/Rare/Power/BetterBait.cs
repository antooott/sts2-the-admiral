using Admiral.AdmiralCode.Cards.Uncommon.Skill;
using Admiral.AdmiralCode.Keywords;
using Admiral.AdmiralCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Admiral.AdmiralCode.Cards.Rare.Power;

public sealed class BetterBait() : AdmiralCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override void OnUpgrade() => this.EnergyCost.UpgradeBy(-1);
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(AdmiralKeywords.Catch), HoverTipFactory.FromCard<CoastalFishing>()];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat((CardModel) this.CombatState!.CreateCard<CoastalFishing>(this.Owner), PileType.Draw, this.Owner, CardPilePosition.Random));
        await PowerCmd.Apply<BetterBaitPower>(choiceContext, this.Owner.Creature,
            2M, this.Owner.Creature, (CardModel)this);
    }
}