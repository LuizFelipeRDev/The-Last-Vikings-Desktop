using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.WorldLayout.BackgroundData;

internal class BackgroundDistantMountainTypeData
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
				Route01 = new BackgroundTypePair[17]
				{
					new BackgroundTypePair(0, 1000f),
					new BackgroundTypePair(16, 3500f),
					new BackgroundTypePair(1, 24000f),
					new BackgroundTypePair(16, 28000f),
					new BackgroundTypePair(2, 50000f),
					new BackgroundTypePair(16, 54000f),
					new BackgroundTypePair(6, 79000f),
					new BackgroundTypePair(16, 88000f),
					new BackgroundTypePair(4, 108000f),
					new BackgroundTypePair(16, 112000f),
					new BackgroundTypePair(5, 136000f),
					new BackgroundTypePair(16, 142000f),
					new BackgroundTypePair(0, 164000f),
					new BackgroundTypePair(16, 170000f),
					new BackgroundTypePair(3, 192000f),
					new BackgroundTypePair(16, 200000f),
					new BackgroundTypePair(0, 220000f)
				};
			}
			return Route01;
		case 2:
			if (Route02 == null)
			{
				Route02 = new BackgroundTypePair[19]
				{
					new BackgroundTypePair(0, 1000f),
					new BackgroundTypePair(16, 3500f),
					new BackgroundTypePair(1, 24000f),
					new BackgroundTypePair(16, 28000f),
					new BackgroundTypePair(2, 50000f),
					new BackgroundTypePair(16, 54000f),
					new BackgroundTypePair(6, 79000f),
					new BackgroundTypePair(16, 88000f),
					new BackgroundTypePair(4, 108000f),
					new BackgroundTypePair(16, 112000f),
					new BackgroundTypePair(5, 136000f),
					new BackgroundTypePair(16, 142000f),
					new BackgroundTypePair(0, 164000f),
					new BackgroundTypePair(16, 170000f),
					new BackgroundTypePair(3, 197000f),
					new BackgroundTypePair(16, 204000f),
					new BackgroundTypePair(11, 217000f),
					new BackgroundTypePair(16, 225000f),
					new BackgroundTypePair(0, WorldLayoutData.GetTownLocation(24))
				};
			}
			return Route02;
		default:
			if (Route01 == null)
			{
				Route01 = new BackgroundTypePair[17]
				{
					new BackgroundTypePair(0, 1000f),
					new BackgroundTypePair(16, 3500f),
					new BackgroundTypePair(1, 24000f),
					new BackgroundTypePair(16, 28000f),
					new BackgroundTypePair(2, 50000f),
					new BackgroundTypePair(16, 54000f),
					new BackgroundTypePair(6, 79000f),
					new BackgroundTypePair(16, 88000f),
					new BackgroundTypePair(4, 108000f),
					new BackgroundTypePair(16, 112000f),
					new BackgroundTypePair(5, 136000f),
					new BackgroundTypePair(16, 142000f),
					new BackgroundTypePair(0, 164000f),
					new BackgroundTypePair(16, 170000f),
					new BackgroundTypePair(3, 192000f),
					new BackgroundTypePair(16, 200000f),
					new BackgroundTypePair(0, 220000f)
				};
			}
			return Route01;
		}
	}
}
