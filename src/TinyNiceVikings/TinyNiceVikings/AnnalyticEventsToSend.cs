namespace TinyNiceVikings;

public class AnnalyticEventsToSend
{
	public void SendSessionStartTimer()
	{
	}

	public void SendSessionEndTimer()
	{
	}

	public void TEST()
	{
	}

	public void PrepareAndSendEndOfRaidEvents(int heroID, int heroAsscensionLevel, int boatCapacity, int recruitCount, int[] weaponIndexies, bool lost, int HighestRaidReached = -1)
	{
	}

	public void SendPurchaseEvent(string PurchasePackageID)
	{
	}

	public void SendWhereHackSilverWasSpent(string PurchaseID, string PurchaseLocation, int AmountSpent, string PurchaseReceipt = "")
	{
	}
}
