using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using YuWanCard.Core.Abstracts;
using YuWanCard.Core.HealthBar;

namespace YuWanCard.Powers;

public class AbsorptionPower : YuWanPowerModel, IHealthBarOverlaySource
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("GuardAmount", 2m)];

    // The engine calculates each real hit twice; only the apply callback spends the shield.
    private int _pendingAbsorption;

    public override decimal ModifyHpLostAfterOsty(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, DamagePreviewTiming timing)
    {
        if (target != Owner || Amount <= 0 || amount <= 0)
        {
            return amount;
        }

        int absorbed = (int)Math.Min(Amount, decimal.Ceiling(amount));
        if (timing == DamagePreviewTiming.None)
            _pendingAbsorption = absorbed;
        return Math.Max(0m, amount - absorbed);
    }

    public override Task AfterModifyingHpLostAfterOsty()
    {
        int absorbed = _pendingAbsorption;
        _pendingAbsorption = 0;
        SetAmount(Math.Max(0, Amount - absorbed));
        return Task.CompletedTask;
    }

    public IEnumerable<HealthBarOverlaySegment> GetHealthBarOverlaySegments(HealthBarOverlayContext context)
    {
        if (Amount > 0 && context.Creature == Owner)
        {
            yield return new HealthBarOverlaySegment(
                Amount,
                new Color(1f, 0.84f, 0f), // gold/yellow
                HealthBarOverlayDirection.FromRight);
        }
    }
}
