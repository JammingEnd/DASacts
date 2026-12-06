using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;

namespace DASacts.DASactsCode.Acts.Dungeon.Enemies;

public class TortureDeviceSpikes : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 35, 33);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 40, 38);
    
    private int ChainDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 2, 2);
    private int RollDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 10, 9);
    private int EvadeDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 5, 4);


    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_single/torture_device_spikes.tscn";
    

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var states = new List<MoveState>();

        var chainState = new MoveState(
            "CHAIN",
            ChainMove, new DebuffIntent(), new BuffIntent(), new MultiAttackIntent(ChainDamage, 2));

        var rollState = new MoveState(
            "ROLL",
            RollMove, new SingleAttackIntent(RollDamage), new BuffIntent());

        var evadeState = new MoveState(
            "EVADE",
            EvadeMove, new SingleAttackIntent(EvadeDamage));        
        


        chainState.FollowUpState = rollState;
        rollState.FollowUpState = evadeState;
        evadeState.FollowUpState = chainState;

        states.Add(chainState);
        states.Add(rollState);
        states.Add(evadeState);
        
        return new MonsterMoveStateMachine(states, chainState);
    }

    private async Task ChainMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(ChainDamage).WithHitCount(2).FromMonster(this).Execute(null);
        await PowerCmd.Apply<VulnerablePower>(null, targets, 2, Creature, null);
        await PowerCmd.Apply<StrengthPower>(null, Creature, 2, Creature, null);
    }

    private async Task RollMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(RollDamage).FromMonster(this).Execute(null);
        await PowerCmd.Apply<StrengthPower>(null, Creature, 1, Creature, null);
    }

    private async Task EvadeMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(EvadeDamage).FromMonster(this).Execute(null);;
    }
    
}