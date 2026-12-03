using Microsoft.Xna.Framework;

namespace TinyNiceVikings.BeachBattle.EnvironmentData;

internal class LayerPiecesData
{
	internal static Rectangle GetBattleFieldTopEdgeType(BattleFieldTopEdgeType battleFieldTopEdgeType, ref Vector2 DrawOrigin, ref TEXTUREToDrawWith texturetouse)
	{
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		switch (battleFieldTopEdgeType)
		{
		case BattleFieldTopEdgeType.Grass:
			result = new Rectangle(174, 31, 112, 11);
			DrawOrigin.Y = 4f;
			break;
		case BattleFieldTopEdgeType.YellowGrass:
			result = new Rectangle(286, 133, 128, 11);
			DrawOrigin.Y = 4f;
			break;
		case BattleFieldTopEdgeType.DullGrass:
			result = new Rectangle(724, 282, 366, 9);
			DrawOrigin.Y = 4f;
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BattleFieldTopEdgeType.PVP_Rad:
			result = new Rectangle(364, 60, 64, 9);
			DrawOrigin.Y = 4f;
			break;
		}
		return result;
	}

	internal static Rectangle GetrectForGroundType(BattleFieldGroundType battlefieldgroundtype, ref TEXTUREToDrawWith texturetouse)
	{
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		switch (battlefieldgroundtype)
		{
		case BattleFieldGroundType.MudGround:
			result = new Rectangle(289, 31, 64, 19);
			break;
		case BattleFieldGroundType.MossyGround:
			result = new Rectangle(174, 67, 64, 19);
			break;
		case BattleFieldGroundType.DullSandyGround:
			result = new Rectangle(959, 282, 64, 19);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BattleFieldGroundType.StiltsGround:
			result = new Rectangle(0, 65, 112, 19);
			result.Y++;
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BattleFieldGroundType.SandyGround:
			result = new Rectangle(340, 65, 64, 19);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BattleFieldGroundType.GrayBrickGround:
		{
			int num = Game1.Rnd.Next(0, 2);
			result = new Rectangle(959, 721, 32, 19);
			result = ((num != 0) ? new Rectangle(992, 720, 32, 19) : new Rectangle(959, 720, 32, 19));
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands3;
			break;
		}
		case BattleFieldGroundType.PVP_Raid:
			result = new Rectangle(174, 47, 64, 19);
			break;
		}
		return result;
	}

	internal static Rectangle GetRectForLayerPiece(BeachLayerOneObjecttype beachobject, ref Vector2 DrawOrigin, ref TEXTUREToDrawWith texturetouse)
	{
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		bool flag = true;
		switch (beachobject)
		{
		case BeachLayerOneObjecttype.Tree01:
			result = new Rectangle(0, 0, 80, 86);
			break;
		case BeachLayerOneObjecttype.Tree02:
			result = new Rectangle(82, 0, 91, 75);
			break;
		case BeachLayerOneObjecttype.Crates:
			result = new Rectangle(173, 0, 33, 26);
			break;
		case BeachLayerOneObjecttype.Plants:
			result = new Rectangle(207, 0, 240, 30);
			break;
		case BeachLayerOneObjecttype.Mountains:
			result = new Rectangle(129, 921, 591, 87);
			break;
		case BeachLayerOneObjecttype.RockyMountains:
			result = new Rectangle(0, 564, 256, 53);
			break;
		case BeachLayerOneObjecttype.TallGrass:
			result = new Rectangle(0, 132, 256, 13);
			break;
		case BeachLayerOneObjecttype.Ruins01:
			result = new Rectangle(0, 146, 40, 28);
			break;
		case BeachLayerOneObjecttype.Ruins02:
			result = new Rectangle(41, 146, 41, 23);
			break;
		case BeachLayerOneObjecttype.Statue:
			result = new Rectangle(48, 170, 31, 91);
			break;
		case BeachLayerOneObjecttype.Barrel:
			result = new Rectangle(240, 43, 16, 17);
			break;
		case BeachLayerOneObjecttype.BarrelwithSack:
			result = new Rectangle(257, 43, 27, 17);
			break;
		case BeachLayerOneObjecttype.Deadtree:
			result = new Rectangle(0, 175, 47, 79);
			break;
		case BeachLayerOneObjecttype.Rock01:
			result = new Rectangle(285, 57, 30, 29);
			break;
		case BeachLayerOneObjecttype.Rock02:
			result = new Rectangle(257, 132, 26, 13);
			break;
		case BeachLayerOneObjecttype.Hay01:
			result = new Rectangle(448, 4, 42, 26);
			break;
		case BeachLayerOneObjecttype.Hay02:
			result = new Rectangle(491, 0, 26, 16);
			break;
		case BeachLayerOneObjecttype.BigCowLeft:
			result = new Rectangle(552, 0, 33, 23);
			break;
		case BeachLayerOneObjecttype.BigCowRight:
			result = new Rectangle(518, 0, 33, 23);
			break;
		case BeachLayerOneObjecttype.BabyCowLeft:
			result = new Rectangle(416, 132, 16, 11);
			break;
		case BeachLayerOneObjecttype.BabyCowRight:
			result = new Rectangle(433, 132, 16, 11);
			break;
		case BeachLayerOneObjecttype.WheatGrass:
			result = new Rectangle(0, 267, 250, 21);
			break;
		case BeachLayerOneObjecttype.SkullOnStick:
		{
			int num = Game1.Rnd.Next(0, 6);
			result = new Rectangle(385, 236, 11, 22);
			result = num switch
			{
				0 => new Rectangle(385, 236, 11, 22), 
				1 => new Rectangle(397, 229, 11, 29), 
				2 => new Rectangle(409, 234, 11, 24), 
				3 => new Rectangle(421, 231, 13, 27), 
				4 => new Rectangle(435, 234, 11, 24), 
				_ => new Rectangle(447, 226, 20, 32), 
			};
			break;
		}
		case BeachLayerOneObjecttype.FernsInBackground:
			result = new Rectangle(251, 267, 250, 31);
			break;
		case BeachLayerOneObjecttype.RockyRocks:
			result = new Rectangle(129, 688, 378, 63);
			break;
		case BeachLayerOneObjecttype.SpikeyBarrier:
			result = new Rectangle(259, 297, 35, 26);
			break;
		case BeachLayerOneObjecttype.CastleGate:
			result = new Rectangle(653, 125, 41, 108);
			break;
		case BeachLayerOneObjecttype.CastleWall:
			result = new Rectangle(695, 125, 63, 108);
			break;
		case BeachLayerOneObjecttype.Plateau:
			result = new Rectangle(555, 613, 305, 84);
			flag = false;
			DrawOrigin.Y = result.Height - 10;
			break;
		case BeachLayerOneObjecttype.Catapult:
			result = new Rectangle(952, 703, 59, 49);
			break;
		case BeachLayerOneObjecttype.RuinBuilding01:
			result = new Rectangle(867, 677, 84, 75);
			break;
		case BeachLayerOneObjecttype.RuinBuilding02:
			result = new Rectangle(875, 753, 118, 87);
			break;
		case BeachLayerOneObjecttype.GiantTree:
			result = new Rectangle(711, 0, 313, 281);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.FurtherPlateau:
			result = new Rectangle(555, 613, 305, 84);
			flag = false;
			DrawOrigin.Y = result.Height - 10;
			break;
		case BeachLayerOneObjecttype.LittleHill:
			result = new Rectangle(523, 0, 187, 157);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.Orangebuilding:
			result = new Rectangle(522, 158, 188, 91);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.Boats:
			result = new Rectangle(426, 0, 96, 43);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			flag = false;
			DrawOrigin.Y = result.Height - 8;
			break;
		case BeachLayerOneObjecttype.BrokenShip:
			result = new Rectangle(793, 292, 164, 79);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.SpruceTree01:
			result = new Rectangle(752, 292, 40, 91);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.SpruceTree02:
			result = new Rectangle(711, 292, 40, 81);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.BrokenWood:
			result = new Rectangle(941, 372, 39, 26);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.BrickRuins:
			result = new Rectangle(981, 304, 43, 108);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.BrownTreesHill:
			result = new Rectangle(80, 226, 304, 40);
			break;
		case BeachLayerOneObjecttype.StrawHuts:
			result = new Rectangle(0, 85, 312, 103);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.SandHills:
			result = new Rectangle(447, 720, 340, 21);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.DesertBuilding:
			result = new Rectangle(536, 250, 174, 77);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.DesertMountain:
			result = new Rectangle(485, 601, 535, 118);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.CoconutTree01:
			result = new Rectangle(412, 44, 60, 68);
			flag = false;
			DrawOrigin.Y = result.Height - 2;
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.CoconutTree02:
			result = new Rectangle(473, 44, 49, 53);
			flag = false;
			DrawOrigin.Y = result.Height - 2;
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.Logfence:
			result = new Rectangle(894, 372, 46, 28);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.Windmill:
			result = new Rectangle(852, 438, 131, 155);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.Camel:
			result = new Rectangle(829, 372, 64, 24);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.BigPot:
			result = new Rectangle(959, 302, 21, 27);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.SmallPot:
			result = new Rectangle(963, 330, 17, 16);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.Cactus:
			result = new Rectangle(755, 384, 36, 49);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.FarCactus01:
			result = new Rectangle(804, 372, 14, 20);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.FarCactus02:
			result = new Rectangle(819, 375, 9, 17);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.CarpetRack:
			result = new Rectangle(792, 397, 100, 40);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.ChinaMountains:
			result = new Rectangle(476, 234, 305, 121);
			flag = false;
			DrawOrigin.Y = result.Height - 10;
			break;
		case BeachLayerOneObjecttype.ChinaMountainsFront:
			result = new Rectangle(549, 698, 317, 87);
			flag = false;
			DrawOrigin.Y = result.Height - 10;
			break;
		case BeachLayerOneObjecttype.Redtree01:
			result = new Rectangle(538, 328, 80, 86);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.Redtree02:
			result = new Rectangle(619, 328, 91, 75);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.YellowSpruceTree01:
			result = new Rectangle(811, 438, 40, 81);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.YellowSpruceTree02:
			result = new Rectangle(497, 328, 40, 91);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.Grapevine:
			result = new Rectangle(313, 85, 98, 31);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.BlueRoofBrickHouse:
			result = new Rectangle(788, 722, 73, 41);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.MistyTreeCliff:
			result = new Rectangle(0, 618, 464, 60);
			flag = false;
			DrawOrigin.Y = result.Height - 10;
			break;
		case BeachLayerOneObjecttype.MistyMountains:
			result = new Rectangle(510, 475, 493, 120);
			flag = false;
			DrawOrigin.Y = result.Height - 10;
			break;
		case BeachLayerOneObjecttype.PurpleFlowers:
			result = new Rectangle(910, 1016, 61, 8);
			flag = false;
			DrawOrigin.Y = result.Height + 3;
			break;
		case BeachLayerOneObjecttype.EuropeanStiltHouse:
			result = new Rectangle(648, 438, 162, 162);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.Woodenplanks:
			result = new Rectangle(713, 742, 74, 11);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.ChineseStructurewithLanterns:
			result = new Rectangle(313, 117, 184, 83);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.SmallMonsterStatue:
			result = new Rectangle(378, 0, 15, 25);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.GrassBridge:
			result = new Rectangle(579, 861, 172, 55);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.LavenderBush:
			result = new Rectangle(752, 894, 272, 24);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.YellowFlowerTree:
			result = new Rectangle(579, 917, 52, 79);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.Tent:
			result = new Rectangle(540, 696, 246, 146);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands3;
			break;
		case BeachLayerOneObjecttype.StrawYurt:
			result = new Rectangle(0, 189, 98, 57);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.WoodenHouse:
			result = new Rectangle(903, 720, 117, 76);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.TallRoofHousesOnGrass:
			result = new Rectangle(199, 669, 247, 72);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands2;
			break;
		case BeachLayerOneObjecttype.NightTallGrass:
			result = new Rectangle(566, 996, 222, 13);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands3;
			break;
		case BeachLayerOneObjecttype.HauntedHouse:
			result = new Rectangle(787, 824, 237, 92);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands3;
			break;
		case BeachLayerOneObjecttype.HauntedShrine:
			result = new Rectangle(851, 740, 173, 83);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands3;
			break;
		case BeachLayerOneObjecttype.HeavyFog:
			result = new Rectangle(605, 881, 181, 35);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands3;
			break;
		case BeachLayerOneObjecttype.SpookyTreeline:
			result = new Rectangle(512, 1010, 512, 14);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands3;
			break;
		case BeachLayerOneObjecttype.SpookyCloud:
			result = new Rectangle(635, 843, 151, 37);
			texturetouse = TEXTUREToDrawWith.Tex_VikingIslands3;
			flag = false;
			DrawOrigin.Y = result.Height + Game1.Rnd.Next(50, 190);
			break;
		case BeachLayerOneObjecttype.GhibliCloud01:
			result = new Rectangle(0, 465, 211, 98);
			flag = false;
			DrawOrigin.Y = result.Height - 10;
			break;
		case BeachLayerOneObjecttype.GhibliCloud02:
			result = new Rectangle(0, 366, 141, 97);
			flag = false;
			DrawOrigin.Y = result.Height - 10;
			break;
		case BeachLayerOneObjecttype.GhibliCloud03:
			result = new Rectangle(0, 292, 115, 73);
			flag = false;
			DrawOrigin.Y = result.Height - 10;
			break;
		case BeachLayerOneObjecttype.NightTree01:
			result = new Rectangle(142, 341, 201, 123);
			break;
		case BeachLayerOneObjecttype.NightTree02:
			result = new Rectangle(344, 341, 130, 106);
			break;
		case BeachLayerOneObjecttype.NightMountain:
			result = new Rectangle(212, 475, 297, 88);
			break;
		case BeachLayerOneObjecttype.TreasurePile01:
			result = new Rectangle(378, 70, 47, 25);
			break;
		case BeachLayerOneObjecttype.TreasurePile02:
			result = new Rectangle(426, 81, 49, 14);
			break;
		}
		if (flag)
		{
			DrawOrigin.Y = result.Height - 2;
		}
		return result;
	}
}
