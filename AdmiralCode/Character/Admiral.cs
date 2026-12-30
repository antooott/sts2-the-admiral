using Admiral.AdmiralCode.Cards.Basic.Attack;
using Admiral.AdmiralCode.Cards.Basic.Skill;
using BaseLib.Abstracts;
using Admiral.AdmiralCode.Extensions;
using Admiral.AdmiralCode.Relics.StarterRelic;
using BaseLib.Utils.NodeFactories;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;

namespace Admiral.AdmiralCode.Character;

public class Admiral : PlaceholderCharacterModel
{
    public const string CharacterId = "Admiral";

    public static readonly Color Color = new("1d1a72");
    public override Color NameColor => Color;
    public override Color MapDrawingColor => Color;
    public override Color DreadNameColor => Color;
    public override CharacterGender Gender => CharacterGender.Masculine;
    public override int StartingHp => 72;
    public override int StartingGold => 109;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeAdmiral>(),
        ModelDb.Card<StrikeAdmiral>(),
        ModelDb.Card<StrikeAdmiral>(),
        ModelDb.Card<StrikeAdmiral>(),
        ModelDb.Card<DoubleTap>(),
        ModelDb.Card<DefendAdmiral>(),
        ModelDb.Card<DefendAdmiral>(),
        ModelDb.Card<DefendAdmiral>(),
        ModelDb.Card<DefendAdmiral>(),
        ModelDb.Card<WetSmite>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<Starter1>()
    ];
    public override CardPoolModel CardPool => ModelDb.CardPool<AdmiralCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<AdmiralRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<AdmiralPotionPool>();

    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets.
        These are just some of the simplest assets, given some placeholders to differentiate your character with.
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }
    
    public override string CustomArmPointingTexturePath => "hands/multiplayer_hand_admiral_point.png".CharacterUiPath();
    public override string CustomArmRockTexturePath => "hands/multiplayer_hand_admiral_rock.png".CharacterUiPath();
    public override string CustomArmPaperTexturePath => "hands/multiplayer_hand_admiral_paper.png".CharacterUiPath();
    public override string CustomArmScissorsTexturePath => "hands/multiplayer_hand_admiral_scissors.png".CharacterUiPath();

    public override string CustomIconTexturePath => "character_icon_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectBg => "res://scenes/screens/char_select/char_select_bg_placeholder.tscn";
    public override string CustomVisualPath => "res://scenes/creature_visuals/character_model.tscn";
    public override string CustomTrailPath => "res://scenes/vfx/card_trail_defect.tscn";
}