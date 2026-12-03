namespace TinyNiceVikings.TownMenu.Pier.BoatInfoBox;

internal class BoatInfoData
{
	internal static int NumberOfUnitsShortThePlayerIs;

	internal static int NumberOfSeatsInThisBoat;

	internal static bool DoesBoatHaveInfoTab(Player player)
	{
		bool result = false;
		PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
		NumberOfSeatsInThisBoat = mostRecentlySelectedBoatData.SeatsBuilt;
		if (mostRecentlySelectedBoatData.SeatsBuilt > player.playerarmy.getCurrentTotalUnitsInBaseCamp())
		{
			result = true;
			NumberOfUnitsShortThePlayerIs = (int)((long)mostRecentlySelectedBoatData.SeatsBuilt - (long)player.playerarmy.getCurrentTotalUnitsInBaseCamp());
		}
		return result;
	}
}
