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

public class GiantBat : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 45, 44);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 51, 50);

    private int SliceDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 3, 2);
    private int FlyStrength = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 2, 1);
    private int FlyBlock = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 9, 8);
    private int LandDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 10, 9);


    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_single/giant_bat.tscn";
    
    public bool SliceFirst
    {
        get;
        set
        {
            AssertMutable();
            field = value;
        }
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var states = new List<MoveState>();

        var sliceState = new MoveState(
            "SLICE",
            SliceMove, new MultiAttackIntent(SliceDamage, 2));

        var flyState = new MoveState(
            "FLY",
            FlyMove, new DefendIntent(), new BuffIntent());

        var landState = new MoveState(
            "LAND",
            LandMove, new SingleAttackIntent(LandDamage), new DebuffIntent());


        sliceState.FollowUpState = flyState;
        flyState.FollowUpState = landState;
        landState.FollowUpState = sliceState;

        states.Add(sliceState);
        states.Add(flyState);
        states.Add(landState);
        
        var initState = SliceFirst ?  sliceState : flyState;

        return new MonsterMoveStateMachine(states, initState);
    }

    private async Task SliceMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SliceDamage).WithHitCount(2).FromMonster(this).Execute(null);
    }

    private async Task FlyMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.GainBlock(Creature, FlyBlock, ValueProp.Move, null);
        await PowerCmd.Apply<StrengthPower>(null, Creature, FlyStrength, Creature, null);
    }

    private async Task LandMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(LandDamage).FromMonster(this).Execute(null);
        await PowerCmd.Apply<FrailPower>(null, targets, 1, Creature, null);
    }

}