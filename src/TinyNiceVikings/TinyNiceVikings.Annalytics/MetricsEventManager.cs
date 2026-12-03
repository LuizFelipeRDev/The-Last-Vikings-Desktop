using Spring.Comms;

namespace TinyNiceVikings.Annalytics;

internal class MetricsEventManager
{
	private static Player playerinstance;

	public static EventSender googleeventsender;

	internal static void SetPlayerRef(Player _player)
	{
		googleeventsender = new EventSender(_player);
		playerinstance = _player;
		bool HasThisID;
		string thisUID = playerinstance.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
	}

	internal static void SubmitCOMMON()
	{
	}

	internal static void SubmitPURCHASE(string Indentifier, string RecieptID, int SalePercentSaving, PURCHASELOCATION purchaselocation)
	{
		Purchase.SetIAPPurchase(playerinstance, out var _, Indentifier, RecieptID, SalePercentSaving, purchaselocation);
	}

	internal static void SubmitFREEPREMIUM()
	{
	}

	internal static void submitSPEND()
	{
	}

	internal static void submitERROR()
	{
	}

	internal static void submitSPLEVELEND()
	{
	}
}
