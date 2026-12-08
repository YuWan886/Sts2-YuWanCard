using YuWanCard.Core.Abstracts;
using YuWanCard.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace YuWanCard.Relics;

[Pool(typeof(SharedRelicPool))]
public class TriplePlay : YuWanRelicModel
{
    private CardType? _lastCardType;
    private int _consecutiveCount;

    public override RelicRarity Rarity => RelicRarity.Shop;

    public override bool ShowCounter => _consecutiveCount > 0 && CombatManager.Instance.IsInProgress;

    public override int DisplayAmount => _consecutiveCount;

    public TriplePlay() : base(true)
    {
    }

    public override Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side == Owner.Creature.Side)
        {
            _lastCardType = null;
            _consecutiveCount = 0;
            InvokeDisplayAmountChanged();
        }
        return Task.CompletedTask;
    }

    public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
    {
        // Card previews can query this repeatedly before the card is played.
        return GetNextCount(card) == 3 ? playCount + 1 : playCount;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (!cardPlay.IsFirstInSeries)
        {
            return Task.CompletedTask;
        }

        int nextCount = GetNextCount(cardPlay.Card);
        if (nextCount == 0)
        {
            return Task.CompletedTask;
        }

        _lastCardType = cardPlay.Card.Type;
        _consecutiveCount = nextCount == 3 ? 0 : nextCount;
        InvokeDisplayAmountChanged();

        if (nextCount == 3)
        {
            Flash();
            AudioUtils.Play("res://YuWanCard/sounds/vfx/33.mp3");
        }

        return Task.CompletedTask;
    }

    private int GetNextCount(CardModel card)
    {
        if (Owner == null || card.Owner != Owner || card.Type is CardType.Status or CardType.Curse)
        {
            return 0;
        }

        return _lastCardType == card.Type ? _consecutiveCount + 1 : 1;
    }
}
