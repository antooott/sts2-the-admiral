using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Admiral.AdmiralCode.Powers;

public sealed class RisingWavePower : AdmiralPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
    
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (this.Owner.Player != player)
            return;
        Decimal calcVigor = Math.Floor((Decimal) this.Owner.GetPowerAmount<VigorPower>() / this.Amount);
        await PowerCmd.Apply<VigorPower>(choiceContext, this.Owner, calcVigor, this.Owner, null);
    }
}