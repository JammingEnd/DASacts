using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Encounters;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace DASacts.DASactsCode.Powers;

public class LivingCagePower : DASactsPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private int _defaultStacks;
    private int _currentStacks;

    private List<CardModel> _heldCards = new();
    
    public override int DisplayAmount => _currentStacks;
    public void SetDefaultStacks(int defaultStacks)
    {
        _defaultStacks = defaultStacks;
        _currentStacks = defaultStacks;
    }

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != CombatSide.Player)
        {
            foreach (var card in _heldCards)
            {
                if (card is { } held)
                {
                    await CardCmd.Exhaust(new BlockingPlayerChoiceContext(), held);
                }
            }
            _heldCards.Clear();
            return;
        }
        foreach (var player in CombatState.Players)
        {
            var hand = CardPile.Get(PileType.Hand, player);
            if (hand == null || hand.Cards.Count == 0)
                continue;

            var card = player.RunState.Rng.CombatCardSelection.NextItem(hand.Cards);
            _heldCards.Add(card);
            await CardPileCmd.RemoveFromCombat(card);
        }
        
        _currentStacks = _defaultStacks;
        InvokeDisplayAmountChanged();
    }

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if (target == Owner)
        {
            var taken = result.UnblockedDamage;
            _currentStacks -= taken;
            _currentStacks = Math.Max(0, _currentStacks);
            InvokeDisplayAmountChanged();
            if (_currentStacks <= 0)
            {
                await ClearTakenCards();
            }
        }
    }

    private async Task ClearTakenCards()
    {
        foreach (var card in _heldCards)
        {
            if (card is { } held)
            {
                held.HasBeenRemovedFromState = false;
                await CardPileCmd.Add(held, PileType.Hand);
            }
        }
        _heldCards.Clear();
    }
}
