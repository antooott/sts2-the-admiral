using Admiral.AdmiralCode.CardPiles;
using Admiral.AdmiralCode.Commands;
using Admiral.AdmiralCode.Keywords;
using Admiral.AdmiralCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Admiral.AdmiralCode.Cards.Rare.Skill;

public sealed class Improvise() : AdmiralCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(5)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<CannonPower>(), HoverTipFactory.Static(AdmiralKeywords.LoadCardsHoverTip)];
    protected override void OnUpgrade() => this.DynamicVars.Cards.UpgradeValueBy(2);
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int count = DynamicVars.Cards.IntValue;
        for (; count > 0; --count)
        {
            await CardPileCmd.ShuffleIfNecessary(choiceContext, cardPlay.Player);
            CardModel? card = PileType.Draw.GetPile(this.Owner).Cards.ToList<CardModel>().StableShuffle<CardModel>(this.Owner.RunState.Rng.CombatCardSelection).FirstOrDefault<CardModel>();
            if (card == null)
                break;
            await CardPileCmd.Add(card, CannonCardPile.CannonPile);
            await AdmiralCmd.LoadCannon(choiceContext, this.Owner, 1, this, 2);
        }
    }
}