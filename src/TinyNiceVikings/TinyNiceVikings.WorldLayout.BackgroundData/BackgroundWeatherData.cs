using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.WorldLayout.BackgroundData;

internal class BackgroundWeatherData
{
	internal static BackgroundTypePair[] RoutePair01;

	internal static BackgroundTypePair[] RoutePair02;

	internal static BackgroundTypePair[] RoutePair03;

	internal static BackgroundTypePair[] GetRouteData(int Wave)
	{
		if (Wave % 2 == 0)
		{
			if (RoutePair01 == null)
			{
				RoutePair01 = new BackgroundTypePair[1]
				{
					new BackgroundTypePair(0, 205000f)
				};
			}
			return RoutePair01;
		}
		if (RoutePair02 == null)
		{
			RoutePair02 = new BackgroundTypePair[5]
			{
				new BackgroundTypePair(0, WorldLayoutData.GetTownLocation(2)),
				new BackgroundTypePair(1, WorldLayoutData.GetTownLocation(3)),
				new BackgroundTypePair(0, WorldLayoutData.GetTownLocation(14)),
				new BackgroundTypePair(1, WorldLayoutData.GetTownLocation(15)),
				new BackgroundTypePair(0, WorldLayoutData.GetTownLocation(20))
			};
		}
		return RoutePair02;
	}
}
