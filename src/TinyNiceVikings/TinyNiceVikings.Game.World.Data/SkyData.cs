using Microsoft.Xna.Framework;
using TinyNiceVikings.BeachBattle.EnvironmentData;

namespace TinyNiceVikings.Game.World.Data;

internal class SkyData
{
	internal static Rectangle GetSkyRectangle(GameSkyType skytype, ref TEXTUREToDrawWith texturetouse)
	{
		texturetouse = TEXTUREToDrawWith.Tex_VikingIslands;
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		switch (skytype)
		{
		case GameSkyType.BlueSky:
			result = new Rectangle(1023, 351, 1, 512);
			break;
		case GameSkyType.OrangeSky:
			result = new Rectangle(1020, 351, 1, 512);
			break;
		case GameSkyType.RedSky:
			result = new Rectangle(1014, 351, 1, 512);
			break;
		case GameSkyType.BlueOrangeSky:
			result = new Rectangle(1022, 512, 1, 512);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case GameSkyType.GreenSky:
			result = new Rectangle(1, 512, 1, 512);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands3;
			break;
		case GameSkyType.DarkBlueNightSky:
			result = new Rectangle(4, 512, 1, 512);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands3;
			break;
		case GameSkyType.EV_Space:
			result = new Rectangle(1023, 512, 1, 512);
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			break;
		case GameSkyType.EV_WinterBlue:
			result = new Rectangle(1023, 0, 1, 512);
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			break;
		case GameSkyType.EV_CNYRed:
			result = new Rectangle(1020, 0, 1, 512);
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			break;
		}
		return result;
	}
}
