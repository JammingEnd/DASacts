using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace DASacts.DASactsCode.Powers;

public abstract class SkullSentryPower : DASactsPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}

public class SkullRedPower : SkullSentryPower
{
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side == CombatSide.Enemy)
        {
            var enemy = Owner.Monster.RunRng.CombatTargets.NextItem(combatState.GetTeammatesOf(Owner));
            await PowerCmd.Apply<StrengthPower>(null, enemy, Amount, Owner, null);
        }
    }
}

public class SkullBluePower : SkullSentryPower
{
    public override bool ShouldScaleInMultiplayer => true;

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side == CombatSide.Enemy)
        {
            foreach (var target in participants)
            {
                await CreatureCmd.GainBlock(target, Amount, ValueProp.Move, null, true);
            }
        }
    }
}

public class SkullYellowPower : SkullSentryPower
{
    public override bool ShouldScaleInMultiplayer => true;
    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source, bool wasRemovalPrevented,
        float deathAnimLength)
    {
        if (creature == Owner)
        {
            foreach (var target in CombatState.GetTeammatesOf(creature))
            {
                await PowerCmd.Apply<PlatingPower>(null, target, Amount, Owner, null);
            }
        }
    }
}

public class SkullGreenPower : SkullSentryPower
{
    public override bool ShouldScaleInMultiplayer => true;
    
    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if(target == Owner)
        {
            if (result.UnblockedDamage > 0)
            {
                foreach (var ally in CombatState.GetTeammatesOf(target))
                {
                    if(ally == target)
                        continue;
                    await CreatureCmd.Heal(ally, Amount);
                }
            }
        }
    }
}