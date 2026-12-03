using TinyNiceVikings.Economy;

namespace TinyNiceVikings.TutorialSystem;

internal class HintManager
{
	internal static bool ShowHintAboveBoatShop;

	internal static bool ShowHintAboveRecruitmentShop;

	internal static bool ShowHintAbovePetShop;

	internal static bool HasSomethingToDoInHeroStore;

	internal static bool HasSomethingToDoInWeaponStore;

	internal static bool HasSomethingToDoInRecruitStore;

	internal static void CheckHints(Player player)
	{
		CheckWeaponsShop(player);
		CheckBoatShop(player);
	}

	internal static void CheckWeaponsShop(Player player)
	{
		ShowHintAboveRecruitmentShop = false;
		HasSomethingToDoInHeroStore = false;
		HasSomethingToDoInRecruitStore = false;
		HasSomethingToDoInWeaponStore = false;
		int numberOfEquippedWeapons = player.inventory.weaponsInventory.GetNumberOfEquippedWeapons();
		if (numberOfEquippedWeapons < 4 && player.inventory.weaponsInventory.GetNumberOfUniqueWeaponsInReserve(ExcludeEquipped: true) > 0)
		{
			HasSomethingToDoInWeaponStore = true;
			ShowHintAboveRecruitmentShop = true;
		}
		if (player.inventory.weaponsInventory.GetNumberOfNearlyBrokenWeaponsThatAreEquipped() > 0)
		{
			HasSomethingToDoInWeaponStore = true;
			ShowHintAboveRecruitmentShop = true;
		}
		if (player.inventory.weaponsInventory.GetNumberOfWeaponsThatCanBeUpgraded(out var _) > 0)
		{
			HasSomethingToDoInWeaponStore = true;
			ShowHintAboveRecruitmentShop = true;
		}
		if (player.herostatusinfo.hasHeroThatCanLevelUp() > -1)
		{
			HasSomethingToDoInHeroStore = true;
			ShowHintAboveRecruitmentShop = true;
		}
		if (player.herostatusinfo.HasNewHero() > -1)
		{
			HasSomethingToDoInHeroStore = true;
			ShowHintAboveRecruitmentShop = true;
		}
	}

	internal static void CheckBoatShop(Player player)
	{
		ShowHintAboveBoatShop = false;
		if (EconomyData.pricecheck == null)
		{
			EconomyData.pricecheck = new PriceCheck();
		}
		EconomyData.pricecheck.CanPlayerAffordNextBoatSeat_AndIsThereOneToBuy(player, out var NewBoatCanBePurchased, out var NewSeatCanBePurchased);
		if (NewBoatCanBePurchased || NewSeatCanBePurchased)
		{
			ShowHintAboveBoatShop = true;
		}
	}
}
