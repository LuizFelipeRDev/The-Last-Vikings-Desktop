using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.WorldLayout.BackgroundData;

internal class BackgroundClosestIslandTypeData
{
	private static BackgroundTypePair[] Route01;

	private static BackgroundTypePair[] Route02;

	private static BackgroundTypePair[] Route03;

	internal static BackgroundTypePair[] GetRouteData(int Wave)
	{
		switch (Wave)
		{
		case 0:
			if (Route01 == null)
			{
				Route01 = new BackgroundTypePair[18]
				{
					new BackgroundTypePair(19, 1000f),
					new BackgroundTypePair(0, 3000f),
					new BackgroundTypePair(19, 7000f),
					new BackgroundTypePair(1, 26000f),
					new BackgroundTypePair(19, 30000f),
					new BackgroundTypePair(2, 51500f),
					new BackgroundTypePair(19, 57500f),
					new BackgroundTypePair(9, 85000f),
					new BackgroundTypePair(19, 90000f),
					new BackgroundTypePair(4, 113000f),
					new BackgroundTypePair(19, 117000f),
					new BackgroundTypePair(5, 140000f),
					new BackgroundTypePair(19, 144000f),
					new BackgroundTypePair(0, 167000f),
					new BackgroundTypePair(19, 171000f),
					new BackgroundTypePair(3, 198000f),
					new BackgroundTypePair(19, 203000f),
					new BackgroundTypePair(0, 221000f)
				};
			}
			return Route01;
		case 2:
			if (Route02 == null)
			{
				Route02 = new BackgroundTypePair[20]
				{
					new BackgroundTypePair(19, 1000f),
					new BackgroundTypePair(0, 3000f),
					new BackgroundTypePair(19, 7000f),
					new BackgroundTypePair(1, 26000f),
					new BackgroundTypePair(19, 30000f),
					new BackgroundTypePair(2, 51500f),
					new BackgroundTypePair(19, 57500f),
					new BackgroundTypePair(9, 85000f),
					new BackgroundTypePair(19, 90000f),
					new BackgroundTypePair(4, 113000f),
					new BackgroundTypePair(19, 117000f),
					new BackgroundTypePair(5, 140000f),
					new BackgroundTypePair(19, 144000f),
					new BackgroundTypePair(0, 167000f),
					new BackgroundTypePair(19, 171000f),
					new BackgroundTypePair(3, 201000f),
					new BackgroundTypePair(19, 206000f),
					new BackgroundTypePair(12, 219000f),
					new BackgroundTypePair(19, 224000f),
					new BackgroundTypePair(0, WorldLayoutData.GetTownLocation(24))
				};
			}
			return Route02;
		default:
			if (Route01 == null)
			{
				Route01 = new BackgroundTypePair[18]
				{
					new BackgroundTypePair(19, 1000f),
					new BackgroundTypePair(0, 3000f),
					new BackgroundTypePair(19, 7000f),
					new BackgroundTypePair(1, 26000f),
					new BackgroundTypePair(19, 30000f),
					new BackgroundTypePair(2, 51500f),
					new BackgroundTypePair(19, 57500f),
					new BackgroundTypePair(9, 85000f),
					new BackgroundTypePair(19, 90000f),
					new BackgroundTypePair(4, 113000f),
					new BackgroundTypePair(19, 117000f),
					new BackgroundTypePair(5, 140000f),
					new BackgroundTypePair(19, 144000f),
					new BackgroundTypePair(0, 167000f),
					new BackgroundTypePair(19, 171000f),
					new BackgroundTypePair(3, 198000f),
					new BackgroundTypePair(19, 203000f),
					new BackgroundTypePair(0, 221000f)
				};
			}
			return Route01;
		}
	}
}
