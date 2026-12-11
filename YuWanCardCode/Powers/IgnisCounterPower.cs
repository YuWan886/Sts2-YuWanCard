using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using YuWanCard.Core.Abstracts;

namespace YuWanCard.Powers;

public sealed class IgnisCounterPower : YuWanPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || result.UnblockedDamage <= 0 || Owner.IsDead ||
            dealer == null || dealer.Side == Owner.Side || dealer.IsDead)
        {
            return;
        }

        int damage = Amount;
        Flash();
        await PowerCmd.Remove(this);
        await CreatureCmd.Damage(choiceContext, [new DamageTargetData(dealer) { hitVfx = "vfx/vfx_attack_blunt" }],
            damage, ValueProp.Move, Owner, null, null);
        if (dealer.IsAlive && (dealer.Player ?? dealer.PetOwner) != null)
        {
            await CardPileCmd.AddToCombatAndPreview<Burn>(dealer, PileType.Discard, 1, null);
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player)
        {
            return;
        }

        await PowerCmd.Remove(this);
    }
}
