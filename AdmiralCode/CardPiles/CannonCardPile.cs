using BaseLib.Abstracts;
using BaseLib.Patches.Content;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace Admiral.AdmiralCode.CardPiles;

public sealed class CannonCardPile() : CustomPile(CannonPile)
{
    [CustomEnum]
    public static PileType CannonPile;
    
    public override bool CardShouldBeVisible(CardModel card)
    {
        return true;
    }

    public override Vector2 GetTargetPosition(CardModel model, Vector2 size)
    {
        return new Vector2(670, 700); // this could dynamically update to be where the cannon is
    }
}