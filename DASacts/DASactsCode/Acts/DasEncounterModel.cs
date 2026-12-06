using BaseLib.Abstracts;
using DASacts.DASactsCode.Extensions;
using MegaCrit.Sts2.Core.Rooms;

namespace DASacts.DASactsCode.Acts;

public abstract class DasEncounterModel(RoomType roomType) : CustomEncounterModel(roomType)
{
    public override string? CustomScenePath => Id.Entry.EncounterScenePath();
    public override string? CustomRunHistoryIconPath => Id.Entry.RunHistoryIconPath();
    public override string? CustomRunHistoryIconOutlinePath => Id.Entry.RunHistoryIconOutlinePath();
    public override string BossNodePath => Id.Entry.RunHistoryIconBasePath();
}