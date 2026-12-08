using BaseLib.Abstracts;
using DASacts.DASactsCode.Cards.Act1;
using DASacts.DASactsCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;

namespace DASacts.DASactsCode.Acts.Dungeon.Enemies;

public class DungeonMasterBoss : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 200, 190);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 200, 190);
    
    private int IntroDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 12, 11);
    private int IntroBlock = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 18, 16);
    private int SpellDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 2, 2); 
    private int BookGain = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 2, 2); 
    private int BookDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 6, 5); 
    
    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_boss/dungeon_master.tscn";

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        await RandomBossPower();
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var states = new List<MoveState>();

        var introState = new MoveState(
            "INTRO",
            IntroMove, new SingleAttackIntent(IntroDamage), new DefendIntent());
        
        var initiativeState = new MoveState(
            "INITIATIVE",
            InitiativeMove,  new DebuffIntent(),new DebuffIntent(), new UnknownIntent());
        
        var spellState = new MoveState(
            "SPELL",
            SpellMove, new MultiAttackIntent(SpellDamage, 3));

        var bookState = new MoveState(
            "BOOK",
            BookMove, new SingleAttackIntent(BookDamage), new UnknownIntent());

        introState.FollowUpState = initiativeState;
        initiativeState.FollowUpState = spellState;
        spellState.FollowUpState = bookState;
        bookState.FollowUpState = introState;
        states.Add(introState);
        states.Add(initiativeState);
        states.Add(spellState);
        states.Add(bookState);
        
        return new MonsterMoveStateMachine(states, introState);
    }
    
    private async Task IntroMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(IntroDamage).FromMonster(this).Execute(null);
        await CreatureCmd.GainBlock(Creature, IntroBlock, ValueProp.Move, null);
    } 
    
    private async Task InitiativeMove(IReadOnlyList<Creature> targets)
    {
        await PowerCmd.Apply<WeakPower>(null, targets, 1, Creature, null);
        await RandomBossPower();
    } 
    private async Task SpellMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SpellDamage).WithHitCount(3).FromMonster(this).Execute(null);
    } 
    private async Task BookMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(BookDamage).FromMonster(this).Execute(null);
        await PowerCmd.Apply<StrengthPower>(null, Creature, BookGain, Creature, null);
        await RandomBossPower();
    }

    private async Task RandomBossPower()
    {
        int roll = Rng.NextInt(6);
        switch (roll)
        {
            case 0:
                await PowerCmd.Apply<RollOnePower>(new BlockingPlayerChoiceContext(), Creature, 1, Creature, null);
                break;
            case 1:
                await PowerCmd.Apply<RollTwoPower>(new BlockingPlayerChoiceContext(), Creature, 1, Creature, null);
                break;
            case 2:
                await PowerCmd.Apply<RollThreePower>(new BlockingPlayerChoiceContext(), Creature, 1, Creature, null);
                break;
            case 3:
                await PowerCmd.Apply<RollFourPower>(new BlockingPlayerChoiceContext(), Creature, 1, Creature, null);
                break;
            case 4:
                await PowerCmd.Apply<RollFivePower>(new BlockingPlayerChoiceContext(), Creature, 1, Creature, null);
                break;
            case 5:
                await PowerCmd.Apply<RollSixPower>(new BlockingPlayerChoiceContext(), Creature, 1, Creature, null);
                break;
        }
    }
}