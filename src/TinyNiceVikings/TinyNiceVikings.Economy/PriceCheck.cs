using TinyNiceVikings.Boats;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.Economy;

internal class PriceCheck
{
	public void CanPlayerAffordNextBoatSeat_AndIsThereOneToBuy(Player player, out bool NewBoatCanBePurchased, out bool NewSeatCanBePurchased)
	{
		NewBoatCanBePurchased = false;
		NewSeatCanBePurchased = false;
		PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
		CostInfo costForSeat = BoatCosts.GetCostForSeat(mostRecentlySelectedBoatData.ThisBoatType);
		int maximumSeatsForThisBoat = BoatCosts.GetMaximumSeatsForThisBoat(mostRecentlySelectedBoatData.ThisBoatType);
		if (mostRecentlySelectedBoatData.SeatsBuilt < maximumSeatsForThisBoat)
		{
			LootList asLootList = costForSeat.GetAsLootList();
			NewSeatCanBePurchased = player.inventory.CanPlayerAffordThs(asLootList);
			return;
		}
		BoatType nextboattype;
		CostInfo nextBoatCosts = BoatCosts.GetNextBoatCosts(mostRecentlySelectedBoatData, out nextboattype);
		LootList asLootList2 = nextBoatCosts.GetAsLootList();
		if (nextboattype != BoatType.Count && player.boatdatamanager.playerboatdata[(int)nextboattype].IsAvailableForPurchase)
		{
			NewBoatCanBePurchased = player.inventory.CanPlayerAffordThs(asLootList2);
		}
	}
}
