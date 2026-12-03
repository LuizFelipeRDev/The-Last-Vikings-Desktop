using Microsoft.Xna.Framework;
using TinyNiceVikings.BeachBattle.EnvironmentData;

namespace TinyNiceVikings.Game.World.Data;

internal class VillageLineData
{
	internal static Rectangle GetVillageLineRectangle(VillageLineType Villagelinetype, ref TEXTUREToDrawWith texturetouse)
	{
		texturetouse = TEXTUREToDrawWith.Tex_VikingIslands;
		Rectangle result = new Rectangle(643, 1017, 266, 7);
		switch (Villagelinetype)
		{
		case VillageLineType.GrassyLine:
			result = new Rectangle(643, 1017, 266, 7);
			break;
		case VillageLineType.YellowGrassLine:
			result = new Rectangle(643, 1009, 266, 7);
			break;
		case VillageLineType.WitheringLine:
			result = new Rectangle(722, 1001, 267, 7);
			break;
		case VillageLineType.FoggyLine:
			result = new Rectangle(722, 975, 298, 25);
			break;
		case VillageLineType.FoggyForest:
			result = new Rectangle(573, 868, 267, 37);
			break;
		case VillageLineType.OrangeDullGrassLine:
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			result = new Rectangle(642, 1017, 267, 7);
			break;
		case VillageLineType.SaturatedGreenGrassLine:
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			result = new Rectangle(129, 882, 267, 7);
			break;
		case VillageLineType.MuddyGrassLine:
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			result = new Rectangle(443, 853, 267, 7);
			break;
		case VillageLineType.SandyLine:
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			result = new Rectangle(129, 613, 267, 6);
			break;
		case VillageLineType.NightBlueTintGrassLine:
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands3;
			result = new Rectangle(223, 999, 288, 25);
			break;
		case VillageLineType.BlackSilhouetteLine:
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			result = new Rectangle(443, 846, 267, 6);
			break;
		case VillageLineType.EV_SnowWithSnowman:
		{
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			int num = Game1.Rnd.Next(0, 2);
			result = ((num != 1) ? new Rectangle(0, 577, 267, 14) : new Rectangle(0, 570, 267, 6));
			break;
		}
		case VillageLineType.EV_DustCityGround:
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			result = new Rectangle(469, 758, 128, 7);
			break;
		case VillageLineType.EV_ThaiTemples:
		{
			int num = Game1.Rnd.Next(0, 6);
			result = ((num == 1) ? new Rectangle(426, 538, 281, 86) : ((num != 2 && num != 3) ? new Rectangle(708, 554, 102, 36) : new Rectangle(811, 548, 120, 44)));
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			break;
		}
		case VillageLineType.EV_CNYRedLine:
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			result = new Rectangle(426, 625, 259, 6);
			break;
		}
		return result;
	}
}
