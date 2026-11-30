using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace Admiral.AdmiralCode.Cards.Rare.Attack;

public sealed class Nourish() : AdmiralCard(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    // private const string _increaseKey = "Increase";
    private int _currentVigor = 1;
    private int _increasedVigor;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(0M, ValueProp.Move), new PowerVar<VigorPower>(this.CurrentVigor), new IntVar("Increase", 4M)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VigorPower>()];
    protected override void OnUpgrade() => this.DynamicVars["Increase"].UpgradeValueBy(1M);
    [SavedProperty]
    public int CurrentVigor
    {
        get => this._currentVigor;
        set
        {
            this.AssertMutable();
            this._currentVigor = value;
            this.DynamicVars["VigorPower"].BaseValue = this._currentVigor;
        }
    }
    [SavedProperty]
    public int IncreasedVigor
    {
        get => this._increasedVigor;
        set
        {
            this.AssertMutable();
            this._increasedVigor = value;
        }
    }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await PowerCmd.Apply<VigorPower>(choiceContext, Owner.Creature, DynamicVars["VigorPower"].IntValue, Owner.Creature, this);
        await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx(VfxCmd.slashPath)
            .Execute(choiceContext);
        int intValue = this.DynamicVars["Increase"].IntValue;
        this.BuffFromPlay(intValue);
        if (!(this.DeckVersion is Nourish deckVersion))
            return;
        deckVersion.BuffFromPlay(intValue);
    }
    protected override void AfterDowngraded() => this.UpdateVigor();
    private void BuffFromPlay(int extraVigor)
    {
        this.IncreasedVigor += extraVigor;
        this.UpdateVigor();
    }

    private void UpdateVigor() => this.CurrentVigor = 1 + this.IncreasedVigor;
}