using Microsoft.Xna.Framework;
using TinyNiceVikings.BeachBattle.EnvironmentData;

namespace TinyNiceVikings.Game.World.Data;

internal class DistantMountainsData
{
	internal static Rectangle GetDistantMountainsRectangle(DistantMountainType distantmoutaintype, ref TEXTUREToDrawWith texturetouse)
	{
		Rectangle result = new Rectangle(130, 922, 590, 87);
		texturetouse = TEXTUREToDrawWith.Tex_VikingIslands;
		switch (distantmoutaintype)
		{
		case DistantMountainType.BigBlueMountains:
			result = new Rectangle(130, 922, 590, 86);
			break;
		case DistantMountainType.BrownMountains:
			result = new Rectangle(0, 564, 498, 53);
			break;
		case DistantMountainType.Plateau:
			result = new Rectangle(555, 613, 305, 84);
			break;
		case DistantMountainType.SnowyMountains:
			result = new Rectangle(475, 356, 534, 118);
			break;
		case DistantMountainType.ChinaMountains:
			result = new Rectangle(476, 234, 304, 121);
			break;
		case DistantMountainType.FoggyMountains:
			result = new Rectangle(532, 475, 481, 120);
			break;
		case DistantMountainType.DesertMountains:
			result = new Rectangle(485, 601, 535, 118);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case DistantMountainType.SharpRuins:
			result = new Rectangle(835, 964, 185, 44);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case DistantMountainType.TombstoneHills:
			result = new Rectangle(129, 742, 275, 98);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case DistantMountainType.OrangeBrownMountains:
			result = new Rectangle(129, 890, 449, 54);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case DistantMountainType.NightFoggyMountains:
			result = new Rectangle(790, 960, 235, 49);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands3;
			break;
		case DistantMountainType.RedEndMountains:
			result = new Rectangle(99, 229, 402, 54);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case DistantMountainType.EV_StarsAsMountains:
			result = new Rectangle(102, 0, 288, 221);
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			break;
		case DistantMountainType.EV_SnowCapMountain:
			result = new Rectangle(133, 827, 534, 101);
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			break;
		case DistantMountainType.EV_DustCityBack:
			result = new Rectangle(598, 766, 128, 60);
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			break;
		case DistantMountainType.EV_GoldDragon:
			result = new Rectangle(426, 420, 316, 117);
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			break;
		}
		return result;
	}
}
