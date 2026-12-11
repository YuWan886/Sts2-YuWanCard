using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using YuWanCard.Core.Abstracts;
using YuWanCard.Utils;

namespace YuWanCard.Enchantments;

public sealed class ArthropodKiller : YuWanEnchantmentModel
{
    public override bool ShowAmount => true;
    public override bool IsStackable => false;

    public override bool CanEnchant(CardModel card)
    {
        return base.CanEnchant(card) && CardUtils.HasDamageVariable(card);
    }
}

// The game calculates each target separately here, for both previews and actual hits.
[HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.GetDamageResults))]
internal static class ArthropodKillerBlockPatch
{
    private static void Prefix(Creature target, ref ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (cardSource?.Enchantment is ArthropodKiller && dealer != null && dealer == cardSource.Owner?.Creature &&
            props.IsPoweredAttack() && ArthropodUtils.IsArthropod(target))
        {
            props |= ValueProp.Unblockable;
        }
    }
}
