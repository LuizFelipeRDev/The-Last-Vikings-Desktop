using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.WorldLayout.BackgroundData;

internal class BackgroundGameSkyTypeData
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
				Route01 = new BackgroundTypePair[3]
				{
					new BackgroundTypePair(0, 58000f),
					new BackgroundTypePair(1, 90000f),
					new BackgroundTypePair(0, 205000f)
				};
			}
			return Route01;
		case 2:
			if (Route02 == null)
			{
				Route02 = new BackgroundTypePair[3]
				{
					new BackgroundTypePair(0, 207000f),
					new BackgroundTypePair(5, 223000f),
					new BackgroundTypePair(0, WorldLayoutData.GetTownLocation(24))
				};
			}
			return Route02;
		default:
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
	}
}
