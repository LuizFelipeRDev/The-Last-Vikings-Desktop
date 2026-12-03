using AnalyticsWrapper;
using SpringAdvert;
using TinyNiceVikings.Annalytics.gpgs;

namespace TinyNiceVikings.Annalytics;

internal class AnalyticsHelper
{
	public static void LogHacksilverSpend(string PurchaseType, string AmountSpent)
	{
		AnalyticsEventLog.TrackAnaylticsEvent("HACKSILVER_SPEND", PurchaseType, AmountSpent);
	}

	public static void LogAdvertWatched(ADVERTLOCATION advertsource, AdvertResult advertresult)
	{
		string itemname = "";
		switch (advertsource)
		{
		case ADVERTLOCATION.LootCave:
			itemname = "LootCave";
			break;
		case ADVERTLOCATION.Stamina:
			itemname = "Stamina";
			break;
		}
		AnalyticsEventLog.TrackAnaylticsEvent("ADVERT_WATCH", itemname, advertresult.ToString());
	}
}
