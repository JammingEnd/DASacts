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


public class DungeonGnomeHigh : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 19, 18);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 22, 21);

    private int SmokeGain = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 6, 5);
    private int WisdomGain = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 3, 2);
    private int WisdomBlock = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 12, 11);
    private int CrashDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 14, 13);


    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_gnomes/high_gnome.tscn";

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var states = new List<MoveState>();

        var smokeState = new MoveState(
            "SMOKE",
            SmokeMove, new BuffIntent(), new DebuffIntent());

        var wisdomState = new MoveState(
            "WISDOM",
            WisdomMove, new BuffIntent(), new DefendIntent());

        var crashState = new MoveState(
            "CRASH",
            CrashMove, new SingleAttackIntent(CrashDamage));

        smokeState.FollowUpState = wisdomState;
        wisdomState.FollowUpState = crashState;
        crashState.FollowUpState = smokeState;
        
        states.Add(smokeState);
        states.Add(wisdomState);
        states.Add(crashState);

        return new MonsterMoveStateMachine(states, smokeState);
    }

    private async Task SmokeMove(IReadOnlyList<Creature> targets)
    {
        await PowerCmd.Apply<VigorPower>(null, Creature, SmokeGain, Creature, null);
    }

    private async Task WisdomMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.GainBlock(Creature, WisdomBlock, ValueProp.Move, null);
        await PowerCmd.Apply<StrengthPower>(null, CombatState.CreaturesOnCurrentSide, WisdomGain, Creature, null);
    }

    private async Task CrashMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(CrashDamage).FromMonster(this).Execute(null);
    }

}
