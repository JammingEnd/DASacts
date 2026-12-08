using BaseLib.Abstracts;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Unlocks;

namespace DASacts.DASactsCode.Acts.Dungeon;

public sealed class DungeonAct() : CustomActModel(1)
{
    public override int Index => 0;

    public override bool IsDefault => false;
    
    public override IEnumerable<EncounterModel> GenerateAllEncounters()
    {
        return
        [
        ];
    }
    public override IEnumerable<AncientEventModel> AllAncients => Act1Ancients;
    
    public override Color MapTraveledColor => new("28231D");
    public override Color MapUntraveledColor => new("877256");
    public override Color MapBgColor => new("A78A67");

    public override IEnumerable<EventModel> AllEvents  =>
    [
        ModelDb.Event<TrashHeap>()
    ];
    protected override string CustomMapTopBgPath => "res://DASacts/images/map/map_bgs/dungeon/map_top_dungeon.png";
    protected override string CustomMapMidBgPath => "res://DASacts/images/map/map_bgs/dungeon/map_middle_dungeon.png";
    protected override string CustomMapBotBgPath => "res://DASacts/images/map/map_bgs/dungeon/map_bottom_dungeon.png";
    protected override string CustomBackgroundScenePath => "res://DASacts/scenes/backgrounds/dungeon/dungeon_act_background.tscn";
    protected override BackgroundAssets CustomGenerateBackgroundAssets(Rng rng)
    {
        return new CustomBackgroundAssets(CustomBackgroundScenePath, [], null!);
    }
    protected override string CustomRestSiteBackgroundPath => "res://DASacts/scenes/backgrounds/dungeon/dungeon_rest_site.tscn";
    
    public override bool IsUnlocked(UnlockState unlockState)
    {
        return true;
    }

    public override bool Equals(object? obj)
    {
        return obj is DungeonAct;
    }

    public override int GetHashCode()
    {
        return typeof(DungeonAct).GetHashCode();
    }
}