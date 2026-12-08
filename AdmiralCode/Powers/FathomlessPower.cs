using Admiral.AdmiralCode.Rewards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Rooms;

namespace Admiral.AdmiralCode.Powers;

public class FathomlessPower : AdmiralPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Vigorous>();
    public override Task AfterCombatEnd(CombatRoom room)
    {
        if (this.Owner.Player == null)
            return Task.CompletedTask;
        for (int index = 0; index < this.Amount; ++index)
            room.AddExtraReward(this.Owner.Player, new EightVigorousEnchantmentReward(this.Owner.Player) );
        return Task.CompletedTask;
    }
}