using BaseLib.Abstracts;
using DASacts.DASactsCode.Powers;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;

namespace DASacts.DASactsCode.Acts.Dungeon.Enemies;

public class EarthElementalBoulder : CustomMonsterModel
{

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 10, 8);
    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 10, 8);
    public override string? CustomVisualPath => "res://DASacts/monsters/dungeon_boss/boulder.tscn";
    
    public Vector2 GridOffset { get; set; }

    private Creature _leader;

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        await PowerCmd.Apply<BoulderPower>(null, Creature, 1, Creature, null);
        var leader = CombatState.GetTeammatesOf(Creature).FirstOrDefault(c => c.Monster is EarthElemental);
        if (leader == null)
            return;
        _leader = leader;
        leader.Died += OnLeaderDeath;
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var growState = new MoveState(
            "GROW",
            GrowMove, new BuffIntent(), new DebuffIntent());

        growState.FollowUpState = growState;
        
        var states = new List<MoveState>(new []{growState});

        return new MonsterMoveStateMachine(states, growState);
    }

    private async Task GrowMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.GainMaxHp(Creature, 5);
        if (_leader == null)
            return;
        await PowerCmd.Apply<StrengthPower>(null, _leader, 2, Creature, null);
    }
    
    private async void OnLeaderDeath(Creature leader)
    {
        leader.Died -= OnLeaderDeath;
        _leader = null;
        await CreatureCmd.Escape(Creature);
    }
}