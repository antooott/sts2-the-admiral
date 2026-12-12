using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace Admiral.AdmiralCode.Relics.StarterRelic;

public sealed class StarterUpgrade : AdmiralRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(10M, ValueProp.Unpowered), new BlockVar("RepeatableBlock", 3M, ValueProp.Unpowered)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block), HoverTipFactory.FromPower<VigorPower>()];
    private bool _usedThisCombat;
    public bool UsedThisCombat
    {
        get => this._usedThisCombat;
        private set
        {
            if (this._usedThisCombat == value)
                return;
            this.AssertMutable();
            this._usedThisCombat = value;
        }
    }
    
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if (this.Owner != power.Owner.Player || power is not VigorPower || amount <= 0)
            return;
        this.Flash();
        await CreatureCmd.GainBlock(this.Owner.Creature, (BlockVar) this.DynamicVars["RepeatableBlock"], null);

        if (this.UsedThisCombat)
            return;
        this.UsedThisCombat = true;
        await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, null);
    }
    
    public override Task AfterCombatEnd(CombatRoom _)
    {
        this.UsedThisCombat = false;
        return Task.CompletedTask;
    }
}