using Admiral.AdmiralCode.Keywords;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Admiral.AdmiralCode.Powers;

public sealed class PlunderProficiencyPower: AdmiralPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(AdmiralKeywords.Treasure)];
    public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
    {
        return !card.Keywords.Contains(AdmiralKeywords.Treasure) || card.Owner.Creature != this.Owner || CombatManager.Instance.History.CardPlaysStarted.Count<CardPlayStartedEntry>((Func<CardPlayStartedEntry, bool>) (e => e.Actor == this.Owner && e.CardPlay.IsFirstInSeries && e.HappenedThisTurn(this.CombatState) && e.CardPlay.Card.Keywords.Contains(AdmiralKeywords.Treasure))) >= this.Amount ? playCount : playCount + 1;
    }
}