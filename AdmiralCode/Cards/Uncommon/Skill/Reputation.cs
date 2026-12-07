using Admiral.AdmiralCode.Keywords;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Admiral.AdmiralCode.Cards.Uncommon.Skill;

public sealed class Reputation() : AdmiralCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(6, ValueProp.Move)];
    protected override void OnUpgrade() => this.DynamicVars.Block.UpgradeValueBy(2);
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(AdmiralKeywords.Prosper)];
    private bool HasPlayedTreasureThisCombat => CombatManager.Instance.History.Entries.OfType<CardPlayFinishedEntry>().Any(c => c.CardPlay.Player == this.Owner && c.CardPlay.Card.Keywords.Contains(AdmiralKeywords.Treasure));
    protected override bool ShouldGlowGoldInternal => HasPlayedTreasureThisCombat;
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, cardPlay);
            
    }
    protected override CardLocation GetResultLocationForCardPlay()
    {
        CardLocation locationForCardPlay = base.GetResultLocationForCardPlay();
        if (locationForCardPlay.pileType == PileType.Discard && HasPlayedTreasureThisCombat)
            locationForCardPlay.pileType = PileType.Hand;
        return locationForCardPlay;
    }
}