using Admiral.AdmiralCode.Cards.Common.Skill;
using Admiral.AdmiralCode.Cards.Rare.Skill;
using Admiral.AdmiralCode.Cards.Uncommon.Attack;
using Admiral.AdmiralCode.Cards.Uncommon.Skill;
using Admiral.AdmiralCode.Keywords;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Admiral.AdmiralCode.Relics.CharacterRelics.Uncommon;

public sealed class ShipsTreasury : AdmiralRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(AdmiralKeywords.Treasure)];

    public override async Task BeforeHandDraw(
        Player player,
        PlayerChoiceContext choiceContext,
        ICombatState combatState)
    {
        if (player != this.Owner || this.Owner.PlayerCombatState!.TurnNumber != 1)
            return;
        this.Flash();
        CardModel? treasure = CardFactory.GetDistinctForCombat(this.Owner, ModelDb
            .CardPool<TokenCardPool>()
            .GetUnlockedCards(this.Owner.UnlockState, this.Owner.RunState.CardMultiplayerConstraint)
            .Where<CardModel>(
                (Func<CardModel, bool>) (c =>
                    Recovery.TreasurePool.Contains(c.Title)
                    || TradePort.TreasurePool.Contains(c.Title)
                    || BoardShip.TreasurePool.Contains(c.Title)
                    || Expedition.TreasurePool.Contains(c.Title)
                    || TreasureMap.TreasurePool.Contains(c.Title)
                    || Augury.TreasurePool.Contains(c.Title))
                ), 1, this.Owner.RunState.Rng.CombatCardGeneration)
            .FirstOrDefault<CardModel>();
        if (treasure == null)
            return;
        await CardPileCmd.AddGeneratedCardToCombat(treasure, PileType.Hand, this.Owner);
    }
}