using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DASacts.DASactsCode.Powers;

public class ZombiePower : DASactsPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source, bool wasRemovalPrevented,
        float deathAnimLength)
    {
        if(creature != Owner)
            return;
        
        await PowerCmd.Apply<StrengthPower>(choiceContext, CombatState.GetTeammatesOf(creature), (int)(Amount * 0.5), creature, null);
        await PowerCmd.Apply<RegenPower>(choiceContext, CombatState.GetTeammatesOf(creature), Amount, creature, null);
    }
}