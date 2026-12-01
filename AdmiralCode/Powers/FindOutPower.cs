using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Admiral.AdmiralCode.Powers;

public sealed class FindOutPower : AdmiralPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (this.Owner.Player == null || side is CombatSide.Enemy)
            return;
        
        await CardPileCmd.Shuffle(choiceContext, this.Owner.Player);
        while (PileType.Exhaust.GetPile(this.Owner.Player).Cards.Any())
            await CardPileCmd.Add(PileType.Exhaust.GetPile(this.Owner.Player).Cards.First(), PileType.Discard);
        while (PileType.Draw.GetPile(this.Owner.Player).Cards.Any())
            await CardPileCmd.Add(PileType.Draw.GetPile(this.Owner.Player).Cards.First(), PileType.Exhaust);
        await CardPileCmd.Shuffle(choiceContext, this.Owner.Player);
        
        await PowerCmd.Remove(this);
    }

}