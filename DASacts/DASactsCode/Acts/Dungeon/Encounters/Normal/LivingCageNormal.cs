using DASacts.DASactsCode.Acts.Dungeon.Enemies;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace DASacts.DASactsCode.Acts.Dungeon.Encounters.Normal;

public class LivingCageNormal() : DasEncounterModel(RoomType.Monster)
{
    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        return new List<(MonsterModel, string?)>
        {
            (ModelDb.Monster<LivingCage>().ToMutable(), null),
        };
    }

    public override IEnumerable<MonsterModel> AllPossibleMonsters
    {
        get
        {
            yield return ModelDb.Monster<LivingCage>();
        }
    }
    public override bool IsValidForAct(ActModel act)
    {
        return act is DungeonAct;
    }
}