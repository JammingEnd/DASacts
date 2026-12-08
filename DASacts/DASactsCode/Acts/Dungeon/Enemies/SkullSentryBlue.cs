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

public class SkullSentryBlue : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 24, 23);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 29, 27);
    
    private int InflameBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 8, 7);
    private int InflameGain => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 2, 2);
    private int RushDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 2, 2);
    
    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_skulls/skull_blue.tscn";

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        await PowerCmd.Apply<SkullBluePower>(new BlockingPlayerChoiceContext(), Creature, 4, Creature, null);
    }
    
    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var states = new List<MonsterState>();

        var headbutState = new MoveState(
            "HEADBUT",
            HeadbutMove, new CardDebuffIntent()
        );

        var inflameState = new MoveState(
            "INFLAME",
            InflameMove, new StatusIntent(InflameGain), new DefendIntent()
        );        
        
        var rushState = new MoveState(
            "RUSH",
            RushMove, new MultiAttackIntent(RushDamage, 3)
        );
        
        headbutState.FollowUpState = inflameState;
        inflameState.FollowUpState = rushState;
        rushState.FollowUpState = headbutState;
        
        states.Add(headbutState);
        states.Add(inflameState);
        states.Add(rushState);

        
        return new  MonsterMoveStateMachine(states, headbutState);
    }

    private async Task HeadbutMove(IReadOnlyList<Creature> targets)
    {
        await CardPileCmd.AddToCombatAndPreview<Burn>(targets, PileType.Discard, InflameGain, null, CardPilePosition.Random);
    }

    private async Task InflameMove(IReadOnlyList<Creature> targets)
    {
        await CardPileCmd.AddToCombatAndPreview<Dazed>(targets, PileType.Draw, InflameGain, null, CardPilePosition.Random);
        await CreatureCmd.GainBlock(Creature, InflameBlock, ValueProp.Move, null);
    }    
    
    private async Task RushMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(RushDamage).WithHitCount(2).FromMonster(this).Execute(null);
    }
}