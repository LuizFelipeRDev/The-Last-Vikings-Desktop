using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Economy;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.TownMenu.BoatYard;

internal class TryToBuySeat
{
	internal static bool TryToBuySeatNow(Player player, BoatType boattype)
	{
		bool result = false;
		LootList costForBoatSeat = EconomyData.GetCostForBoatSeat(boattype);
		if (player.inventory.CanPlayerAffordThs(costForBoatSeat) && player.inventory.SpendLoot(costForBoatSeat, player.pvp_ticketsystem, LocationOfSpend.BoatSeat))
		{
			player.stats.BuyNewSeatIncreaseCount(1);
			BoatSeatAddSystem.AddSeat(player, boattype);
			player.pvp_ticketsystem.SetUploadArmy();
			result = true;
			if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowHintAboveBoatShop)
			{
				TownTutorialManager.DeactivateTutorial(player);
			}
		}
		return result;
	}

	internal static bool TryToBuyBoatNow(Player player, BoatType boattype)
	{
		bool result = false;
		LootList asLootList = BoatCosts.GetBoatCostByBoat(boattype).GetAsLootList();
		if (player.inventory.CanPlayerAffordThs(asLootList) && player.inventory.SpendLoot(asLootList, player.pvp_ticketsystem, LocationOfSpend.NewBoat))
		{
			result = true;
		}
		return result;
	}
}
