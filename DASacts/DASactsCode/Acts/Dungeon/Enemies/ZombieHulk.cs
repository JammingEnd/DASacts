using BaseLib.Abstracts;
using DASacts.DASactsCode.Cards.Act1;
using DASacts.DASactsCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;

namespace DASacts.DASactsCode.Acts.Dungeon.Enemies;

 
public class ZombieHulk : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 60, 58);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 65, 63);

    private int CrushDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 12, 11);
    private int RegenBlock = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 7, 6);
    private int RegenHealing = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 7, 6);
    private int FoilDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 13, 11);
    private int PowerAmount = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 3, 2);

    
    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_zombies/hulk_zombie.tscn";
    
    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        await PowerCmd.Apply<ZombiePower>(null, Creature, PowerAmount, Creature, null);
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var states = new List<MoveState>();

        var crushState = new MoveState(
            "CRUSH",
            CrushMove, new SingleAttackIntent(CrushDamage));

        var infestState = new MoveState(
            "INFEST",
            InfestMove, new StatusIntent(1), new DebuffIntent());

        var regenerateState = new MoveState(
            "REGENERATE",
            RegenMove, new DefendIntent(), new HealIntent());      
        
        var foilState = new MoveState(
            "FOIL",
            FoilMove, new BuffIntent(), new SingleAttackIntent(FoilDamage));

        crushState.FollowUpState = infestState;
        infestState.FollowUpState = regenerateState;
        regenerateState.FollowUpState = foilState;
        foilState.FollowUpState = crushState;

        states.Add(crushState);
        states.Add(infestState);
        states.Add(regenerateState);
        states.Add(foilState);
        
        return new MonsterMoveStateMachine(states, crushState);
    }

    private async Task CrushMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(CrushDamage).FromMonster(this).Execute(null);
    }

    private async Task InfestMove(IReadOnlyList<Creature> targets)
    {
        await PowerCmd.Apply<WeakPower>(null, targets, 1, Creature, null);
        await CardPileCmd.AddToCombatAndPreview<MaggotsCard>(targets, PileType.Draw, 1, null, CardPilePosition.Random);
        
    }

    private async Task RegenMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.GainBlock(Creature, RegenBlock, ValueProp.Move, null);
        await CreatureCmd.Heal(Creature, RegenHealing);
    }
    
    private async Task FoilMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(FoilDamage).FromMonster(this).Execute(null);
        await PowerCmd.Apply<StrengthPower>(null, Creature, 2, Creature, null);
    }
}