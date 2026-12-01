using Admiral.AdmiralCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Admiral.AdmiralCode.Cards.Rare.Skill;

public sealed class FlipAround() : AdmiralCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override void OnUpgrade() => this.EnergyCost.UpgradeBy(-1);
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        foreach (CardModel card in (IEnumerable<CardModel>)PileType.Hand.GetPile(this.Owner).Cards)
        {
            card.EnergyCost.AddThisTurnOrUntilPlayed(-1);
            CardCmd.ApplyKeyword(card, CardKeyword.Exhaust);
        }
        
        await PowerCmd.Apply<FindOutPower>(choiceContext, Owner.Creature, 1M, Owner.Creature, this);
    }
}