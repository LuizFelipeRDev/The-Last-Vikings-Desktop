using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle.EnvironmentData;

namespace TinyNiceVikings.LandBattles.LandBattleEnvironmentData.FrontLayer;

internal class LandBattleFrontLayerGetter : LayerGetterBase
{
	public override void GetGapsAndTint(int Stage, int Wave, ref int GapSet, ref Vector3 Clr, ref WorldLayerBehaviourType worldlayertype)
	{
		Clr = Vector3.One;
		worldlayertype = WorldLayerBehaviourType.NoDistanceDraw;
	}

	public override Rectangle GetLayerItem(int piecetype, ref Texture2D DrawSheet, ref Vector2 DrawOrigin, ref int MinGap, ref int MaxInt, int VerticalOffsetMin, int VerticalOffsetMax)
	{
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		int num = Game1.Rnd.Next(0, 2);
		TEXTUREToDrawWith texturetouse = TEXTUREToDrawWith.Tex_VikingIslands;
		switch ((LandBattleFrontLayer)piecetype)
		{
		case LandBattleFrontLayer.SpruceTree:
			if (Game1.Rnd.Next(0, 2) == 0)
			{
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.SpruceTree01, ref DrawOrigin, ref texturetouse);
				DrawSheet = AssetContainer.vikingIslands2;
			}
			else
			{
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.SpruceTree02, ref DrawOrigin, ref texturetouse);
				DrawSheet = AssetContainer.vikingIslands2;
			}
			break;
		case LandBattleFrontLayer.GrassField:
			result = new Rectangle(191, 986, 256, 38);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleFrontLayer.TreeHouse:
			num = Game1.Rnd.Next(0, 3);
			DrawSheet = AssetContainer.landBattle;
			result = num switch
			{
				0 => new Rectangle(219, 800, 115, 180), 
				1 => new Rectangle(106, 800, 112, 180), 
				_ => new Rectangle(335, 800, 113, 180), 
			};
			break;
		case LandBattleFrontLayer.BrightTreeTrunks:
			num = Game1.Rnd.Next(0, 2);
			DrawSheet = AssetContainer.landBattle;
			result = ((num != 0) ? new Rectangle(254, 800, 14, 180) : new Rectangle(219, 800, 17, 180));
			break;
		case LandBattleFrontLayer.DarkTallTrees:
			num = Game1.Rnd.Next(0, 3);
			DrawSheet = AssetContainer.landBattle;
			result = num switch
			{
				0 => new Rectangle(449, 783, 14, 180), 
				1 => new Rectangle(464, 783, 15, 180), 
				_ => new Rectangle(480, 783, 17, 180), 
			};
			break;
		case LandBattleFrontLayer.KnightStatue:
			DrawSheet = AssetContainer.landBattle;
			result = new Rectangle(498, 921, 11, 39);
			break;
		case LandBattleFrontLayer.DesertRocksAndDebris:
			DrawSheet = AssetContainer.landBattle;
			result = Game1.Rnd.Next(0, 9) switch
			{
				0 => new Rectangle(445, 753, 68, 29), 
				1 => new Rectangle(498, 783, 14, 5), 
				2 => new Rectangle(447, 727, 25, 25), 
				3 => new Rectangle(473, 724, 40, 28), 
				4 => new Rectangle(456, 710, 26, 13), 
				5 => new Rectangle(483, 694, 30, 29), 
				6 => new Rectangle(459, 694, 23, 15), 
				7 => new Rectangle(464, 678, 25, 15), 
				_ => new Rectangle(490, 681, 23, 12), 
			};
			break;
		case LandBattleFrontLayer.OrangeTintedLake:
			DrawSheet = AssetContainer.landBattle;
			result = new Rectangle(579, 481, 170, 16);
			break;
		case LandBattleFrontLayer.WheatField:
			DrawSheet = AssetContainer.landBattle;
			result = new Rectangle(506, 385, 158, 42);
			break;
		case LandBattleFrontLayer.CastleWithWindowFront:
			DrawSheet = AssetContainer.landBattle;
			result = new Rectangle(36, 520, 126, 191);
			break;
		case LandBattleFrontLayer.CastleWithLamps:
			DrawSheet = AssetContainer.landBattle;
			result = new Rectangle(366, 279, 87, 112);
			break;
		case LandBattleFrontLayer.GiantRottingTree:
			DrawSheet = AssetContainer.landBattle;
			result = new Rectangle(751, 481, 273, 128);
			break;
		case LandBattleFrontLayer.BambooWithShrine:
			DrawSheet = AssetContainer.landBattle;
			num = Game1.Rnd.Next(0, 5);
			result = ((num != 0 && num != 1) ? ((num != 2 && num != 3) ? new Rectangle(897, 20, 127, 83) : new Rectangle(700, 87, 89, 168)) : new Rectangle(614, 93, 85, 162));
			break;
		case LandBattleFrontLayer.BambooWithMonsterStatueAndLamp:
			DrawSheet = AssetContainer.landBattle;
			num = Game1.Rnd.Next(0, 7);
			result = ((num != 0 && num != 1) ? ((num != 2 && num != 3) ? (num switch
			{
				4 => new Rectangle(0, 594, 34, 73), 
				5 => new Rectangle(164, 537, 33, 73), 
				_ => new Rectangle(0, 520, 34, 73), 
			}) : new Rectangle(700, 87, 89, 168)) : new Rectangle(614, 93, 85, 162));
			break;
		case LandBattleFrontLayer.SpruceTreeWithWindmillAndHouse:
			DrawSheet = AssetContainer.vikingIslands2;
			num = Game1.Rnd.Next(0, 9);
			result = ((num != 0) ? ((num != 2) ? ((num != 3 && num != 4 && num != 5) ? LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.SpruceTree01, ref DrawOrigin, ref texturetouse) : LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.SpruceTree02, ref DrawOrigin, ref texturetouse)) : LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.Windmill, ref DrawOrigin, ref texturetouse)) : LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.WoodenHouse, ref DrawOrigin, ref texturetouse));
			break;
		case LandBattleFrontLayer.SandHills:
			DrawSheet = AssetContainer.vikingIslands2;
			result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.SandHills, ref DrawOrigin, ref texturetouse);
			break;
		case LandBattleFrontLayer.HeavyFog:
			DrawSheet = AssetContainer.vikingIslands3;
			result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.HeavyFog, ref DrawOrigin, ref texturetouse);
			break;
		case LandBattleFrontLayer.Statue:
			DrawSheet = AssetContainer.vikingIslands;
			result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.Statue, ref DrawOrigin, ref texturetouse);
			break;
		case LandBattleFrontLayer.CactusAndSkulls:
			DrawSheet = AssetContainer.vikingIslands;
			result = Game1.Rnd.Next(0, 6) switch
			{
				0 => new Rectangle(986, 636, 26, 40), 
				1 => new Rectangle(509, 705, 28, 46), 
				_ => LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.SkullOnStick, ref DrawOrigin, ref texturetouse), 
			};
			break;
		case LandBattleFrontLayer.TentTreeAndFence:
			num = Game1.Rnd.Next(0, 11);
			if (num == 0 || num == 1)
			{
				DrawSheet = AssetContainer.landBattle;
				result = new Rectangle(330, 239, 117, 33);
			}
			else if (num == 2 || num == 3)
			{
				DrawSheet = AssetContainer.landBattle;
				result = new Rectangle(164, 520, 54, 16);
			}
			else if (num == 4 || num == 5)
			{
				DrawSheet = AssetContainer.vikingIslands;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.Tree01, ref DrawOrigin, ref texturetouse);
			}
			else if (num == 6)
			{
				DrawSheet = AssetContainer.vikingIslands3;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.Tent, ref DrawOrigin, ref texturetouse);
			}
			else
			{
				DrawSheet = AssetContainer.vikingIslands;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.Tree02, ref DrawOrigin, ref texturetouse);
			}
			break;
		case LandBattleFrontLayer.HousesOnWater:
			DrawSheet = AssetContainer.landBattle;
			result = ((Game1.Rnd.Next(0, 3) != 0) ? new Rectangle(579, 432, 202, 40) : new Rectangle(784, 432, 239, 40));
			break;
		case LandBattleFrontLayer.BlueCastle:
			DrawSheet = AssetContainer.vikingIslands3;
			result = new Rectangle(528, 0, 496, 245);
			break;
		case LandBattleFrontLayer.RedCastle:
			DrawSheet = AssetContainer.vikingIslands3;
			result = new Rectangle(543, 246, 481, 194);
			break;
		case LandBattleFrontLayer.CastleWaterFrontAndPinkFlowerTrees:
			num = Game1.Rnd.Next(0, 10);
			if (num == 0)
			{
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(801, 579, 223, 140);
			}
			else if (num == 1 || num == 2)
			{
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(792, 800, 58, 23);
			}
			else if (num == 3 || num == 4)
			{
				DrawSheet = AssetContainer.vikingIslands2;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.YellowSpruceTree02, ref DrawOrigin, ref texturetouse);
			}
			else if (num == 5 || num == 6)
			{
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(569, 622, 84, 73);
			}
			else if (num == 7)
			{
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(445, 752, 94, 140);
			}
			else
			{
				DrawSheet = AssetContainer.vikingIslands2;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.YellowSpruceTree01, ref DrawOrigin, ref texturetouse);
			}
			break;
		case LandBattleFrontLayer.BushesAndPinkFlowerTrees:
			num = Game1.Rnd.Next(0, 5);
			if (num == 0 || num == 1)
			{
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(792, 800, 58, 23);
				break;
			}
			switch (num)
			{
			case 2:
				DrawSheet = AssetContainer.vikingIslands2;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.YellowSpruceTree02, ref DrawOrigin, ref texturetouse);
				break;
			case 3:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(569, 622, 84, 73);
				break;
			default:
				DrawSheet = AssetContainer.vikingIslands2;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.YellowSpruceTree01, ref DrawOrigin, ref texturetouse);
				break;
			}
			break;
		case LandBattleFrontLayer.RedBrickHousesAndTreesAndLavender:
			num = Game1.Rnd.Next(0, 6);
			if (num == 0)
			{
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(0, 298, 225, 122);
			}
			else if (num == 1)
			{
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(227, 298, 314, 138);
			}
			else if (num == 2 || num == 3)
			{
				DrawSheet = AssetContainer.vikingIslands;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.Tree01, ref DrawOrigin, ref texturetouse);
			}
			else
			{
				DrawSheet = AssetContainer.vikingIslands;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.Tree02, ref DrawOrigin, ref texturetouse);
			}
			break;
		case LandBattleFrontLayer.ShireHouses:
			if (Game1.Rnd.Next(0, 2) == 0)
			{
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(0, 194, 519, 103);
			}
			else
			{
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(725, 581, 76, 40);
			}
			break;
		case LandBattleFrontLayer.GiantTreeHouse:
			DrawSheet = AssetContainer.UISheetThree;
			result = new Rectangle(498, 743, 526, 281);
			break;
		case LandBattleFrontLayer.GrassHouse:
			DrawSheet = AssetContainer.vikingIslands3;
			result = new Rectangle(0, 421, 193, 70);
			break;
		case LandBattleFrontLayer.SkullsAndRocksAndDeadTree:
			num = Game1.Rnd.Next(0, 6);
			if (num == 0)
			{
				DrawSheet = AssetContainer.vikingIslands;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.Rock01, ref DrawOrigin, ref texturetouse);
			}
			else if (num == 1)
			{
				DrawSheet = AssetContainer.vikingIslands;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.Rock01, ref DrawOrigin, ref texturetouse);
			}
			else if (num == 2 || num == 3)
			{
				DrawSheet = AssetContainer.vikingIslands;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.Deadtree, ref DrawOrigin, ref texturetouse);
			}
			else
			{
				DrawSheet = AssetContainer.vikingIslands;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.SkullOnStick, ref DrawOrigin, ref texturetouse);
			}
			break;
		case LandBattleFrontLayer.CatapultAndBarriersAndCratesAndWindMill:
			num = Game1.Rnd.Next(0, 9);
			if (num == 0)
			{
				DrawSheet = AssetContainer.vikingIslands;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.Catapult, ref DrawOrigin, ref texturetouse);
			}
			else if (num == 1)
			{
				DrawSheet = AssetContainer.vikingIslands2;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.Windmill, ref DrawOrigin, ref texturetouse);
			}
			else if (num == 2 || num == 3)
			{
				DrawSheet = AssetContainer.vikingIslands;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.Crates, ref DrawOrigin, ref texturetouse);
			}
			else if (num == 4)
			{
				DrawSheet = AssetContainer.vikingIslands;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.SpikeyBarrier, ref DrawOrigin, ref texturetouse);
			}
			else
			{
				DrawSheet = AssetContainer.vikingIslands2;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.YellowSpruceTree01, ref DrawOrigin, ref texturetouse);
			}
			break;
		case LandBattleFrontLayer.RockHouses:
			switch (Game1.Rnd.Next(0, 3))
			{
			case 0:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(489, 441, 54, 92);
				result = result;
				break;
			case 1:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(544, 441, 80, 100);
				result = result;
				break;
			default:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(625, 441, 80, 108);
				result = result;
				break;
			}
			break;
		case LandBattleFrontLayer.DesertMerchandise:
			num = Game1.Rnd.Next(0, 6);
			if (num == 0)
			{
				DrawSheet = AssetContainer.vikingIslands2;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.Camel, ref DrawOrigin, ref texturetouse);
			}
			else if (num == 1)
			{
				DrawSheet = AssetContainer.vikingIslands2;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.CarpetRack, ref DrawOrigin, ref texturetouse);
			}
			else if (num == 2 || num == 3)
			{
				DrawSheet = AssetContainer.vikingIslands2;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.BigPot, ref DrawOrigin, ref texturetouse);
			}
			else
			{
				DrawSheet = AssetContainer.vikingIslands2;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.SmallPot, ref DrawOrigin, ref texturetouse);
			}
			break;
		case LandBattleFrontLayer.PinkandYellowTrees:
			num = Game1.Rnd.Next(0, 4);
			if (num == 0 || num == 1)
			{
				DrawSheet = AssetContainer.vikingIslands2;
				result = new Rectangle(619, 328, 91, 75);
				result = result;
			}
			else if (num == 2)
			{
				DrawSheet = AssetContainer.vikingIslands2;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.YellowSpruceTree01, ref DrawOrigin, ref texturetouse);
			}
			else
			{
				DrawSheet = AssetContainer.vikingIslands2;
				result = new Rectangle(538, 328, 80, 86);
				result = result;
			}
			break;
		case LandBattleFrontLayer.TreesMid:
			result = new Rectangle(386, 622, 182, 58);
			DrawSheet = AssetContainer.vikingIslands3;
			break;
		case LandBattleFrontLayer.HousesOnStilts:
			switch (Game1.Rnd.Next(0, 8))
			{
			case 0:
				DrawSheet = AssetContainer.vikingIslands2;
				result = new Rectangle(648, 438, 162, 162);
				result = result;
				break;
			case 1:
				DrawSheet = AssetContainer.vikingIslands2;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.YellowSpruceTree01, ref DrawOrigin, ref texturetouse);
				break;
			case 2:
				DrawSheet = AssetContainer.vikingIslands2;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.YellowSpruceTree02, ref DrawOrigin, ref texturetouse);
				break;
			case 3:
				DrawSheet = AssetContainer.vikingIslands2;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.SpruceTree02, ref DrawOrigin, ref texturetouse);
				break;
			default:
				DrawSheet = AssetContainer.vikingIslands2;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.SpruceTree01, ref DrawOrigin, ref texturetouse);
				break;
			}
			break;
		case LandBattleFrontLayer.BeeHivesAndBeeTrees:
			switch (Game1.Rnd.Next(0, 8))
			{
			case 0:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(314, 744, 126, 148);
				break;
			case 1:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(7, 654, 117, 120);
				break;
			case 2:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(569, 622, 84, 73);
				break;
			default:
				DrawSheet = AssetContainer.vikingIslands3;
				result = Game1.Rnd.Next(0, 5) switch
				{
					0 => new Rectangle(595, 917, 17, 24), 
					1 => new Rectangle(616, 917, 17, 24), 
					2 => new Rectangle(636, 917, 17, 24), 
					3 => new Rectangle(657, 917, 17, 24), 
					_ => new Rectangle(677, 917, 17, 24), 
				};
				break;
			}
			break;
		case LandBattleFrontLayer.HazyTrees:
			if (Game1.Rnd.Next(0, 2) == 0)
			{
				DrawSheet = AssetContainer.vikingIslands2;
				result = new Rectangle(560, 512, 86, 77);
				result = result;
			}
			else
			{
				DrawSheet = AssetContainer.vikingIslands2;
				result = new Rectangle(569, 438, 78, 73);
				result = result;
			}
			break;
		case LandBattleFrontLayer.HiraganaTreesNight:
			switch (Game1.Rnd.Next(0, 5))
			{
			case 0:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(448, 437, 37, 89);
				break;
			case 1:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(395, 437, 52, 86);
				break;
			case 2:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(360, 437, 34, 84);
				break;
			case 3:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(342, 437, 17, 51);
				break;
			default:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(314, 437, 27, 45);
				break;
			}
			break;
		case LandBattleFrontLayer.SnowTents:
			switch (Game1.Rnd.Next(0, 4))
			{
			case 0:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(248, 667, 56, 53);
				break;
			case 1:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(248, 721, 66, 52);
				break;
			case 2:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(544, 863, 60, 53);
				break;
			default:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(318, 693, 43, 50);
				break;
			}
			break;
		}
		DrawOrigin = new Vector2(result.Width, result.Height);
		SetDrawOrigingVertical(ref DrawOrigin, VerticalOffsetMin, VerticalOffsetMax);
		return result;
	}
}
