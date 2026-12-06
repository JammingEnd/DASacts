using BaseLib.Abstracts;
using DASacts.DASactsCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;

namespace DASacts.DASactsCode.Acts.Dungeon.Enemies;


public class ZombieDefault : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 19, 18);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 21, 20);

    private int SmackDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 7, 6);
    private int SmackBlock = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 5, 6);
    private int TrashDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 3, 3);
    private int PowerAmount = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 3, 2);
    
    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_zombies/normal_zombie.tscn";
    
    public bool SmackFirst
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
        await PowerCmd.Apply<ZombiePower>(null, Creature, PowerAmount, Creature, null);
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var states = new List<MoveState>();

        var smackState = new MoveState(
            "SMACK",
            SmackMove, new SingleAttackIntent(SmackDamage), new DefendIntent());

        var trashState = new MoveState(
            "THRASH",
            TrashMove, new MultiAttackIntent(TrashDamage, 3));

        var filthState = new MoveState(
            "FILTH",
            FilthMove, new DebuffIntent(), new BuffIntent());

        smackState.FollowUpState = trashState;
        trashState.FollowUpState = filthState;
        filthState.FollowUpState = smackState;

        states.Add(smackState);
        states.Add(trashState);
        states.Add(filthState);
        
        var initialState = SmackFirst ? smackState :  filthState;

        return new MonsterMoveStateMachine(states, initialState);
    }

    private async Task SmackMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SmackDamage).FromMonster(this).Execute(null);
        await CreatureCmd.GainBlock(Creature, SmackBlock, ValueProp.Move, null);
    }

    private async Task TrashMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(TrashDamage).WithHitCount(3).FromMonster(this).Execute(null);
    }

    private async Task FilthMove(IReadOnlyList<Creature> targets)
    {
        await PowerCmd.Apply<WeakPower>(null, targets, 1, Creature, null);
        await PowerCmd.Apply<StrengthPower>(null, Creature, 1, Creature, null);
    }
}