using Admiral.AdmiralCode.CardPiles;
using Admiral.AdmiralCode.Powers;
using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Patches.Content;
using BaseLib.Patches.Features;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;

namespace Admiral.AdmiralCode.Monsters;

public sealed class Cannon : CustomMonsterModel
{
  public override string? CustomVisualPath => "res://scenes/creature_visuals/admiral_cannon.tscn";
  private readonly Decimal _baseBlastDamage = 15;
  public static Vector2 MinOffset => new Vector2(150f, -75f);
  public static Vector2 MaxOffset => new Vector2(250f, -75f);
  public static Vector2 ScaleRange => new Vector2(1f, 2f);
  public override int MinInitialHp => 3;
  public override int MaxInitialHp => 3;
  
  protected override MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine.MonsterMoveStateMachine GenerateMoveStateMachine()
  {
    List<MonsterState> states = new List<MonsterState>();
    MoveState initialState = new MoveState("NOTHING_MOVE", (Func<IReadOnlyList<Creature>, Task>) (_ => Task.CompletedTask), Array.Empty<AbstractIntent>());
    initialState.FollowUpState = (MonsterState) initialState;
    states.Add((MonsterState) initialState);
    return new MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine.MonsterMoveStateMachine((IEnumerable<MonsterState>) states, (MonsterState) initialState);
  }
  
  public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
  {
    await this.FiringLogic(choiceContext, player);
  }

  public async Task FiringLogic(PlayerChoiceContext choiceContext, Player player)
  {
    if (player !=  this.Creature.PetOwner || !this.Creature.IsAlive || this.Creature.PetOwner == null)
      return;
    if (this.Creature.CurrentHp < 3)
      await CreatureCmd.Heal(this.Creature, 3);
    if (player.Creature.CombatState!.Enemies.FirstOrDefault(c => c.IsAlive) != null)
    {
      while (this.Creature.HasPower<GunpowderPower>() || this.Creature.HasPower<ImprovisedRoundsPower>())
      {
        IReadOnlyList<Creature> targets = this.Creature.PetOwner!.HasPower<FragbombPower>() ? player.Creature.CombatState!.Enemies : [player.Creature.CombatState!.Enemies.FirstOrDefault(c => c.IsAlive)!];
        
        await this.TriggerBreachPower(choiceContext, targets);
        
        if (this.Creature.HasPower<ImprovisedRoundsPower>())
        {
          CardModel? card = CustomPiles.GetCustomPile(player.PlayerCombatState!, CannonCardPile.CannonPile)?.Cards.ToList<CardModel>().FirstOrDefault<CardModel>();
          if (card != null)
            await CardCmd.AutoPlay(choiceContext, card, null);
          // mightve been removed during autoplay
          if (this.Creature.HasPower<ImprovisedRoundsPower>())
          {
            await PowerCmd.Decrement(this.Creature.GetPower<ImprovisedRoundsPower>()!);
          }
          if (!CombatState.IsLiveCombat() || !CombatState.Enemies.Any(c => c.IsAlive))
          {
            await PowerCmd.Remove<GunpowderPower>(this.Creature);
            await PowerCmd.Remove<ImprovisedRoundsPower>(this.Creature);
            break;
          }
          continue;
        }
        
        await this.FireMove(targets);
        await PowerCmd.Decrement(this.Creature.GetPower<GunpowderPower>()!);
        
        await this.TriggerSlugshotPower(choiceContext, targets);
        await this.TriggerBurningRoundsPower(choiceContext, targets);
        await this.TriggerSuppressiveFirePower();

        if (!CombatState.IsLiveCombat() || !CombatState.Enemies.Any(c => c.IsAlive))
        {
          await PowerCmd.Remove<GunpowderPower>(this.Creature);
          await PowerCmd.Remove<ImprovisedRoundsPower>(this.Creature);
          break;
        }
      }
    }
  }
  
  private async Task TriggerBreachPower(PlayerChoiceContext choiceContext, IEnumerable<Creature> targets)
  {
    if (!this.Creature.PetOwner!.HasPower<BreachPower>())
      return;
    
    foreach  (Creature target in targets)
      await CreatureCmd.LoseBlock(choiceContext, target, (Decimal) target.Block, this.Creature);
  }
  
  private async Task TriggerSlugshotPower(PlayerChoiceContext choiceContext, IEnumerable<Creature> targets)
  {
    if (!this.Creature.PetOwner!.HasPower<SlugshotPower>())
      return;
    
    await PowerCmd.Apply<VulnerablePower>(choiceContext, targets,1M, this.Creature, null);
  }
  
  private async Task TriggerBurningRoundsPower(PlayerChoiceContext choiceContext, IEnumerable<Creature> targets)
  {
    if (!this.Creature.PetOwner!.HasPower<BurningRoundsPower>())
      return;
    
    await PowerCmd.Apply<BurnPower>(choiceContext, targets,  this.Creature.PetOwner!.Creature.GetPowerAmount<BurningRoundsPower>(), this.Creature, null);
  }
  
  private async Task TriggerSuppressiveFirePower()
  {
    if (!this.Creature.PetOwner!.HasPower<SuppressiveFirePower>())
      return;
    
    Decimal amount = this.Creature.PetOwner!.Creature.GetPowerAmount<SuppressiveFirePower>();
    await CreatureCmd.GainBlock(this.Creature.PetOwner!.Creature, amount, ValueProp.Unpowered, null);
  }
  
  private async Task FireMove(IReadOnlyList<Creature> targets)
  {
    ArgumentNullException.ThrowIfNull(targets);
    await DamageCmd.Attack((Decimal) _baseBlastDamage + this.Creature.PetOwner!.Creature.GetPowerAmount<BiggerRoundsPower>())
      .FromMonster((MonsterModel) this)
      .TargetingFiltered(targets)
      .WithAttackerAnim("Attack", 0.2f) // no
      .WithAttackerFx(sfx: this.AttackSfx) // no
      .WithHitFx("vfx/vfx_attack_slash") // no
      .Unpowered()
      .Execute(null);
  }

  public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source, bool wasRemovalPrevented,
    float deathAnimLength)
  {
    if (creature != this.Creature || CustomPiles.GetCustomPile(this.Creature.PetOwner!.PlayerCombatState!, CannonCardPile.CannonPile) == null)
      return;
    foreach (CardModel card in CustomPiles.GetCustomPile(this.Creature.PetOwner!.PlayerCombatState!, CannonCardPile.CannonPile)!.Cards.ToList<CardModel>())
    {
      await CardPileCmd.Add(card, PileType.Discard);
    }
  }
}
