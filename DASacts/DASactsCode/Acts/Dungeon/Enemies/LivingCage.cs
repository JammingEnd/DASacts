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

public class LivingCage : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 70, 68);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 77, 75);

    private int GrabDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 10, 9);
    private int ConsumeGain = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 2, 1);
    private int SurroundDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 12, 11);
    private int BiteDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 7, 6);


    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_single/living_cage.tscn";
    
    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        var amount = (int)(Creature.MaxHp * 0.15);
        var pwr = await PowerCmd.Apply<LivingCagePower>(new BlockingPlayerChoiceContext(), Creature, amount, Creature, null);
        pwr.SetDefaultStacks(amount);
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var states = new List<MoveState>();

        var grabState = new MoveState(
            "GRAB",
            GrabMove, new SingleAttackIntent(GrabDamage));

        var consumeState = new MoveState(
            "CONSUME",
            ConsumeMove, new BuffIntent(), new DebuffIntent());

        var surroundState = new MoveState(
            "SURROUND",
            SurroundMove, new SingleAttackIntent(SurroundDamage));        
        
        var biteState = new MoveState(
            "BITE",
            BiteMove, new SingleAttackIntent(BiteDamage), new BuffIntent());


        grabState.FollowUpState = consumeState;
        consumeState.FollowUpState = surroundState;
        surroundState.FollowUpState = biteState;
        biteState.FollowUpState = grabState;

        states.Add(grabState);
        states.Add(consumeState);
        states.Add(surroundState);
        states.Add(biteState);
        
        return new MonsterMoveStateMachine(states, grabState);
    }

    private async Task GrabMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(GrabDamage).FromMonster(this).Execute(null);
    }

    private async Task ConsumeMove(IReadOnlyList<Creature> targets)
    {
        await PowerCmd.Apply<StrengthPower>(null, Creature, ConsumeGain, Creature, null);
        await PowerCmd.Apply<FrailPower>(null, targets, 1, Creature, null);
    }

    private async Task SurroundMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SurroundDamage).FromMonster(this).Execute(null);
    }

    private async Task BiteMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(BiteDamage).FromMonster(this).Execute(null);
        await PowerCmd.Apply<StrengthPower>(null, Creature, ConsumeGain, Creature, null);
    }
}
