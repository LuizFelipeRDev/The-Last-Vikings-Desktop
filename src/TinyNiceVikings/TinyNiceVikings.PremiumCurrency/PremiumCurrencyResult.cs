using TinyNiceVikings.LootUsage;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroButtons;

namespace TinyNiceVikings.PremiumCurrency;

internal class PremiumCurrencyResult
{
	internal static bool PlayerPurchasedMercenaries = false;

	internal static void MakePurchase(IAPType iaptype, int CoinsToSpend, Player player)
	{
		if (player.inventory.Gipc() >= CoinsToSpend)
		{
			player.inventory.Spc(CoinsToSpend, PcLoc.None);
			switch (iaptype)
			{
			case IAPType.Mercenaries:
				PlayerPurchasedMercenaries = true;
				break;
			}
		}
	}

	internal static void SpendGold(IAPType iaptype, int GoldToSpend, Player player)
	{
		if (player.inventory.GetItemCount(LootType.Gold) >= GoldToSpend)
		{
			if (iaptype != IAPType.EquipmentInformation && iaptype == IAPType.HeroLevelUp)
			{
				player.inventory.SpendGoldToLevelUpHero_ChinnyCallMightNotBeUsed(GoldToSpend);
				Game1.nextgamestate = GameState.LevelUpHeroViewSetUp;
				Game1.screenfade.BeginFade(FadeToBlack: true);
				HeroSelectButtonManager.BlockAllInput = false;
			}
		}
	}

	internal static void DoSpecialAction(IAPType iaptype, Player player)
	{
		switch (iaptype)
		{
		case IAPType.EquipmentMerge:
			DoMerge(player);
			break;
		case IAPType.EquipmentBrokenDiscard:
			break;
		case IAPType.EquipmentInformation:
			DoMerge(player);
			break;
		case IAPType.EquipmentSell:
			break;
		}
	}

	private static void DoMerge(Player player)
	{
		player.inventory.weaponsInventory.PerformMerge((int)LayoutSharedData.weaponRef, LayoutSharedData.weaponMergeSuccessRate, LayoutSharedData.goldToSpend, player);
		Game1.screenfade.BeginFade(FadeToBlack: true);
		Game1.nextgamestate = GameState.MergeResultRevealSetUp;
	}

	internal static void resetAll()
	{
	}
}
