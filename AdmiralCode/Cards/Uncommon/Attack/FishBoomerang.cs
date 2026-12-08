using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Admiral.AdmiralCode.Cards.Uncommon.Attack;

public sealed class FishBoomerang() : AdmiralCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    // ReSharper disable once InconsistentNaming
    private const string _increaseKey = "Increase";
    private Decimal _extraDamageFromPlays;
    private Decimal ExtraDamageFromPlays
    {
        get => this._extraDamageFromPlays;
        set
        {
            this.AssertMutable();
            this._extraDamageFromPlays = value;
        }
    }
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10, ValueProp.Move), new DynamicVar("Increase", 7M)];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        DamageVar damage = this.DynamicVars.Damage;
        damage.BaseValue = damage.BaseValue + this.DynamicVars["Increase"].BaseValue;
        this.ExtraDamageFromPlays += this.DynamicVars["Increase"].BaseValue;
    }
    
    protected override CardLocation GetResultLocationForCardPlay()
    {
        CardLocation locationForCardPlay = base.GetResultLocationForCardPlay();
        if (this.CombatState == null)
            return locationForCardPlay;
        List<Creature> list = this.CombatState.GetTeammatesOf(this.Owner.Creature).Where<Creature>((Func<Creature, bool>) (c => c.IsAlive && c.IsPlayer && c.Player != this.Owner)).ToList<Creature>();
        if (list.Count == 0)
            return locationForCardPlay;
        locationForCardPlay.player = this.Owner.RunState.Rng.CombatTargets.NextItem<Creature>((IEnumerable<Creature>) list)!.Player!;
        if (locationForCardPlay.pileType == PileType.Discard)
        {
            locationForCardPlay.pileType = PileType.Hand;
            locationForCardPlay.position = CardPilePosition.Top;
        }
        return locationForCardPlay;
    }
    
    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        DamageVar damage = this.DynamicVars.Damage;
        damage.BaseValue = damage.BaseValue - this.ExtraDamageFromPlays;
        this.ExtraDamageFromPlays = 0M;
        return base.AfterPlayerTurnStart(choiceContext, player);
    }

    protected override void AfterDowngraded()
    {
        base.AfterDowngraded();
        DamageVar damage = this.DynamicVars.Damage;
        damage.BaseValue = damage.BaseValue + this.ExtraDamageFromPlays;
    }

    protected override void OnUpgrade() => this.DynamicVars["Increase"].UpgradeValueBy(3M);
}