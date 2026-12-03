using Microsoft.Xna.Framework;
using TinyNiceVikings.BeachBattle.EnvironmentData;

namespace TinyNiceVikings.Game.World.Data;

internal class IslandData
{
	internal static Rectangle GetClosestIslandRectangle(ClosestIslandType worldislandtype, ref TEXTUREToDrawWith texturetouse)
	{
		texturetouse = TEXTUREToDrawWith.Tex_VikingIslands;
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		int num = Game1.Rnd.Next(0, 2);
		switch (worldislandtype)
		{
		case ClosestIslandType.GrassyHills:
			result = new Rectangle(130, 855, 442, 65);
			break;
		case ClosestIslandType.BrownCliffs:
			result = new Rectangle(129, 688, 379, 63);
			break;
		case ClosestIslandType.MossyRocks:
			num = Game1.Rnd.Next(0, 2);
			result = ((num != 1) ? new Rectangle(147, 466, 128, 24) : new Rectangle(549, 786, 325, 66));
			break;
		case ClosestIslandType.WitheringHills:
			result = new Rectangle(80, 226, 304, 40);
			break;
		case ClosestIslandType.ChinaHills:
			result = new Rectangle(549, 698, 317, 88);
			break;
		case ClosestIslandType.FoggyRocks:
			result = new Rectangle(0, 618, 511, 63);
			break;
		case ClosestIslandType.OrangeBrownCliffs:
			result = new Rectangle(129, 945, 379, 63);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case ClosestIslandType.GreenHills:
			result = new Rectangle(129, 841, 304, 40);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case ClosestIslandType.OrangeChinaHills:
			result = new Rectangle(405, 742, 317, 88);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case ClosestIslandType.DesertHills:
			result = new Rectangle(447, 720, 340, 21);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case ClosestIslandType.SharpRuinsFront:
			result = new Rectangle(723, 764, 179, 96);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case ClosestIslandType.RedEndCliffs:
			result = new Rectangle(116, 285, 379, 63);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case ClosestIslandType.NightFoggyRocks:
			result = new Rectangle(695, 917, 329, 42);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands3;
			break;
		case ClosestIslandType.EV_StarsAsClosestIsland:
			result = new Rectangle(390, 0, 337, 199);
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			break;
		case ClosestIslandType.EV_ChristmasTrees:
			result = new Rectangle(415, 936, 95, 34);
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			break;
		case ClosestIslandType.EV_Cactular:
			result = new Rectangle(133, 752, 335, 74);
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			break;
		case ClosestIslandType.EV_DustCityFront:
			result = new Rectangle(469, 772, 128, 54);
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			break;
		case ClosestIslandType.EV_SongKranGreenFarawayFlatLandscape:
			result = new Rectangle(427, 501, 128, 30);
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			break;
		case ClosestIslandType.EV_CNYCity:
			result = Game1.Rnd.Next(0, 5) switch
			{
				1 => new Rectangle(708, 603, 89, 21), 
				2 => new Rectangle(747, 794, 90, 16), 
				3 => new Rectangle(727, 811, 110, 15), 
				4 => new Rectangle(762, 776, 75, 17), 
				_ => new Rectangle(577, 742, 89, 15), 
			};
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			break;
		}
		return result;
	}
}
