using BaseLib.Utils;
using DASacts.DASactsCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace DASacts.DASactsCode.Cards.Act1;

[Pool(typeof(StatusCardPool))]
public class NatOneCard() : DASactsCard(-1, CardType.Status, CardRarity.Status, TargetType.Self)
{
    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (card == this && this.Pile.Type == PileType.Hand)
        {
            await PowerCmd.Apply<NatOnePower>(new BlockingPlayerChoiceContext(), Owner.Creature, 1, Owner.Creature, null);
        }
    }
}