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

public class SkullSentryRed : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 25, 24);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 29, 27);
    
    private int HeadbutDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 5, 4);
    private int InflameDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 5, 4);
    
    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_skulls/skull_red.tscn";

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        await PowerCmd.Apply<SkullRedPower>(new BlockingPlayerChoiceContext(), Creature, 1, Creature, null);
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
            InflameMove, new SingleAttackIntent(InflameDamage), new BuffIntent()
        );
        
        headbutState.FollowUpState = inflameState;
        inflameState.FollowUpState = headbutState;
        
        states.Add(headbutState);
        states.Add(inflameState);
        
        return new  MonsterMoveStateMachine(states, headbutState);
    }

    private async Task HeadbutMove(IReadOnlyList<Creature> targets)
    {
        // TODO:move forward anim?
        await DamageCmd.Attack(HeadbutDamage).FromMonster(this).Execute(null);
        await PowerCmd.Apply<VulnerablePower>(null, targets, 1, Creature, null);
    }

    private async Task InflameMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(InflameDamage).FromMonster(this).Execute(null);
        await PowerCmd.Apply<StrengthPower>(null, Creature, 2, Creature, null);
    }
}