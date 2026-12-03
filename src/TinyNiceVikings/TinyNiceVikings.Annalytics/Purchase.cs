using System.Collections.Generic;
using TinyNiceVikings.Annalytics.MetricsPairsPC;

namespace TinyNiceVikings.Annalytics;

internal class Purchase
{
	internal static void SetIAPPurchase(Player playerinstance, out List<MetricsPair> metricspairs, string Indentifier, string RecieptID, int SalePercentSaving, PURCHASELOCATION purchaselocation)
	{
		metricspairs = new List<MetricsPair>();
		MetricsPair item = new MetricsPair("puid", Indentifier);
		metricspairs.Add(item);
		item = new MetricsPair("reci", RecieptID);
		metricspairs.Add(item);
		switch (purchaselocation)
		{
		case PURCHASELOCATION.BLACKHAND_PIER:
			item = new MetricsPair("loc", "blackhand_pier");
			metricspairs.Add(item);
			break;
		case PURCHASELOCATION.BLACKHAND_WEAPONSHOP:
			item = new MetricsPair("loc", "blackhand_weaponshop");
			metricspairs.Add(item);
			break;
		case PURCHASELOCATION.BLACKHAND_WEAPONMERGE:
			item = new MetricsPair("loc", "blackhand_weaponmerge");
			metricspairs.Add(item);
			break;
		case PURCHASELOCATION.BLACKHAND_HEROUPGRADE:
			item = new MetricsPair("loc", "blackhand_heroupgrade");
			metricspairs.Add(item);
			break;
		case PURCHASELOCATION.POTIONSHOP:
			item = new MetricsPair("loc", "potionshop");
			metricspairs.Add(item);
			break;
		default:
			item = new MetricsPair("loc", "unkown_originfor_iap");
			metricspairs.Add(item);
			break;
		}
		item = new MetricsPair("salebonus", SalePercentSaving);
		metricspairs.Add(item);
	}
}
