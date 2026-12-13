using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;

namespace Admiral.AdmiralCode.Keywords;

public static class AdmiralKeywords
{
    [CustomEnum, KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Treasure;
    
    [CustomEnum, KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Catch;

    [CustomEnum]
    public static StaticHoverTip Prosper;

    [CustomEnum]
    public static StaticHoverTip LoadCardsHoverTip;
}
