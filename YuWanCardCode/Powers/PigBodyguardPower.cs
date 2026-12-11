using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using YuWanCard.Core.Abstracts;

namespace YuWanCard.Powers;

public abstract class PigBodyguardPower : YuWanPowerModel
{
    // Only redirected attacks spend the pet's own block. A direct hit already went through block resolution.
    private bool _redirectedToOwner;
    private decimal _pendingBlockLoss;

    public override Creature ModifyUnblockedDamageTarget(Creature target, decimal amount, ValueProp props, Creature? dealer)
    {
        _redirectedToOwner = target == Owner.PetOwner?.Creature && Owner.IsAlive && props.IsPoweredAttack();
        return _redirectedToOwner ? Owner : target;
    }

    public override decimal ModifyHpLostAfterOsty(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, DamagePreviewTiming timing)
    {
        if (!_redirectedToOwner || target != Owner || amount <= 0)
            return amount;

        decimal blocked = Math.Min(Owner.Block, amount);
        if (timing == DamagePreviewTiming.None)
            _pendingBlockLoss = blocked;
        return amount - blocked;
    }

    public override Task AfterModifyingHpLostAfterOsty()
    {
        decimal blocked = _pendingBlockLoss;
        _pendingBlockLoss = 0;
        Owner.LoseBlockInternal(blocked);
        return Task.CompletedTask;
    }
}
