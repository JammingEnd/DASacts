using DASacts.DASactsCode.Acts.Dungeon.Enemies;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace DASacts.DASactsCode.Acts.Dungeon.Encounters.Boss;

public class SnakeSwarmEncounter() : DasEncounterModel(RoomType.Boss)
{
    public override bool HasScene => true;
    public override string? CustomScenePath => "res://DASacts/scenes/encounters/snake_swarm_encounter.tscn";

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        var s1 = (SnakeSwarm)ModelDb.Monster<SnakeSwarm>().ToMutable();
        var s2 = (SnakeSwarm)ModelDb.Monster<SnakeSwarm>().ToMutable();
        var s3 = (SnakeSwarm)ModelDb.Monster<SnakeSwarm>().ToMutable();
        var s4 = (SnakeSwarm)ModelDb.Monster<SnakeSwarm>().ToMutable();
        var s5 = (SnakeSwarm)ModelDb.Monster<SnakeSwarm>().ToMutable();

        s1.SweepFirst = true;
        s2.SweepFirst = false;
        s2.SweepLast = false;
        s3.SweepFirst = true;
        s4.SweepLast = true;
        s5.SweepFirst = false;
        s5.SweepFirst = false;
        return new List<(MonsterModel, string?)>
        {
            (s1, "s1"),
            (s2, "s2"),
            (s3, "s3"),
            (s4, "s4"),
            (s5, "s5"),
            (ModelDb.Monster<SnakeAssemble>().ToMutable(), "s6"),
        };
    }

    public override IReadOnlyList<string> Slots => [
        "s1", "s2", "s3", "s4", "s5", "s6"
    ];

    public override IEnumerable<MonsterModel> AllPossibleMonsters
    {
        get
        {
            yield return ModelDb.Monster<SnakeSwarm>();
            yield return ModelDb.Monster<SnakeAssemble>();
        }
    }

    public override bool IsValidForAct(ActModel act)
    {
        return act is DungeonAct;
    }
}
