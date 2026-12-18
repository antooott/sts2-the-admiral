using Admiral.AdmiralCode.Artists;
using Admiral.AdmiralCode.Cards.Ancient;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Admiral.AdmiralCode.Cards.Basic.Attack;

public sealed class DoubleTap() : AdmiralCard(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy), ITranscendenceCard
{
    public CardModel GetTranscendenceTransformedCard() => ModelDb.Card<Drown>();
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(2, ValueProp.Move)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(ArtistHoverTip.ArtistAntot)];
    protected override void OnUpgrade() => this.DynamicVars.Damage.UpgradeValueBy(2);
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // decomp game code has ThrowIfNull((object) cardPlay.Target, "cardPlay.Target")
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        AttackCommand attackCommand = await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
            .WithHitCount(2)
            // ~
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            // taken from Strike template, decomp game code has string
            .WithHitFx(VfxCmd.slashPath)
            .Execute(choiceContext);
    }
}