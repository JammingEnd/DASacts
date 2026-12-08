using DASacts.DASactsCode.Cards.Act1;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace DASacts.DASactsCode.Powers;

public abstract class DungeonMasterPower : DASactsPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Player)
        {
            await PowerCmd.Remove(this);
        }
    }
}


public class RollOnePower : DungeonMasterPower
{
    private bool _hasShuffled = false;
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if(power is not RollOnePower)
            return;
        if (applier == Owner)
        {
            foreach (var player in CombatState.Players)
            {
                await CardPileCmd.Shuffle(choiceContext, player);
            }
        }
    }

    public override async Task AfterShuffle(PlayerChoiceContext choiceContext, Player shuffler)
    {
        if(_hasShuffled)
            return;
        var ordererPile = CardPile.Get(PileType.Draw, shuffler).Cards.OrderByDescending(c => c.EnergyCost.Canonical).ToList();
        shuffler.PlayerCombatState.DrawPile.Clear();
        foreach (var card in ordererPile)
        {
            shuffler.PlayerCombatState.DrawPile.AddInternal(card);
        }

        _hasShuffled = true;
    }
}


public class RollTwoPower : DungeonMasterPower
{
    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        if (card.Type == CardType.Skill)
        {
            modifiedCost = originalCost + 1;
            return true;
        }
        if (card.Type == CardType.Power)
        {
            modifiedCost = originalCost - 1;
            return true;
        }
        modifiedCost = originalCost;
        return false;
    }
}

public class RollThreePower : DungeonMasterPower
{
    public override async Task AfterEnergySpent(CardModel card, int amount)
    {
        await CreatureCmd.GainBlock(Owner, amount * 3, ValueProp.Unpowered, null);
    }
}

public class RollFourPower : DungeonMasterPower
{
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if(power is not RollFourPower)
            return;
        if (applier == Owner)
        {
            foreach (var player in CombatState.Players)
            {
                await CardPileCmd.AddToCombatAndPreview<NatOneCard>(player.Creature, PileType.Discard, 1, null);
                await CardPileCmd.AddToCombatAndPreview<NatOneCard>(player.Creature, PileType.Draw, 1, null);
            }
        }
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<NatOneCard>()
    ];
}

public class RollFivePower : DungeonMasterPower
{
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if(power is not RollFivePower)
            return;
        if (applier == Owner)
        {
            foreach (var player in CombatState.Players)
            {
                await CardPileCmd.AddToCombatAndPreview<Dazed>(player.Creature, PileType.Discard, 3, null);
                await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, 1, Owner, null);
            }
        }
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<Burn>()
    ];
}
public class RollSixPower : DungeonMasterPower
{
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if(power is not RollSixPower)
            return;
        if (applier == Owner)
        {
            await PowerCmd.Apply<WeakPower>(choiceContext, Owner, 2, Owner, null);
            await PowerCmd.Apply<VulnerablePower>(choiceContext, Owner, 2, Owner, null);
        }
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromPower<VulnerablePower>()
    ];
}