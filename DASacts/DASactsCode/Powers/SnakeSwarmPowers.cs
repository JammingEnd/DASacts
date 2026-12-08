
using DASacts.DASactsCode.Acts.Dungeon.Enemies;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace DASacts.DASactsCode.Powers;

public abstract class SnakeBossPower : DASactsPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}

public class SnakeSwarmPower : SnakeBossPower
{
    public bool _canMerge = true;
    
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side == CombatSide.Enemy)
        {
            if(!_canMerge)
                return;
            if (Amount == 1)
            {
                var possibleAllies = combatState.GetTeammatesOf(Owner).Where(e => e != Owner && e.GetPower<SnakeSwarmPower>() != null);
                if (!possibleAllies.Any())                                                                                                                               
                    return;
                var ally = Owner.Monster.RunRng.CombatTargets.NextItem(possibleAllies);
                if (ally != null)
                {
                    await PowerCmd.Remove<SnakeSwarmPower>(ally);
                    await CreatureCmd.Kill(ally);
                    await CreatureCmd.Kill(Owner);
                    
                    var model = (SnakeAssemble)ModelDb.Monster<SnakeAssemble>().ToMutable();
                    await CreatureCmd.Add(model, combatState, CombatSide.Enemy, GetFreeSlot(combatState));
                }
            }
            await PowerCmd.Decrement(this);

        }
    }

    private string? GetFreeSlot(ICombatState combatState)
    {
        var occupied = combatState.GetTeammatesOf(Owner).Where(c => c.IsAlive).Select(c => c.SlotName).ToHashSet();
        return combatState.Encounter?.Slots?.Where(s => !occupied.Contains(s)).FirstOrDefault();
    }
}

public class SnakeAssemblePower : SnakeBossPower
{
    public override PowerStackType StackType => PowerStackType.Single;
    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source, bool wasRemovalPrevented,
        float deathAnimLength)
    {
        if (creature == Owner)
        {
            var model = (SnakeSwarm)ModelDb.Monster<SnakeSwarm>().ToMutable();
            await CreatureCmd.Add(model, creature.CombatState, CombatSide.Enemy, GetFreeSlot(creature.CombatState));
        }
    }
    
    private string? GetFreeSlot(ICombatState combatState)
    {
        var occupied = combatState.GetTeammatesOf(Owner).Where(c => c.IsAlive).Select(c => c.SlotName).ToHashSet();
        return combatState.Encounter?.Slots?.Where(s => !occupied.Contains(s)).FirstOrDefault();
    }
}