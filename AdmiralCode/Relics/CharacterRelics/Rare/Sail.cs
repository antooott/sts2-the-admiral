using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Admiral.AdmiralCode.Relics.CharacterRelics.Rare;

public sealed class Sail : AdmiralRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(22M, ValueProp.Unpowered)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block)];
    public override async Task AfterBlockCleared(Creature creature)
    {
        if (creature != this.Owner.Creature || this.Owner.PlayerCombatState!.TurnNumber != 4)
            return;
        this.Flash();
        await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, null);
    }
}