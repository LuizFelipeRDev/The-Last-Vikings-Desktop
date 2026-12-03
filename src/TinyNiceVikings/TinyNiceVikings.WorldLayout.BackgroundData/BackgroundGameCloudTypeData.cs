using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.WorldLayout.BackgroundData;

internal class BackgroundGameCloudTypeData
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
				Route01 = new BackgroundTypePair[5]
				{
					new BackgroundTypePair(0, 47000f),
					new BackgroundTypePair(3, 50000f),
					new BackgroundTypePair(1, 85000f),
					new BackgroundTypePair(3, 87000f),
					new BackgroundTypePair(0, 200000f)
				};
			}
			return Route01;
		case 2:
			if (Route02 == null)
			{
				Route02 = new BackgroundTypePair[7]
				{
					new BackgroundTypePair(0, 47000f),
					new BackgroundTypePair(3, 50000f),
					new BackgroundTypePair(1, 85000f),
					new BackgroundTypePair(3, 87000f),
					new BackgroundTypePair(0, 195000f),
					new BackgroundTypePair(3, 224000f),
					new BackgroundTypePair(0, WorldLayoutData.GetTownLocation(24))
				};
			}
			return Route02;
		default:
			if (Route01 == null)
			{
				Route01 = new BackgroundTypePair[5]
				{
					new BackgroundTypePair(0, 47000f),
					new BackgroundTypePair(3, 50000f),
					new BackgroundTypePair(1, 85000f),
					new BackgroundTypePair(3, 87000f),
					new BackgroundTypePair(0, 200000f)
				};
			}
			return Route01;
		}
	}
}
