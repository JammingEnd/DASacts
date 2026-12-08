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

namespace DASacts.DASactsCode.Acts.Dungeon.Enemies;

public class SnakeAssemble : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 40, 35);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 40, 35);

    private int CrushDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 11, 10);
    private int MawDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 8, 7);

    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_boss/snake_assemble.tscn";

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        await PowerCmd.Apply<SnakeAssemblePower>(new BlockingPlayerChoiceContext(), Creature, 1, Creature, null);
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var states = new List<MonsterState>();

        var crushState = new MoveState(
            "CRUSH",
            CrushMove, new SingleAttackIntent(CrushDamage)
        );

        var constrictState = new MoveState(
            "CONSTRICT",
            ConstrictMove, new DebuffIntent(), new DebuffIntent()
        );

        var commandState = new MoveState(
            "COMMAND",
            CommandMove, new BuffIntent()
        );

        var mawState = new MoveState(
            "MAW",
            MawMove, new SingleAttackIntent(MawDamage), new DebuffIntent()
        );

        crushState.FollowUpState = constrictState;
        constrictState.FollowUpState = commandState;
        commandState.FollowUpState = mawState;
        mawState.FollowUpState = crushState;

        states.Add(crushState);
        states.Add(constrictState);
        states.Add(commandState);
        states.Add(mawState);

        return new MonsterMoveStateMachine(states, crushState);
    }

    private async Task CrushMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(CrushDamage).FromMonster(this).Execute(null);
    }

    private async Task ConstrictMove(IReadOnlyList<Creature> targets)
    {
        await PowerCmd.Apply<WeakPower>(null, targets, 1, Creature, null);
        await PowerCmd.Apply<FrailPower>(null, targets, 1, Creature, null);
    }

    private async Task CommandMove(IReadOnlyList<Creature> targets)
    {
        await PowerCmd.Apply<VigorPower>(null, CombatState.GetTeammatesOf(Creature), 1, Creature, null);
    }

    private async Task MawMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(CrushDamage).FromMonster(this).Execute(null);
        await PowerCmd.Apply<VulnerablePower>(null, targets, 1, Creature, null);
    }
}