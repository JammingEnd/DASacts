using BaseLib.Abstracts;
using DASacts.DASactsCode.Cards.Act1;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;

namespace DASacts.DASactsCode.Acts.Dungeon.Enemies;

public sealed class DungeonGnomeDumb : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 19, 18);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 22, 21);
  
    private int DroolBlock = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 10, 8);
    private int SpitDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 8, 7);
    private int SlapDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 8, 7);
    

    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_gnomes/dumb_gnome.tscn";
    
    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var states = new List<MoveState>();

        var droolState = new MoveState(
            "DROOL",
            DroolMove, [new DefendIntent(), new StatusIntent(1)]
        );

        var spitState = new MoveState(
            "SOB",
            SpitMove, new SingleAttackIntent(SpitDamage)
        );

        var slapState = new MoveState(
            "SLAP",
            SlapMove, new SingleAttackIntent(SlapDamage)
        );

        droolState.FollowUpState = spitState;
        spitState.FollowUpState = slapState;
        slapState.FollowUpState = droolState;
        
        states.Add(droolState);
        states.Add(spitState);
        states.Add(slapState);

        return new MonsterMoveStateMachine(states, droolState);
    }

    private async Task DroolMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.GainBlock(Creature, DroolBlock, ValueProp.Move, null);
        await CardPileCmd.AddToCombatAndPreview<DroolCard>(targets, PileType.Discard, 2, null);
    }  
    
    private async Task SpitMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SpitDamage).FromMonster(this).Execute(null);
    }    
    
    private async Task SlapMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SlapDamage).FromMonster(this).Execute(null);
    }
    
}
