using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.WorldLayout.BackgroundData;

internal class BackgroundVillageLineTypeType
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
				Route01 = new BackgroundTypePair[10]
				{
					new BackgroundTypePair(0, 1500f),
					new BackgroundTypePair(1, 5500f),
					new BackgroundTypePair(2, 30000f),
					new BackgroundTypePair(1, 56000f),
					new BackgroundTypePair(9, 87500f),
					new BackgroundTypePair(4, 118000f),
					new BackgroundTypePair(5, 141000f),
					new BackgroundTypePair(1, 170000f),
					new BackgroundTypePair(3, 201000f),
					new BackgroundTypePair(1, 228000f)
				};
			}
			return Route01;
		case 2:
			if (Route02 == null)
			{
				Route02 = new BackgroundTypePair[11]
				{
					new BackgroundTypePair(0, 1500f),
					new BackgroundTypePair(1, 5500f),
					new BackgroundTypePair(2, 30000f),
					new BackgroundTypePair(1, 56000f),
					new BackgroundTypePair(9, 87500f),
					new BackgroundTypePair(4, 118000f),
					new BackgroundTypePair(5, 141000f),
					new BackgroundTypePair(1, 170000f),
					new BackgroundTypePair(3, 205000f),
					new BackgroundTypePair(10, 221000f),
					new BackgroundTypePair(1, WorldLayoutData.GetTownLocation(24))
				};
			}
			return Route02;
		default:
			if (Route01 == null)
			{
				Route01 = new BackgroundTypePair[10]
				{
					new BackgroundTypePair(0, 1500f),
					new BackgroundTypePair(1, 5500f),
					new BackgroundTypePair(2, 30000f),
					new BackgroundTypePair(1, 56000f),
					new BackgroundTypePair(9, 87500f),
					new BackgroundTypePair(4, 118000f),
					new BackgroundTypePair(5, 141000f),
					new BackgroundTypePair(1, 170000f),
					new BackgroundTypePair(3, 201000f),
					new BackgroundTypePair(1, 228000f)
				};
			}
			return Route01;
		}
	}
}
