using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Admiral.AdmiralCode.Powers;

public sealed class RisingWavePower : AdmiralPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
    public override async Task AfterSideTurnStartLate(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains<Creature>(this.Owner))
            return;
        Decimal calcVigor = Math.Floor((Decimal) this.Owner.GetPowerAmount<VigorPower>() / this.Amount);
        this.Flash();
        await PowerCmd.Apply<VigorPower>((PlayerChoiceContext) new ThrowingPlayerChoiceContext(), this.Owner, calcVigor, this.Owner, null);
    }
}