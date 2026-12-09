using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Admiral.AdmiralCode.Relics.CharacterRelics.Rare;

public sealed class Pepperbox : AdmiralRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(2M, ValueProp.Unpowered)];
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != this.Owner)
            return;
        ICombatState combatState = player.Creature.CombatState!;
        if (this.Owner.PlayerCombatState!.TurnNumber != 1)
            return;
        this.Flash();
        int hits = this.Owner.Relics.Count();
        for (; hits > 0; hits--)
        {
            Creature? target = combatState.Enemies.FirstOrDefault(c => c.IsAlive);
            if (target == null)
                continue;
            VfxCmd.PlayOnCreature(target, "vfx/vfx_attack_slash");
            await CreatureCmd.Damage(choiceContext, target, this.DynamicVars.Damage, this.Owner.Creature);
        }
    }
}