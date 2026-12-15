using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Admiral.AdmiralCode.Cards.Rare.Skill;

public sealed class BathTime() : AdmiralCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [(DynamicVar) new CalculationBaseVar(0M), (DynamicVar) new CalculationExtraVar(3M), (DynamicVar) new CalculatedVar("CalculatedVigor").WithMultiplier((card, target) => PileType.Hand.GetPile(card.Owner).Cards.Where(c => c != card).ToList<CardModel>().Count)];
    //protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<VigorPower>(3), ..MakeCalculatedVar("Vigor",0, (card, target) => PileType.Hand.GetPile(card.Owner).Cards.Where(c => c != card).ToList<CardModel>().Count)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VigorPower>()];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override void OnUpgrade() => this.DynamicVars.CalculationExtra.UpgradeValueBy(1M);
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<VigorPower>(choiceContext, Owner.Creature, (Decimal) ((CalculatedVar) this.DynamicVars["CalculatedVigor"]).Calculate(null), Owner.Creature, this);
    }
}