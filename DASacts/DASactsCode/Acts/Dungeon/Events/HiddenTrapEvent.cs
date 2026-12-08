using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Events;

namespace DASacts.DASactsCode.Acts.Dungeon.Events;

public class HiddenTrapEvent : CustomEventModel
{
    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        return
        [
            Option(Reach),
            Option(Avoid)
        ];
    }

    private async Task Reach()
    {
        
        
    }

    private async Task Avoid()
    {
        
        
    }
}