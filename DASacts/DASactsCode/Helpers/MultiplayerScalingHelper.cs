using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Models;

namespace DASacts.DASactsCode.Helpers;

public static class MultiplayerScalingHelper
{
    public static decimal GetMultiplier(ICombatState? combatState)
    {
        if (combatState == null || combatState.Players.Count <= 1)
        {
            return 1m;
        }

        return combatState.Players.Count
            * MultiplayerScalingModel.GetMultiplayerScaling(combatState.Encounter, combatState.RunState.CurrentActIndex);
    }
    
    public static int ScaleForMp(this int value, ICombatState? combatState)
    {
        return (int)Math.Ceiling(value * GetMultiplier(combatState));
    }
    
    public static decimal ScaleForMp(this decimal value, ICombatState? combatState)
    {
        return value * GetMultiplier(combatState);
    }
}
