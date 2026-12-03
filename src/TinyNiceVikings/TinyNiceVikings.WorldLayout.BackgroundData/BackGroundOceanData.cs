using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.WorldLayout.BackgroundData;

internal class BackGroundOceanData
{
	private static BackgroundTypePair[] Route01;

	internal static BackgroundTypePair[] GetRouteData()
	{
		if (RouteSelectionManager.currentlyselectedRoute == Route.SinglePlayerGame)
		{
			if (Route01 == null)
			{
				Route01 = new BackgroundTypePair[3]
				{
					new BackgroundTypePair(0, 58000f),
					new BackgroundTypePair(1, 90000f),
					new BackgroundTypePair(0, 205000f)
				};
			}
			return Route01;
		}
		return Route01;
	}
}
