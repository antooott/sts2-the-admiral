using Admiral.AdmiralCode.Cards.Common.Skill;
using Admiral.AdmiralCode.Cards.Rare.Skill;
using Admiral.AdmiralCode.Cards.Uncommon.Skill;
using Admiral.AdmiralCode.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Admiral.AdmiralCode.Powers;

public sealed class FishingTripPower : AdmiralPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(AdmiralKeywords.Catch)];
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != this.Owner.Player)
            return;
        int count = this.Amount;
        for (; count > 0; count--)
        {
            CardModel? card = CardFactory.GetDistinctForCombat(player, ModelDb.CardPool<TokenCardPool>().GetUnlockedCards(player.UnlockState, player.RunState.CardMultiplayerConstraint).Where<CardModel>((Func<CardModel, bool>) (c => PondFishing.CatchPool.Contains(c.Title) || CoastalFishing.CatchPool.Contains(c.Title) || HighSeaFishing.CatchPool.Contains(c.Title))), 1, player.RunState.Rng.CombatCardGeneration).FirstOrDefault<CardModel>();
            if (card == null)
                return;
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, player);
        }
        await PowerCmd.Remove((PowerModel) this);
    }
}