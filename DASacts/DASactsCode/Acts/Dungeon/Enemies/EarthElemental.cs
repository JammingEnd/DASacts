using BaseLib.Abstracts;
using DASacts.DASactsCode.Cards.Act1;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;

namespace DASacts.DASactsCode.Acts.Dungeon.Enemies;


public class EarthElemental : CustomMonsterModel
{
    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 270, 255);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 270, 255);
    
    private int QuakeBlock = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 15, 13);
    private int QuakeDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 14, 13);
    private int StalacDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 25, 23); 
    private int BarrageDamage = AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 6, 5); // 4 hits
    
    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_boss/earth_elemental.tscn";

    private static readonly Vector2[] BoulderGridOffsets =
    {
        new Vector2(-260, -300),
        new Vector2(260, -300),
        new Vector2(-260, -80),
        new Vector2(260, -80),
    };
    
    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        // 1: Quake
        // 2: Stalactite 
        // 3: Barrage
        // 4: boulder
        var states = new List<MoveState>();

        var quakeState = new MoveState(
            "QUAKE",
            QuakeMove, [new SingleAttackIntent(QuakeDamage), new DefendIntent(), new DebuffIntent()]);
        
        var stalacState = new MoveState(
            "STALACTITE",
            StalacMove,  [new SingleAttackIntent(StalacDamage), new StatusIntent(2)]);
        
        var barrageState = new MoveState(
            "BARRAGE",
            BarrageMove, new MultiAttackIntent(BarrageDamage, 4));

        var boulderState = new MoveState(
            "BOULDER",
            BoulderMove, new SummonIntent());

        quakeState.FollowUpState = stalacState;
        stalacState.FollowUpState = barrageState;
        barrageState.FollowUpState = boulderState;
        boulderState.FollowUpState = quakeState;
        states.Add(quakeState);
        states.Add(stalacState);
        states.Add(barrageState);
        states.Add(boulderState);
        
        return new MonsterMoveStateMachine(states, quakeState);
    }
    
    private async Task QuakeMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(QuakeDamage).FromMonster(this).Execute(null);
        await CreatureCmd.GainBlock(Creature, QuakeBlock, ValueProp.Move, null);
        await PowerCmd.Apply<FrailPower>(null, targets, 3, Creature, null);
    } 
    
    private async Task StalacMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(StalacDamage).FromMonster(this).Execute(null);
        await CardPileCmd.AddToCombatAndPreview<RubbleCard>(targets, PileType.Draw, 2, null, CardPilePosition.Random);
        
    } 
    
    private async Task BarrageMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(BarrageDamage).WithHitCount(3).FromMonster(this).Execute(null);
    } 
    
    private async Task BoulderMove(IReadOnlyList<Creature> targets)
    {
        var offset = GetFreeBoulderOffset();
        if (offset == null)
            return;

        var model = (EarthElementalBoulder)ModelDb.Monster<EarthElementalBoulder>().ToMutable();
        model.GridOffset = offset.Value;
        var boulder = await CreatureCmd.Add(model, CombatState, CombatSide.Enemy);

        var bossNode = Creature.GetCreatureNode();
        var boulderNode = boulder.GetCreatureNode();
        if (bossNode != null && boulderNode != null)
        {
            boulderNode.Position = bossNode.Position + model.GridOffset;
        }
    }

    private Vector2? GetFreeBoulderOffset()
    {
        var occupied = CombatState.GetTeammatesOf(Creature)
            .Where(c => c.IsAlive && c.Monster is EarthElementalBoulder)
            .Select(c => ((EarthElementalBoulder)c.Monster!).GridOffset)
            .ToHashSet();

        foreach (var offset in BoulderGridOffsets)
        {
            if (!occupied.Contains(offset))
                return offset;
        }

        return null;
    }
    
}