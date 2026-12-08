using BaseLib.Abstracts;
using DASacts.DASactsCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;

namespace DASacts.DASactsCode.Acts.Dungeon.Enemies;

public class SkullSentryYellow : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 29, 28);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 33, 31);
    
    private int HeadbutDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 8, 7);
    private int InflameBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 4, 3);
    private int RushDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 3, 2);
    
    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_skulls/skull_yellow.tscn";

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        await PowerCmd.Apply<SkullYellowPower>(new BlockingPlayerChoiceContext(), Creature, 3, Creature, null);
    }
    
    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var states = new List<MonsterState>();

        var headbutState = new MoveState(
            "HEADBUT",
            HeadbutMove, new SingleAttackIntent(HeadbutDamage), new DebuffIntent()
        );

        var inflameState = new MoveState(
            "INFLAME",
            InflameMove, new BuffIntent(), new DefendIntent()
        );        
        
        var rushState = new MoveState(
            "RUSH",
            RushMove, new MultiAttackIntent(RushDamage, 2)
        );
        
        headbutState.FollowUpState = inflameState;
        inflameState.FollowUpState = rushState;
        rushState.FollowUpState = headbutState;
        
        states.Add(headbutState);
        states.Add(inflameState);
        states.Add(rushState);
        
        return new  MonsterMoveStateMachine(states, headbutState);
    }

    private async Task HeadbutMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(HeadbutDamage).FromMonster(this).Execute(null);
        await PowerCmd.Apply<WeakPower>(null, targets, 1, Creature, null);
    }

    private async Task InflameMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.GainBlock(Creature, InflameBlock, ValueProp.Move, null);
        await PowerCmd.Apply<StrengthPower>(null, Creature, 1, Creature, null);
    }    
    
    private async Task RushMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(RushDamage).WithHitCount(2).FromMonster(this).Execute(null);
    }
}