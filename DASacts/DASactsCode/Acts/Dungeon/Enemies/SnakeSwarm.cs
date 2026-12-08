using BaseLib.Abstracts;
using DASacts.DASactsCode.Helpers;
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

public class SnakeSwarm : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 25, 23);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 25, 23);

    private int SweepDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 4, 5);
    private int BiteAmount => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 2, 1);
    private int SwarmDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 1, 1);

    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_boss/snake_swarm.tscn";

    public bool SweepFirst
    {
        get;
        set
        {
            AssertMutable();
            field = value;
        }
    }
    public bool SweepLast
    {
        get;
        set
        {
            AssertMutable();
            field = value;
        }
    }
    
    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        await PowerCmd.Apply<SnakeSwarmPower>(new BlockingPlayerChoiceContext(), Creature, 2, Creature, null);
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var states = new List<MonsterState>();

        var sweepState = new MoveState(
            "SWEEP",
            SweepMove, new SingleAttackIntent(SweepDamage)
        );

        var biteState = new MoveState(
            "BITE",
            BiteMove, new DebuffIntent(), new HealIntent()
        );

        var swarmState = new MoveState(
            "SWARM",
            SwarmMove, new MultiAttackIntent(SwarmDamage, 7)
        );

        sweepState.FollowUpState = biteState;
        biteState.FollowUpState = swarmState;
        swarmState.FollowUpState = sweepState;

        states.Add(sweepState);
        states.Add(biteState);
        states.Add(swarmState);

        MoveState initial;
        
        if (SweepFirst && !SweepLast)
        {
            initial = sweepState;
        }
        else if (!SweepFirst && SweepLast)
        {
            initial = swarmState;
        }
        else
        {
            initial = biteState;
        }

        return new MonsterMoveStateMachine(states, initial);
    }

    private async Task SweepMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SweepDamage).FromMonster(this).Execute(null);
    }

    private async Task BiteMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.Heal(Creature, 4.ScaleForMp(CombatState));
        await PowerCmd.Apply<PoisonPower>(null, targets, BiteAmount, Creature, null);
    }

    private async Task SwarmMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SwarmDamage).WithHitCount(7).FromMonster(this).Execute(null);
    }
}