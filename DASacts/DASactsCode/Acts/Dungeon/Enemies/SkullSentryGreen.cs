using BaseLib.Abstracts;
using DASacts.DASactsCode.Helpers;
using DASacts.DASactsCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;

namespace DASacts.DASactsCode.Acts.Dungeon.Enemies;


public class SkullSentryGreen : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 39, 37);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 45, 42);

    private int HeadbuttBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 4, 3);
    private int RushDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 3, 2);

    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_skulls/skull_green.tscn";

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        await PowerCmd.Apply<SkullGreenPower>(new BlockingPlayerChoiceContext(), Creature, 2, Creature,
            null);
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var states = new List<MonsterState>();

        var headbutState = new MoveState(
            "HEADBUT",
            HeadbutMove, new DefendIntent()
        );

        var inflameState = new MoveState(
            "INFLAME",
            InflameMove, new BuffIntent(), new BuffIntent()
        );

        var rushState = new MoveState(
            "RUSH",
            RushMove, new SingleAttackIntent(RushDamage)
        );
        var kindleState = new MoveState(
            "REKINDLE",
            KindleMove, new HealIntent(), new SingleAttackIntent(RushDamage)
        );

        headbutState.FollowUpState = inflameState;
        inflameState.FollowUpState = rushState;
        rushState.FollowUpState = kindleState;
        kindleState.FollowUpState = headbutState;

        states.Add(headbutState);
        states.Add(inflameState);
        states.Add(rushState);
        states.Add(kindleState);

        return new MonsterMoveStateMachine(states, headbutState);
    }

    private async Task HeadbutMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.GainBlock(Creature, HeadbuttBlock, ValueProp.Move, null);
    }

    private async Task InflameMove(IReadOnlyList<Creature> targets)
    {
        await PowerCmd.Apply<SlipperyPower>(null, Creature, 1, Creature, null);
        await PowerCmd.Apply<StrengthPower>(null, Creature, 2, Creature, null);
    }

    private async Task RushMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(RushDamage).FromMonster(this).Execute(null);
    }

    private async Task KindleMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(RushDamage).FromMonster(this).Execute(null);
        foreach (var ally in CombatState.GetTeammatesOf(Creature))
        {
            await CreatureCmd.Heal(ally, 5.ScaleForMp(CombatState));
        }
    }
}