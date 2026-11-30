using Admiral.AdmiralCode.Cards.Uncommon.Power;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Admiral.AdmiralCode.Powers;

public sealed class SeaLegsStrengthPower : TemporaryStrengthPower, ICustomModel
{
    public override AbstractModel OriginModel => (AbstractModel) ModelDb.Card<SeaLegs>();
}