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

public class TortureDeviceWheel : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 42, 41);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 47, 45);

    private int ChainDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 5, 5);
    private int RollDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 3, 3);
    private int EvadeGain = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 2, 2);
    private int EvadeBlock = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 11, 10);
    private int ChaseDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 10, 9);


    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_single/torture_device_wheel.tscn";
    

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var states = new List<MoveState>();

        var chainState = new MoveState(
            "CHAIN",
            ChainMove, new MultiAttackIntent(ChainDamage, 2));

        var rollState = new MoveState(
            "ROLL",
            RollMove, new MultiAttackIntent(RollDamage, 3), new DebuffIntent());

        var evadeState = new MoveState(
            "EVADE",
            EvadeMove, new DefendIntent(), new BuffIntent());        
        
        var chaseState = new MoveState(
            "CHASE",
            ChaseMove, new SingleAttackIntent(ChaseDamage), new BuffIntent());


        chainState.FollowUpState = rollState;
        rollState.FollowUpState = evadeState;
        evadeState.FollowUpState = chaseState;
        chaseState.FollowUpState = chainState;

        states.Add(chainState);
        states.Add(rollState);
        states.Add(evadeState);
        states.Add(chaseState);
        
        return new MonsterMoveStateMachine(states, chainState);
    }

    private async Task ChainMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(ChainDamage).WithHitCount(2).FromMonster(this).Execute(null);
    }

    private async Task RollMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(RollDamage).WithHitCount(3).FromMonster(this).Execute(null);
        await PowerCmd.Apply<WeakPower>(null, targets, 1, Creature, null);
    }

    private async Task EvadeMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.GainBlock(Creature, EvadeBlock, ValueProp.Move, null);
        await PowerCmd.Apply<DexterityPower>(null, Creature, EvadeGain, Creature, null);
    }

    private async Task ChaseMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(ChaseDamage).FromMonster(this).Execute(null);
        await PowerCmd.Apply<StrengthPower>(null, Creature, 1, Creature, null);
    }
}