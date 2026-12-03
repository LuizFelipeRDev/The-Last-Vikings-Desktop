using System.Collections.Generic;
using TinyNiceVikings.Annalytics.MetricsPairsPC;

namespace TinyNiceVikings.Annalytics;

internal class FreePremium
{
	internal static void SetUpFreePremium(Player playerinstance, out List<MetricsPair> metricspairs, FreePremiumLocation premiumlocation, int CountOfFrees)
	{
		metricspairs = new List<MetricsPair>();
		MetricsPair item;
		switch (premiumlocation)
		{
		case FreePremiumLocation.GACHA_AT_END_OF_BATTLE:
			item = new MetricsPair("pc_loc", "end_of_singleplayerbattle");
			metricspairs.Add(item);
			break;
		case FreePremiumLocation.LEVEL_UP_HERO:
			item = new MetricsPair("pc_loc", "level_up_hero_reward");
			metricspairs.Add(item);
			break;
		case FreePremiumLocation.DELIVERED_BY_SERVER_AS_LEADERBOARDREWARD:
			item = new MetricsPair("pc_loc", "leaderboard_reward");
			metricspairs.Add(item);
			break;
		case FreePremiumLocation.DELIVERED_BY_CUSTOMERSUPPORT:
			item = new MetricsPair("pc_loc", "customer_support");
			metricspairs.Add(item);
			break;
		default:
			item = new MetricsPair("pc_loc", "unkown_entry_point");
			metricspairs.Add(item);
			break;
		}
		item = new MetricsPair("cnt", CountOfFrees);
	}
}
