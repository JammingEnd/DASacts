using DASacts.DASactsCode.Acts.Dungeon.Enemies;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace DASacts.DASactsCode.Acts.Dungeon.Encounters.Normal;

public class ZombieNormal() : DasEncounterModel(RoomType.Monster)
{
    
    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        int type = Rng.NextInt(2);

            var z1 = (ZombieDefault)ModelDb.Monster<ZombieDefault>().ToMutable();
            var z2 = (ZombieDefault)ModelDb.Monster<ZombieDefault>().ToMutable();
            z1.SmackFirst = false;
            z2.SmackFirst = true;
        if (type == 0)
        {
            var z3 = (ZombieDefault)ModelDb.Monster<ZombieDefault>().ToMutable();
            var z4 = (ZombieDefault)ModelDb.Monster<ZombieDefault>().ToMutable();

            z3.SmackFirst = false;
            z4.SmackFirst = true;
            
            return new List<(MonsterModel, string?)>
            {
                (z1, null),
                (z2, null),
                (z3, null),
                (z4, null),
            };
        }
        return new List<(MonsterModel, string?)>
        {
            (z1, null),
            (z2, null),
            (ModelDb.Monster<ZombieHulk>().ToMutable(), null),
        };
    }

    public override IEnumerable<MonsterModel> AllPossibleMonsters
    {
        get
        {
            yield return ModelDb.Monster<ZombieDefault>();
            yield return ModelDb.Monster<ZombieHulk>();
        }
    }
    public override bool IsValidForAct(ActModel act)
    {
        return act is DungeonAct;
    }
    
    
}