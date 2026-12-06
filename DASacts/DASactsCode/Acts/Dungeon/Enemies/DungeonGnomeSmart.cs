using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;

namespace DASacts.DASactsCode.Acts.Dungeon.Enemies;

public class DungeonGnomeSmart : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 19, 18);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 22, 21);

    private int FactsDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 15, 14);
    private int FactsGain = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 3, 2);
    private int EvaluateDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 9, 8);


    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_gnomes/smart_gnome.tscn";

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var states = new List<MoveState>();

        var thinkState = new MoveState(
            "THINK",
            ThinkMove, new BuffIntent());

        var factsState = new MoveState(
            "FACTS",
            FactsMove, new SingleAttackIntent(FactsDamage), new BuffIntent());

        var evaluateState = new MoveState(
            "EVALUATE",
            EvaluateMove, new SingleAttackIntent(EvaluateDamage));

        thinkState.FollowUpState = factsState;
        factsState.FollowUpState = evaluateState;
        evaluateState.FollowUpState = thinkState;
        
        states.Add(thinkState);
        states.Add(factsState);
        states.Add(evaluateState);
        
        return new MonsterMoveStateMachine(states,  thinkState);
    }

    private async Task ThinkMove(IReadOnlyList<Creature> targets)
    {
        await PowerCmd.Apply<StrengthPower>(null, Creature, FactsGain, Creature, null);
    }

    private async Task FactsMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(FactsDamage).FromMonster(this).Execute(null);
        Creature? highestHp = CombatState.CreaturesOnCurrentSide.OrderByDescending(c => c.GetHpPercentRemaining()).FirstOrDefault();
        if (highestHp != null) await PowerCmd.Apply<ArtifactPower>(null, highestHp, 1, Creature, null);
    }

    private async Task EvaluateMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(EvaluateDamage).FromMonster(this).Execute(null);
    }

}