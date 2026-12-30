using System.Reflection;
using BaseLib.Hooks;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace Admiral.AdmiralCode.Powers;

public sealed class RiptidePower : AdmiralPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    public override string CustomPackedIconPath => _strikedLastTurn ? "Admiral/images/powers/riptide_power_active.png" : "Admiral/images/powers/riptide_power.png";
    public override string CustomBigIconPath => _strikedLastTurn ? "Admiral/images/powers/big/riptide_power_active.png" : "Admiral/images/powers/big/riptide_power.png";

    public override Color AmountLabelColor => PowerModel._normalAmountLabelColor;
    private Boolean _strikedLastTurn = false;
    private readonly Color _overlayColor = new("04e5f9");
    
    public override IEnumerable<HealthBarForecastSegment> GetHealthBarForecastSegments(HealthBarForecastContext context)
    {
        HealthBarForecastSegment segment = new HealthBarForecastSegment(_strikedLastTurn ? this.Amount : 0, _overlayColor, HealthBarForecastDirection.FromRight);
        return [segment];
    }

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        if (!CombatManager.Instance.History.CardPlaysFinished.Any(c => c.HappenedThisTurn(this.CombatState) && c.CardPlay.Card.Tags.Contains(CardTag.Strike) && c.CardPlay.Target == this.Owner))
            return Task.CompletedTask;
        
        _strikedLastTurn = true;
        ReloadIcon();
        StartPulsing();
        return Task.CompletedTask;
    }

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains<Creature>(this.Owner) || !_strikedLastTurn)
            return;
        _strikedLastTurn = false;
        await this.Trigger();
        if (this.Owner.IsDead)
            return;
        ReloadIcon();
        StopPulsing();
    }
    
    public async Task Trigger()
    {
        await CreatureCmd.Damage((PlayerChoiceContext) new ThrowingPlayerChoiceContext(), this.Owner, (Decimal) this.Amount, ValueProp.Unblockable | ValueProp.Unpowered, null, null);
        if (this.Owner.IsAlive)
            await Cmd.CustomScaledWait(0.1f, 0.25f);
    }

    public override Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if (target != this.Owner || CombatState.CurrentSide != CombatSide.Player || cardSource == null || !cardSource.Tags.Contains(CardTag.Strike))
            return Task.CompletedTask;
        _strikedLastTurn = true;
        ReloadIcon();
        StartPulsing();
        return Task.CompletedTask;
    }
    
    private void ReloadIcon()
    {
        FieldInfo? stateDisplayFieldInfo = typeof(NCreature).GetField("_stateDisplay", BindingFlags.NonPublic | BindingFlags.Instance);
        if (stateDisplayFieldInfo == null) return;
        
        object? stateDisplay = stateDisplayFieldInfo.GetValue(NCombatRoom.Instance?.GetCreatureNode(Owner));
        if (stateDisplay == null) return;
        
        FieldInfo? powerContainerFieldInfo = typeof(NCreatureStateDisplay).GetField("_powerContainer", BindingFlags.NonPublic | BindingFlags.Instance);
        if (powerContainerFieldInfo == null) return;
        
        object? powerContainer = powerContainerFieldInfo.GetValue((NCreatureStateDisplay) stateDisplay);
        if (powerContainer == null) return;
        
        FieldInfo? powerNodesFieldInfo = typeof(NPowerContainer).GetField("_powerNodes", BindingFlags.NonPublic | BindingFlags.Instance);
        if (powerNodesFieldInfo == null) return;
        
        object? powerNodes = powerNodesFieldInfo.GetValue((NPowerContainer) powerContainer);
        if (powerNodes == null) return;
        
        {
            foreach (NPower powerNode in (IEnumerable<NPower>) powerNodes)
            {
                if (powerNode.Model != this) continue;
                MethodInfo? privateMethod = typeof(NPower).GetMethod("Reload", BindingFlags.NonPublic | BindingFlags.Instance);
                if (privateMethod == null) continue;
                privateMethod.Invoke(powerNode, []);
                break;
            }
        }
    }
}