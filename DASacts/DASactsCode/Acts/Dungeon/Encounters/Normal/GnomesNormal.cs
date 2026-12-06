using DASacts.DASactsCode.Acts.Dungeon.Enemies;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace DASacts.DASactsCode.Acts.Dungeon.Encounters.Normal;


public class GnomesNormal() : DasEncounterModel(RoomType.Monster)
{

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        return new List<(MonsterModel, string?)>
        {
            (ModelDb.Monster<DungeonGnomeAngry>().ToMutable(), null),
            (ModelDb.Monster<DungeonGnomeDumb>().ToMutable(), null),
            (ModelDb.Monster<DungeonGnomeSmart>().ToMutable(), null),
        };
    }

    public override IEnumerable<MonsterModel> AllPossibleMonsters
    {
        get
        {
            yield return ModelDb.Monster<DungeonGnomeAngry>();
            yield return ModelDb.Monster<DungeonGnomeDumb>();
            yield return ModelDb.Monster<DungeonGnomeSmart>();
        }
    }

    public override bool IsValidForAct(ActModel act)
    {
        return act is DungeonAct;
    }
}