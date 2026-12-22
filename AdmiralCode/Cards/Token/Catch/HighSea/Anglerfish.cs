using Admiral.AdmiralCode.Cards.Common.Skill;
using Admiral.AdmiralCode.Cards.Rare.Skill;
using Admiral.AdmiralCode.Cards.Uncommon.Skill;
using Admiral.AdmiralCode.Keywords;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace Admiral.AdmiralCode.Cards.Token.Catch.HighSea;

[Pool(typeof(TokenCardPool))]
public sealed class Anglerfish() : AdmiralCard(0, CardType.Skill, CardRarity.Token, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, AdmiralKeywords.Catch];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5M, ValueProp.Move), new EnergyVar(2)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, cardPlay);
        await PlayerCmd.GainEnergy((Decimal) this.DynamicVars.Energy.BaseValue, this.Owner);
        if (this.IsUpgraded)
        {
            for (int i = 3; i > 0; --i)
            {
                CardModel? card = CardFactory.GetDistinctForCombat(this.Owner, ModelDb.CardPool<TokenCardPool>().GetUnlockedCards(this.Owner.UnlockState, this.Owner.RunState.CardMultiplayerConstraint).Where<CardModel>((Func<CardModel, bool>) (c => HighSeaFishing.CatchPool.Contains(c.Title))), 1, this.Owner.RunState.Rng.CombatCardGeneration).FirstOrDefault<CardModel>();
                if (card == null)
                    return;
                await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, this.Owner);
            }
        }
        else
        {
            CardModel? coastalCard = CardFactory.GetDistinctForCombat(this.Owner, ModelDb.CardPool<TokenCardPool>().GetUnlockedCards(this.Owner.UnlockState, this.Owner.RunState.CardMultiplayerConstraint).Where<CardModel>((Func<CardModel, bool>) (c => CoastalFishing.CatchPool.Contains(c.Title))), 1, this.Owner.RunState.Rng.CombatCardGeneration).FirstOrDefault<CardModel>();
            if (coastalCard != null)
                await CardPileCmd.AddGeneratedCardToCombat(coastalCard, PileType.Hand, this.Owner);
        
            CardModel? pondCard = CardFactory.GetDistinctForCombat(this.Owner, ModelDb.CardPool<TokenCardPool>().GetUnlockedCards(this.Owner.UnlockState, this.Owner.RunState.CardMultiplayerConstraint).Where<CardModel>((Func<CardModel, bool>) (c => PondFishing.CatchPool.Contains(c.Title))), 1, this.Owner.RunState.Rng.CombatCardGeneration).FirstOrDefault<CardModel>();
            if (pondCard == null)
                return;
            await CardPileCmd.AddGeneratedCardToCombat(pondCard, PileType.Hand, this.Owner);
        }
    }
}