using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Admiral.AdmiralCode.Cards.Rare.Skill;

public sealed class Curiosity() : AdmiralCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override void OnUpgrade() => AddKeyword(CardKeyword.Retain);
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> list = (await CardSelectCmd.FromHandForDiscard(choiceContext, this.Owner, new CardSelectorPrefs(this.SelectionScreenPrompt, 0, 999999999),null, (AbstractModel) this)).ToList<CardModel>();
        if (list.Count == 0)
            return;
        await CardCmd.DiscardAndDraw(choiceContext, list, list.Count);
    }
    protected override CardLocation GetResultLocationForCardPlay()
    {
        CardLocation locationForCardPlay = base.GetResultLocationForCardPlay();
        if (locationForCardPlay.pileType == PileType.Discard)
            locationForCardPlay.pileType = PileType.Hand;
        return locationForCardPlay;
    }
}