using System.Collections.Generic;
using TinyNiceVikings.Annalytics.MetricsPairsPC;

namespace TinyNiceVikings.Annalytics;

internal class Spend
{
	internal static LOCATION_PREMIUMSPEND SpendWasInitiatedHere = LOCATION_PREMIUMSPEND.None;

	internal static void SpendPremium(Player playerinstance, out List<MetricsPair> metricspairs, int CountOfSpend)
	{
		metricspairs = new List<MetricsPair>();
		MetricsPair item;
		switch (SpendWasInitiatedHere)
		{
		case LOCATION_PREMIUMSPEND.BLACKHAND_SELECTEDFROM_PIER:
			item = new MetricsPair("splc", "selected_from_pier");
			metricspairs.Add(item);
			break;
		case LOCATION_PREMIUMSPEND.BLACKHAND_SELECTEDFROM_BOATSHOPFORSEAT:
			item = new MetricsPair("splc", "selected_fromboatshop_seat");
			metricspairs.Add(item);
			break;
		case LOCATION_PREMIUMSPEND.BLACKHAND_SELECTEDFROM_BOATSHOPFORBOAT:
			item = new MetricsPair("splc", "selected_fromboatshop_boat");
			metricspairs.Add(item);
			break;
		case LOCATION_PREMIUMSPEND.BLACKHAND_SELECTEDFROM_BOATWEAPONSSHOP:
			item = new MetricsPair("splc", "selected_from_weaponsshop");
			metricspairs.Add(item);
			break;
		case LOCATION_PREMIUMSPEND.BLACKHAND_SELECTEDFROM_TAVERN_NECTAR:
			item = new MetricsPair("splc", "selected_from_tavern_xpjuice");
			metricspairs.Add(item);
			break;
		default:
			item = new MetricsPair("splc", "unknown_spen_origin");
			metricspairs.Add(item);
			break;
		}
		item = new MetricsPair("cnt_pc", CountOfSpend);
		metricspairs.Add(item);
	}
}
