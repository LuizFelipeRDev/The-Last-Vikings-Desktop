using System.Collections.Generic;
using TinyNiceVikings.Annalytics.MetricsPairsPC;

namespace TinyNiceVikings.Annalytics;

internal class SPLevelEnd
{
	internal static void SetSinglePlayerLevelEnd(Player playerinstance, out List<MetricsPair> metricspairs, int StartingPoint, int EndingPoint, bool PlayerDied)
	{
		metricspairs = new List<MetricsPair>();
		MetricsPair item = new MetricsPair("lvl_sp", StartingPoint);
		metricspairs.Add(item);
		item = new MetricsPair("lvl_sp", EndingPoint);
		metricspairs.Add(item);
		item = new MetricsPair("lvl_sp", PlayerDied);
		metricspairs.Add(item);
	}
}
