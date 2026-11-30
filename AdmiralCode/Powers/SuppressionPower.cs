using MegaCrit.Sts2.Core.Entities.Powers;

namespace Admiral.AdmiralCode.Powers;

public sealed class SuppressionPower : AdmiralPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}
