using BaseLib;
using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace Admiral.AdmiralCode.Rewards;

public sealed class EightVigorousEnchantmentReward(Player player) : CustomReward(player)
{
  [CustomEnum(null)]
  public static RewardType CardEnchant;
  
  protected override RewardType RewardType => EightVigorousEnchantmentReward.CardEnchant;

  protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Vigorous>(8);
  
  public override LocString Description
  {
    get
    {
      LocString description = new LocString("gameplay_ui", "ADMIRAL-COMBAT_REWARD_CARD_ENCHANT");
      return description;
    }
  }
  
  public override bool IsPopulated => true;

  public static string RewardIcon
  {
    get => ImageHelperExtensions.GetModImagePath("ui/reward_screen/reward_vigorous_enchantment.png");
  }
  
  protected override string IconPath => EightVigorousEnchantmentReward.RewardIcon;
  
  public override SerializableReward ToSerializable()
  {
    return new SerializableReward()
    {
      RewardType = EightVigorousEnchantmentReward.CardEnchant
    };
  }
  
  public static EightVigorousEnchantmentReward CreateFromSerializable(SerializableReward save, Player player)
  {
    return new EightVigorousEnchantmentReward(player)
    {
    };
  }
  
  public override CreateRewardFromSave<CustomReward> DeserializeMethod => CreateFromSerializable;
  
  public override void MarkContentAsSeen()
  {
  }
  
  public override void Populate()
  {
  }
  
  protected override async Task<bool> OnSelect()
  {
    BaseLibMain.Logger.Info("Obtained card enchantment from reward");
    return await RunManager.Instance.RewardSynchronizer.DoUnsyncedVigorousEnchant(this.Player);
  }
}

static class TransformRewardSynchronizerPatches
{
    extension(RewardSynchronizer rewardSynchronizer)
    {
        public async Task<bool> DoUnsyncedVigorousEnchant(Player player)
        {
            var loc = CardSelectorPrefs.EnchantSelectionPrompt;
            CardSelectorPrefs prefs = new CardSelectorPrefs(loc, 1, 1)
            {
                Cancelable = true,
                RequireManualConfirmation = true
            };

            List<CardModel> cards = (await CardSelectCmd.FromDeckForEnchantment(player, ModelDb.Enchantment<Vigorous>(), 8, prefs)).ToList();

            BaseLibMain.Logger.Debug($"Current combat state for enchant rewards is: IsEnding={CombatManager.Instance.IsEnding}");
            foreach (CardModel card in cards)
            {
              CardCmd.Enchant<Vigorous>(card, 8M);
              BaseLibMain.Logger.Debug($"Player {player.NetId} enchanted {card.Id} with Vigorous 8");
              CardCmd.Preview(card);
            }

            // Bool return decides whether the reward is "consumed" (disappears from the list)
            return cards.Count > 0;
        }
    }
}