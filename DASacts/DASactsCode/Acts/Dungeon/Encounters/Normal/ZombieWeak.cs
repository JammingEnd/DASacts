using DASacts.DASactsCode.Acts.Dungeon.Enemies;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace DASacts.DASactsCode.Acts.Dungeon.Encounters.Normal;


public class ZombieWeak() : DasEncounterModel(RoomType.Monster)
{
    public override bool IsWeak => true;
    
    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        var z1 = (ZombieDefault)ModelDb.Monster<ZombieDefault>().ToMutable();
        var z2 = (ZombieDefault)ModelDb.Monster<ZombieDefault>().ToMutable();
        z1.SmackFirst = false;
        z2.SmackFirst = true;
        return new List<(MonsterModel, string?)>
        {
            (z1, null),
            (z2, null),
        };
    }

    public override IEnumerable<MonsterModel> AllPossibleMonsters
    {
        get
        {
            yield return ModelDb.Monster<ZombieDefault>();
        }
    }
    public override bool IsValidForAct(ActModel act)
    {
        return act is DungeonAct;
    }
}