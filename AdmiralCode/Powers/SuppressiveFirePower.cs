using MegaCrit.Sts2.Core.Entities.Powers;

namespace Admiral.AdmiralCode.Powers;

public sealed class SuppressiveFirePower : AdmiralPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}
