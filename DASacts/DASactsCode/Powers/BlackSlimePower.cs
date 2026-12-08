using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace DASacts.DASactsCode.Powers;

public class BlackSlimePower : DASactsPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if (target == Owner)
        {
            if(cardSource == null)
                return;
            
            if (dealer.Block > 0)
            {
                await CreatureCmd.Damage(choiceContext, dealer, (int)(Amount * 0.5), ValueProp.Unpowered, null, null);
            }
            else
            {
                await CreatureCmd.Damage(choiceContext, dealer, Amount, ValueProp.Unpowered, null, null);
            }
        }
    }
}