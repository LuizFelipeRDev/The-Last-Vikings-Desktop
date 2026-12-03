using Microsoft.Xna.Framework;

namespace TinyNiceVikings.BeachBattle.EnvironmentData;

internal class SkyPiecesData
{
	internal static Rectangle SetUpSky(ref Vector2 DrawOrigin, SkyType skytype)
	{
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		bool flag = true;
		switch (skytype)
		{
		case SkyType.Sky01:
			result = new Rectangle(1023, 351, 1, 512);
			flag = false;
			DrawOrigin = new Vector2(0f, 0f);
			break;
		case SkyType.Sky02:
			result = new Rectangle(1020, 351, 1, 512);
			flag = false;
			DrawOrigin = new Vector2(0f, 0f);
			break;
		case SkyType.Sky03:
			result = new Rectangle(1014, 351, 1, 512);
			flag = false;
			DrawOrigin = new Vector2(0f, 0f);
			break;
		case SkyType.Sky_NighPVPRaid:
			result = new Rectangle(1017, 351, 1, 512);
			flag = false;
			DrawOrigin = new Vector2(0f, 0f);
			break;
		}
		if (flag)
		{
			DrawOrigin.Y = result.Height;
		}
		return result;
	}
}
