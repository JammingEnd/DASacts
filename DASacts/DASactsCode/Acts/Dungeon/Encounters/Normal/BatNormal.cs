using DASacts.DASactsCode.Acts.Dungeon.Enemies;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace DASacts.DASactsCode.Acts.Dungeon.Encounters.Normal;

public class BatNormal() : DasEncounterModel(RoomType.Monster)
{
    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        var b1 = (GiantBat)ModelDb.Monster<GiantBat>().ToMutable();
        var b2 = (GiantBat)ModelDb.Monster<GiantBat>().ToMutable();

        b1.SliceFirst = true;
        b2.SliceFirst = false;
        return new List<(MonsterModel, string?)>
        {
            (b1, null),
            (b2, null),
        };
    }

    public override IEnumerable<MonsterModel> AllPossibleMonsters
    {
        get
        {
            yield return ModelDb.Monster<GiantBat>();
        }
    }
    public override bool IsValidForAct(ActModel act)
    {
        return act is DungeonAct;
    }
}