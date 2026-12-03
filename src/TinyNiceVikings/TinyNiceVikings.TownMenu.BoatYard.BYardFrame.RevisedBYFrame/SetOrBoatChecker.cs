using TinyNiceVikings.Boats;
using TinyNiceVikings.Economy;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.BoatYard.BYardFrame.RevisedBYFrame;

internal class SetOrBoatChecker
{
	public bool CurrentBoatAtMaxSeats;

	public bool NextBoatIsAvailableForPurchase;

	public bool NextBoatHasBeenUnlcokedThroughtGuardian;

	public LootList costforThing;

	public bool AllBoatsPurchased;

	public BoatType nextboattype;

	public void CheckSeatOrBoatAvailabilityAndCost(Player player)
	{
		PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
		costforThing = EconomyData.GetCostForBoatSeat(mostRecentlySelectedBoatData.ThisBoatType);
		int maximumSeatsForThisBoat = BoatCosts.GetMaximumSeatsForThisBoat(mostRecentlySelectedBoatData.ThisBoatType);
		if (mostRecentlySelectedBoatData.SeatsBuilt >= maximumSeatsForThisBoat)
		{
			CurrentBoatAtMaxSeats = true;
		}
		else
		{
			CurrentBoatAtMaxSeats = false;
		}
		mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
		CostInfo nextBoatCosts = BoatCosts.GetNextBoatCosts(mostRecentlySelectedBoatData, out nextboattype);
		LootList asLootList = nextBoatCosts.GetAsLootList();
		if (mostRecentlySelectedBoatData.ThisBoatType < BoatType.FourteenthBoat_Griffin)
		{
			if (player.boatdatamanager.playerboatdata[(int)(mostRecentlySelectedBoatData.ThisBoatType + 1)].IsAvailableForPurchase && CurrentBoatAtMaxSeats)
			{
				NextBoatHasBeenUnlcokedThroughtGuardian = true;
				NextBoatIsAvailableForPurchase = true;
			}
			else
			{
				NextBoatHasBeenUnlcokedThroughtGuardian = false;
				NextBoatIsAvailableForPurchase = false;
			}
		}
		else
		{
			AllBoatsPurchased = true;
		}
		if (CurrentBoatAtMaxSeats && !AllBoatsPurchased && NextBoatHasBeenUnlcokedThroughtGuardian && NextBoatIsAvailableForPurchase)
		{
			costforThing = asLootList;
		}
	}
}
