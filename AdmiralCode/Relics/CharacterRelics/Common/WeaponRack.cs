using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Admiral.AdmiralCode.Relics.CharacterRelics.Common;

public sealed class WeaponRack : AdmiralRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VigorPower>()];
    public override async Task AfterPlayerTurnStartLate(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != this.Owner)
            return;
        int amount = PileType.Hand.GetPile(this.Owner).Cards.Count(c => c.Type == CardType.Attack);
        this.Flash();
        await PowerCmd.Apply<VigorPower>(choiceContext, this.Owner.Creature, amount, this.Owner.Creature, null);
    }
}