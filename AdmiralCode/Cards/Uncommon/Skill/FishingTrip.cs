using Admiral.AdmiralCode.Keywords;
using Admiral.AdmiralCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Admiral.AdmiralCode.Cards.Uncommon.Skill;

public sealed class FishingTrip() : AdmiralCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AllAllies)
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    private bool HasBetterBait => this.IsMutable  && this.Owner.Creature.HasPower<BetterBaitPower>();
    protected override bool ShouldGlowGoldInternal => this.HasBetterBait;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<FishingTripPower>(2M)];
    protected override void OnUpgrade() => this.DynamicVars["FishingTripPower"].UpgradeValueBy(1M);
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(AdmiralKeywords.Catch)];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Decimal amount = this.DynamicVars["FishingTripPower"].BaseValue + this.Owner.Creature.GetPowerAmount<BetterBaitPower>();
        foreach (Player player in (IEnumerable<Player>) ((this.CombatState != null ? (object) this.CombatState.Players : null) ?? (object) Array.Empty<Player>()))
        {
            await CreatureCmd.TriggerAnim(player.Creature, "PowerUp", player.Character.PowerUpAnimDelay);
            await PowerCmd.Apply<FishingTripPower>(choiceContext, player.Creature, amount, this.Owner.Creature, (CardModel) this);
        }
    }
}