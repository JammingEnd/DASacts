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

  
public sealed class DungeonGnomeAngry : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 22, 21);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 25, 24);
    
    private int HeadbutDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 9, 7);
    private int ThrowDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 3, 2);
    private int HardenBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 8, 6);

    public bool HeadbutFirst
    {
        get;
        set
        {
            AssertMutable();
            field = value;
        }
    }
    
    protected override string VisualsPath => "res://DASacts/monsters/dungeon_gnomes/angry_gnome.tscn";

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var states = new List<MonsterState>();

        var headbutState = new MoveState(
            "HEADBUT",
            HeadbutMove, new SingleAttackIntent(HeadbutDamage)
        );

        var hardenState = new MoveState(
            "HARDEN",
            HardenMove, new DefendIntent()
        );

        var ThrowState = new MoveState(
            "THROW",
            ThrowMove, [new MultiAttackIntent(ThrowDamage, 3), new DebuffIntent()]);

        headbutState.FollowUpState = hardenState;
        hardenState.FollowUpState = ThrowState;
        ThrowState.FollowUpState = headbutState;
        
        states.Add(headbutState);
        states.Add(hardenState);
        states.Add(ThrowState);

        var initialState = HeadbutFirst ? headbutState : hardenState;
        
        return new  MonsterMoveStateMachine(states, initialState);
    }

    private async Task HeadbutMove(IReadOnlyList<Creature> targets)
    {
        // TODO:move forward anim?
        await DamageCmd.Attack(HeadbutDamage).FromMonster(this).Execute(null);
    }

    private async Task HardenMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.GainBlock(Creature, HardenBlock, ValueProp.Move, null);
    }

    private async Task ThrowMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(ThrowDamage).WithHitCount(3).FromMonster(this).Execute(null);
        await PowerCmd.Apply<WeakPower>(null, targets, 1, Creature, null);
    }
}