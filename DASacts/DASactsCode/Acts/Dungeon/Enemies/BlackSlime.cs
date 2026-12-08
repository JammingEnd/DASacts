using BaseLib.Abstracts;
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

public class BlackSlime : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 127, 119);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 127, 119);
    
    private int ApproachDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 11, 10);
    private int EngulfDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 3, 2);
    private int SmackDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 7, 6);
    private int Start => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 4, 3);

    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_single/black_slime.tscn";

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        await PowerCmd.Apply<BlackSlimePower>(new BlockingPlayerChoiceContext(), Creature, Start, Creature, null);
    }
    
    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var states = new List<MonsterState>();

        var approachState = new MoveState(
            "APPROACH",
            ApproachMove, new SingleAttackIntent(ApproachDamage), new DebuffIntent()
        );

        var engulfState = new MoveState(
            "ENGULF",
            EngulfMove, new MultiAttackIntent(EngulfDamage, 3)
        );       
        var lashState = new MoveState(
            "LASH",
            LashMove, new SingleAttackIntent(SmackDamage)
        );   
        
        var smackState = new MoveState(
            "SMACK",
            SmackMove, new SingleAttackIntent(SmackDamage), new BuffIntent()
        );
        
        approachState.FollowUpState = engulfState;
        engulfState.FollowUpState = lashState;
        lashState.FollowUpState = smackState;
        smackState.FollowUpState = approachState;
        
        states.Add(approachState);
        states.Add(engulfState);
        states.Add(lashState);
        states.Add(smackState);
        
        return new  MonsterMoveStateMachine(states, approachState);
    }

    private async Task ApproachMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(ApproachDamage).FromMonster(this).Execute(null);
    }

    private async Task EngulfMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(EngulfDamage).WithHitCount(3).FromMonster(this).Execute(null);
        await PowerCmd.Apply<BlackSlimePower>(null, Creature, 2, Creature, null);

    }    
    private async Task LashMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SmackDamage).FromMonster(this).Execute(null);
    }
    
    private async Task SmackMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SmackDamage).FromMonster(this).Execute(null);
        await PowerCmd.Apply<StrengthPower>(null, Creature, 2, Creature, null);
    }
}