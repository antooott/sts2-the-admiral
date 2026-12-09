using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Admiral.AdmiralCode.Relics.CharacterRelics.Rare;

public sealed class DelayedShipment : AdmiralRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != this.Owner || this.Owner.PlayerCombatState!.TurnNumber != 3)
            return;
        this.Flash();
        await CardPileCmd.Draw(choiceContext, (Decimal) (CardPile.MaxCardsInHand - this.Owner.PlayerCombatState.Hand.Cards.Count), this.Owner);
    }
}