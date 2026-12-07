using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Admiral.AdmiralCode.Cards.Uncommon.Skill;

public sealed class JollyRoger() : AdmiralCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AllAllies)
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<VigorPower>(8M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VigorPower>()];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<Creature> teammates = this.CombatState!.GetTeammatesOf(this.Owner.Creature).Where<Creature>((Func<Creature, bool>) (c => c.IsAlive && c.IsPlayer)).ToList<Creature>();
        for (int i = 0; i < teammates.Count; ++i)
            await CreatureCmd.TriggerAnim(teammates[i], "Cast", i == teammates.Count - 1 ? teammates[i].Player!.Character.CastAnimDelay : 0.0f);
        await PowerCmd.Apply<VigorPower>(choiceContext, (IEnumerable<Creature>) teammates, DynamicVars["VigorPower"].BaseValue, this.Owner.Creature, this);
    }
    protected override void OnUpgrade() => DynamicVars["VigorPower"].UpgradeValueBy(3M);
}