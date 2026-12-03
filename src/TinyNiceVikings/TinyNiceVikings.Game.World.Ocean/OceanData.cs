using Microsoft.Xna.Framework;
using TinyNiceVikings.BeachBattle.EnvironmentData;

namespace TinyNiceVikings.Game.World.Ocean;

internal class OceanData
{
	internal static Rectangle GetRectangleForWaterSurface(int Layer_ZeroIsHorizon, OceanType oceantype, ref TEXTUREToDrawWith texturetouse)
	{
		texturetouse = TEXTUREToDrawWith.Tex_VikingIslands;
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		switch (oceantype)
		{
		case OceanType.Default_Blue:
			switch (Layer_ZeroIsHorizon)
			{
			case 0:
				result = new Rectangle(0, 681, 128, 23);
				break;
			case 1:
				result = new Rectangle(0, 705, 128, 28);
				break;
			case 2:
				result = new Rectangle(0, 735, 128, 33);
				break;
			case 3:
				result = new Rectangle(1, 769, 128, 31);
				break;
			case 4:
				result = new Rectangle(0, 801, 128, 31);
				break;
			case 5:
				result = new Rectangle(0, 833, 128, 31);
				break;
			case 6:
				result = new Rectangle(0, 865, 128, 31);
				break;
			case 7:
				result = new Rectangle(0, 897, 128, 31);
				break;
			case 8:
				result = new Rectangle(0, 929, 128, 31);
				break;
			case 9:
				result = new Rectangle(0, 961, 128, 20);
				break;
			case 10:
				result = new Rectangle(721, 925, 128, 20);
				break;
			case 11:
				result = new Rectangle(0, 982, 128, 23);
				break;
			case 12:
				result = new Rectangle(850, 922, 128, 23);
				break;
			case 13:
				result = new Rectangle(0, 1006, 128, 18);
				break;
			case 14:
				result = new Rectangle(721, 906, 128, 18);
				break;
			}
			break;
		case OceanType.Orange:
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			switch (Layer_ZeroIsHorizon)
			{
			case 0:
				result = new Rectangle(0, 616, 128, 23);
				break;
			case 1:
				result = new Rectangle(0, 640, 128, 28);
				break;
			case 2:
				result = new Rectangle(0, 670, 128, 33);
				break;
			case 3:
				result = new Rectangle(0, 704, 128, 31);
				break;
			case 4:
				result = new Rectangle(0, 736, 128, 31);
				break;
			case 5:
				result = new Rectangle(0, 768, 128, 31);
				break;
			case 6:
				result = new Rectangle(0, 800, 128, 31);
				break;
			case 7:
				result = new Rectangle(0, 832, 128, 31);
				break;
			case 8:
				result = new Rectangle(0, 864, 128, 31);
				break;
			case 9:
				result = new Rectangle(0, 896, 128, 20);
				break;
			case 10:
				result = new Rectangle(0, 917, 128, 20);
				break;
			case 11:
				result = new Rectangle(0, 938, 128, 23);
				break;
			case 12:
				result = new Rectangle(0, 962, 128, 23);
				break;
			case 13:
				result = new Rectangle(0, 986, 128, 18);
				break;
			case 14:
				result = new Rectangle(0, 1005, 128, 19);
				break;
			}
			break;
		case OceanType.EV_SpaceClouds:
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			switch (Layer_ZeroIsHorizon)
			{
			case 0:
				result = new Rectangle(102, 0, 288, 221);
				break;
			case 1:
				result = new Rectangle(899, 830, 122, 51);
				break;
			case 2:
				result = new Rectangle(378, 971, 309, 51);
				break;
			case 3:
				result = new Rectangle(899, 830, 122, 51);
				break;
			case 4:
				result = new Rectangle(378, 971, 309, 51);
				break;
			case 5:
				result = new Rectangle(686, 944, 335, 80);
				break;
			case 6:
				result = new Rectangle(390, 0, 337, 199);
				break;
			case 7:
				result = new Rectangle(686, 944, 335, 80);
				break;
			case 8:
				result = new Rectangle(834, 881, 187, 63);
				break;
			case 9:
				result = new Rectangle(378, 971, 309, 51);
				break;
			case 10:
				result = new Rectangle(899, 830, 122, 51);
				break;
			case 11:
				result = new Rectangle(378, 971, 309, 51);
				break;
			case 12:
				result = new Rectangle(899, 830, 122, 51);
				break;
			case 13:
				result = new Rectangle(378, 971, 309, 51);
				break;
			case 14:
				result = new Rectangle(390, 0, 337, 199);
				break;
			}
			break;
		case OceanType.EV_Icy:
		{
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			int num = Game1.Rnd.Next(0, 4);
			switch (Layer_ZeroIsHorizon)
			{
			case 0:
				result = num switch
				{
					0 => new Rectangle(1, 607, 256, 23), 
					1 => new Rectangle(1, 631, 256, 23), 
					2 => new Rectangle(1, 655, 256, 23), 
					_ => new Rectangle(1, 679, 256, 23), 
				};
				break;
			case 1:
				result = new Rectangle(1, 703, 128, 28);
				break;
			case 2:
				result = new Rectangle(1, 733, 128, 33);
				break;
			case 3:
				result = new Rectangle(1, 767, 128, 31);
				break;
			case 4:
				result = new Rectangle(1, 799, 128, 31);
				break;
			case 5:
				result = new Rectangle(1, 831, 128, 31);
				break;
			case 6:
				result = new Rectangle(1, 863, 128, 31);
				break;
			case 7:
				result = new Rectangle(1, 895, 128, 31);
				break;
			case 8:
				result = new Rectangle(1, 927, 128, 31);
				break;
			case 9:
				result = new Rectangle(1, 959, 128, 20);
				break;
			case 10:
				result = new Rectangle(1, 980, 128, 20);
				break;
			case 11:
				result = new Rectangle(1, 1004, 128, 23);
				break;
			case 12:
				result = new Rectangle(1, 1004, 128, 23);
				break;
			case 13:
				result = new Rectangle(1, 1004, 128, 23);
				break;
			case 14:
				result = new Rectangle(1, 1004, 128, 23);
				break;
			}
			break;
		}
		case OceanType.EV_RedBlue:
			texturetouse = TEXTUREToDrawWith.EV_Tex_EventSheet;
			switch (Layer_ZeroIsHorizon)
			{
			case 0:
				result = new Rectangle(296, 222, 128, 23);
				break;
			case 1:
				result = new Rectangle(296, 246, 128, 27);
				break;
			case 2:
				result = new Rectangle(296, 274, 128, 35);
				break;
			case 3:
				result = new Rectangle(296, 310, 128, 31);
				break;
			case 4:
				result = new Rectangle(296, 343, 128, 31);
				break;
			case 5:
				result = new Rectangle(296, 374, 128, 31);
				break;
			case 6:
				result = new Rectangle(296, 406, 128, 31);
				break;
			case 7:
				result = new Rectangle(296, 438, 128, 31);
				break;
			case 8:
				result = new Rectangle(296, 470, 128, 31);
				break;
			case 9:
				result = new Rectangle(296, 502, 128, 20);
				break;
			case 10:
				result = new Rectangle(296, 523, 128, 20);
				break;
			case 11:
				result = new Rectangle(296, 544, 128, 23);
				break;
			case 12:
				result = new Rectangle(296, 568, 128, 23);
				break;
			case 13:
				result = new Rectangle(296, 592, 128, 18);
				break;
			case 14:
				result = new Rectangle(296, 612, 128, 18);
				break;
			}
			break;
		}
		return result;
	}
}
