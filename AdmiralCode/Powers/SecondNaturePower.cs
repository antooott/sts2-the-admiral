using Admiral.AdmiralCode.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Admiral.AdmiralCode.Powers;

public sealed class SecondNaturePower : AdmiralPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Player != this.Owner.Player || !cardPlay.Card.Tags.Contains(CardTag.Strike))
            return;
        await AdmiralCmd.LoadCannon(choiceContext, this.Owner.Player, 1, cardPlay.Card);

    }
}