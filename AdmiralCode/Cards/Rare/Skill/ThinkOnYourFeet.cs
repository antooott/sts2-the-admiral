using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Admiral.AdmiralCode.Cards.Rare.Skill;

public sealed class ThinkOnYourFeet() : AdmiralCard(1, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(8M, ValueProp.Move), new PowerVar<VigorPower>(8M), new DynamicVar("Power", 1M)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];
    protected override void OnUpgrade()
    {
        this.DynamicVars.Block.UpgradeValueBy(4M);
        this.DynamicVars["VigorPower"].UpgradeValueBy(4M);
    }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        if (cardPlay.Target.Monster!.IntendsToAttack)
        {
            await PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target, this.DynamicVars["Power"].BaseValue, this.Owner.Creature, (CardModel) this);
            await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, cardPlay);
        }
        else
        {
            await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, this.DynamicVars["Power"].BaseValue, this.Owner.Creature, (CardModel) this);
            await PowerCmd.Apply<VigorPower>(choiceContext, Owner.Creature, DynamicVars["VigorPower"].IntValue, Owner.Creature, this);
        }
    }
}