using Admiral.AdmiralCode.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Admiral.AdmiralCode.Relics.CharacterRelics.Uncommon;

public class Lifebuoy : AdmiralRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(4M, ValueProp.Unpowered)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block), HoverTipFactory.FromKeyword(AdmiralKeywords.Catch), HoverTipFactory.FromKeyword(AdmiralKeywords.Treasure)];
    private bool _usedThisTurn;
    public bool UsedThisTurn
    {
        get => this._usedThisTurn;
        private set
        {
            if (this._usedThisTurn == value)
                return;
            this.AssertMutable();
            this._usedThisTurn = value;
        }
    }
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (this.UsedThisTurn || cardPlay.Player != this.Owner || (!cardPlay.Card.Keywords.Contains(AdmiralKeywords.Catch) && !cardPlay.Card.Keywords.Contains(AdmiralKeywords.Treasure)))
            return;
        this.Flash();
        this.UsedThisTurn = true;
        await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, null);
    }

    public override Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
    {
        this.UsedThisTurn = false;
        return base.AfterPlayerTurnStart(choiceContext, player);
    }
}