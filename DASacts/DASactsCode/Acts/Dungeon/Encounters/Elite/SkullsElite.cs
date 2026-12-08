using DASacts.DASactsCode.Acts.Dungeon.Enemies;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace DASacts.DASactsCode.Acts.Dungeon.Encounters.Elite;

public class SkullsElite() : DasEncounterModel(RoomType.Elite)
{
    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        return new List<(MonsterModel, string?)>
        {
            (ModelDb.Monster<SkullSentryRed>().ToMutable(), null),
            (ModelDb.Monster<SkullSentryBlue>().ToMutable(), null),
            (ModelDb.Monster<SkullSentryYellow>().ToMutable(), null),
            (ModelDb.Monster<SkullSentryGreen>().ToMutable(), null),
        };
    }

    public override IEnumerable<MonsterModel> AllPossibleMonsters
    {
        get
        {
            yield return ModelDb.Monster<SkullSentryRed>();
            yield return ModelDb.Monster<SkullSentryBlue>();
            yield return ModelDb.Monster<SkullSentryYellow>();
            yield return ModelDb.Monster<SkullSentryGreen>();
        } 
    }
    public override bool IsValidForAct(ActModel act)
    {
        return act is DungeonAct;
    }
}