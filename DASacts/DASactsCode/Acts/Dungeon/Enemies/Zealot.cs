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

namespace DASacts.DASactsCode.Acts.Dungeon.Enemies;
public sealed class Zealot : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 111, 105);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 120, 115);
    
    private int VigorAmount => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 2, 1);
    private int GuidanceDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 12, 10);
    private int WrathDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 4, 3);
    
    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_elites/zealot.tscn";

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        await PowerCmd.Apply<ZealotAttackPower>(new BlockingPlayerChoiceContext(), Creature, VigorAmount, Creature, null);
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var states = new List<MoveState>();

        var prayerState = new MoveState(
            "PRAYER",
            PrayerMove, [new DebuffIntent(), new DefendIntent()]
            );

        var guidanceState = new MoveState(
            "GUIDANCE",
            GuidanceMove, new SingleAttackIntent(GuidanceDamage));
        var wrathState = new MoveState(
            "WRATH",
            WrathMove, new MultiAttackIntent(WrathDamage, 4));
        var blessingState = new MoveState(
            "BLESSING",
            BlessingMove, new DebuffIntent());
        
        prayerState.FollowUpState = guidanceState;
        guidanceState.FollowUpState = wrathState;
        wrathState.FollowUpState = blessingState;
        blessingState.FollowUpState = prayerState;
        
        states.Add(prayerState);
        states.Add(guidanceState);
        states.Add(wrathState);
        states.Add(blessingState);
        
        return new MonsterMoveStateMachine(states,  prayerState);
    }

    private async Task PrayerMove(IReadOnlyList<Creature> targets)
    {
        await PowerCmd.Apply<WeakPower>(new BlockingPlayerChoiceContext(), targets, 1, Creature, null);
    }
    
    private async Task GuidanceMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(GuidanceDamage).FromMonster(this).Execute(null);
    }    
    
    private async Task WrathMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(WrathDamage).WithHitCount(4).FromMonster(this).Execute(null);
    }
        
    private async Task BlessingMove(IReadOnlyList<Creature> targets)
    {
        await PowerCmd.Apply<VulnerablePower>(new BlockingPlayerChoiceContext(), targets, 2, Creature, null);
        await PowerCmd.Apply<ZealotAttackPower>(new BlockingPlayerChoiceContext(), Creature, VigorAmount, Creature, null);
        foreach (var target in targets)
        {
            await PowerCmd.Remove<ZealotAttackDebuffPower>(target);
        }
    }
    
}