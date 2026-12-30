using BaseLib.Hooks;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Admiral.AdmiralCode.Powers;

public sealed class BurnPower : AdmiralPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override Color AmountLabelColor => PowerModel._normalAmountLabelColor;
    private readonly Color _overlayColor = new("f47c04");
    
    public override IEnumerable<HealthBarForecastSegment> GetHealthBarForecastSegments(HealthBarForecastContext context)
    {
        HealthBarForecastSegment segment = new HealthBarForecastSegment(this.Amount, _overlayColor, HealthBarForecastDirection.FromRight);
        return [segment];
    }

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains<Creature>(this.Owner))
            return;
        await CreatureCmd.Damage((PlayerChoiceContext)new ThrowingPlayerChoiceContext(), this.Owner,
            (Decimal)this.Amount, ValueProp.Unblockable | ValueProp.Unpowered, null, null);
        if (this.Owner.IsAlive)
            await Cmd.CustomScaledWait(0.1f, 0.25f);
    }
}