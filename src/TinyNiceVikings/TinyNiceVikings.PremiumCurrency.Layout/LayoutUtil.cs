using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class LayoutUtil
{
	public static bool HasEnoughResourcesForBoat(Player player, LootList lootlist)
	{
		return player.inventory.CanPlayerAffordThs(lootlist);
	}

	public static bool HasEnoughGoldForBoat(Player player, LootList lootlist)
	{
		return player.inventory.GetItemCount(LootType.Gold) >= lootlist.GetItemCount(LootType.Gold);
	}
}
