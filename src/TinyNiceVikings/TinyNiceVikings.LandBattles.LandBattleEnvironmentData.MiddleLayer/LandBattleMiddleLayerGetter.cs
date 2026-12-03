using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle.EnvironmentData;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.LandBattles.LandBattleEnvironmentData.MiddleLayer;

internal class LandBattleMiddleLayerGetter : LayerGetterBase
{
	public override void GetGapsAndTint(int Stage, int Wave, ref int GapSet, ref Vector3 Clr, ref WorldLayerBehaviourType worldlayertype)
	{
		Clr = Vector3.One;
		worldlayertype = WorldLayerBehaviourType.DistanceDraw;
	}

	public override Rectangle GetLayerItem(int _middlelayertype, ref Texture2D DrawSheet, ref Vector2 DrawOrigin, ref int MinGap, ref int MaxInt, int VerticalOffsetMin, int VerticalOffsetMax)
	{
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		TEXTUREToDrawWith texturetouse = TEXTUREToDrawWith.Tex_VikingIslands;
		int num = Game1.Rnd.Next(0, 2);
		switch ((LandBattleMiddleLayer)_middlelayertype)
		{
		case LandBattleMiddleLayer.LushPlateau:
			result = new Rectangle(449, 969, 575, 55);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleMiddleLayer.GrassFieldBack:
			result = new Rectangle(536, 930, 256, 20);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleMiddleLayer.DarkScaryForest:
			result = new Rectangle(706, 690, 318, 140);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleMiddleLayer.DarkForestWithTreeHouses:
			result = new Rectangle(707, 610, 317, 79);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleMiddleLayer.CloseChinaMountains:
			DrawSheet = AssetContainer.landBattle;
			result = ((Game1.Rnd.Next(0, 2) != 0) ? new Rectangle(514, 687, 96, 143) : new Rectangle(611, 672, 94, 158));
			break;
		case LandBattleMiddleLayer.TallThinTreesWithSunRay:
			result = new Rectangle(210, 622, 234, 177);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleMiddleLayer.DesertSands:
			DrawSheet = AssetContainer.landBattle;
			result = ((Game1.Rnd.Next(0, 4) != 0) ? new Rectangle(237, 469, 340, 37) : new Rectangle(238, 507, 340, 50));
			break;
		case LandBattleMiddleLayer.OrangeTintedForestHillsWithCastle:
			DrawSheet = AssetContainer.landBattle;
			result = ((Game1.Rnd.Next(0, 4) != 0) ? new Rectangle(273, 428, 304, 40) : new Rectangle(454, 324, 304, 60));
			break;
		case LandBattleMiddleLayer.WheatFieldBack:
			result = new Rectangle(667, 399, 356, 32);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleMiddleLayer.BambooTreesMiddle:
			DrawSheet = AssetContainer.landBattle;
			result = ((Game1.Rnd.Next(0, 3) != 0) ? new Rectangle(790, 104, 95, 165) : new Rectangle(886, 105, 138, 165));
			break;
		case LandBattleMiddleLayer.NightSereneLake:
			result = new Rectangle(0, 481, 236, 38);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleMiddleLayer.CastleArchesFront:
			result = new Rectangle(153, 298, 115, 164);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleMiddleLayer.SandHills:
			DrawSheet = AssetContainer.vikingIslands2;
			result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.SandHills, ref DrawOrigin, ref texturetouse);
			break;
		case LandBattleMiddleLayer.Plateau:
			DrawSheet = AssetContainer.vikingIslands;
			result = IslandData.GetClosestIslandRectangle(ClosestIslandType.MossyRocks, ref texturetouse);
			break;
		case LandBattleMiddleLayer.WitheringHills:
			DrawSheet = AssetContainer.vikingIslands;
			result = IslandData.GetClosestIslandRectangle(ClosestIslandType.WitheringHills, ref texturetouse);
			break;
		case LandBattleMiddleLayer.OrangeBrownMountains:
			result = DistantMountainsData.GetDistantMountainsRectangle(DistantMountainType.OrangeBrownMountains, ref texturetouse);
			DrawSheet = AssetContainer.vikingIslands2;
			break;
		case LandBattleMiddleLayer.TentsOnPlateau:
			result = new Rectangle(331, 126, 282, 40);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleMiddleLayer.OrangeRuins:
			switch (Game1.Rnd.Next(0, 3))
			{
			case 0:
				DrawSheet = AssetContainer.landBattle;
				result = new Rectangle(449, 168, 165, 87);
				break;
			case 1:
				DrawSheet = AssetContainer.vikingIslands;
				result = new Rectangle(867, 677, 84, 75);
				break;
			case 2:
				DrawSheet = AssetContainer.vikingIslands;
				result = new Rectangle(875, 753, 118, 87);
				break;
			default:
				DrawSheet = AssetContainer.landBattle;
				result = new Rectangle(206, 0, 384, 58);
				break;
			}
			break;
		case LandBattleMiddleLayer.SunkenShipDebrisAndCastleAndTrees:
			num = Game1.Rnd.Next(0, 7);
			if (num == 0 || num == 1)
			{
				DrawSheet = AssetContainer.vikingIslands2;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.BrokenShip, ref DrawOrigin, ref texturetouse);
				break;
			}
			switch (num)
			{
			case 2:
				DrawSheet = AssetContainer.vikingIslands2;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.SpruceTree02, ref DrawOrigin, ref texturetouse);
				break;
			case 3:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(727, 441, 297, 131);
				break;
			default:
				DrawSheet = AssetContainer.vikingIslands2;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.SpruceTree01, ref DrawOrigin, ref texturetouse);
				break;
			}
			break;
		case LandBattleMiddleLayer.LakeWithGrassAndIsland:
			num = Game1.Rnd.Next(0, 6);
			if (num == 0 || num == 1 || num == 2)
			{
				DrawSheet = AssetContainer.vikingIslands;
				result = new Rectangle(0, 119, 256, 6);
			}
			else if (num == 3 || num == 4)
			{
				DrawSheet = AssetContainer.landBattle;
				result = new Rectangle(0, 0, 205, 13);
			}
			else
			{
				DrawSheet = AssetContainer.landBattle;
				result = new Rectangle(310, 73, 304, 46);
			}
			break;
		case LandBattleMiddleLayer.GreenShireHills:
			result = new Rectangle(374, 570, 350, 51);
			DrawSheet = AssetContainer.vikingIslands3;
			break;
		case LandBattleMiddleLayer.RockyRocks:
			result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.RockyRocks, ref DrawOrigin, ref texturetouse);
			DrawSheet = AssetContainer.vikingIslands;
			break;
		case LandBattleMiddleLayer.TilableWoodenFence:
			result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.Logfence, ref DrawOrigin, ref texturetouse);
			DrawSheet = AssetContainer.vikingIslands2;
			break;
		case LandBattleMiddleLayer.DarkBlueWhiteWallCastle:
			if (Game1.Rnd.Next(0, 2) == 0)
			{
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(223, 894, 284, 106);
			}
			else
			{
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(7, 872, 215, 152);
			}
			break;
		case LandBattleMiddleLayer.BlueWhiteCastleWithWallsAndHouses:
			switch (Game1.Rnd.Next(0, 6))
			{
			case 0:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(7, 872, 215, 152);
				break;
			case 1:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(223, 893, 283, 106);
				break;
			default:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(508, 942, 172, 33);
				break;
			}
			break;
		case LandBattleMiddleLayer.FarawayRedBrickBlueRoofHouses:
			switch (Game1.Rnd.Next(0, 3))
			{
			case 0:
				DrawSheet = AssetContainer.vikingIslands;
				result = new Rectangle(514, 115, 139, 25);
				break;
			case 1:
				DrawSheet = AssetContainer.vikingIslands;
				result = new Rectangle(468, 133, 46, 20);
				break;
			default:
				DrawSheet = AssetContainer.vikingIslands;
				result = new Rectangle(461, 155, 56, 19);
				break;
			}
			break;
		case LandBattleMiddleLayer.GroupOfTrees:
			DrawSheet = AssetContainer.vikingIslands3;
			result = new Rectangle(7, 775, 307, 95);
			break;
		case LandBattleMiddleLayer.GrassyHills:
			DrawSheet = AssetContainer.vikingIslands;
			result = IslandData.GetClosestIslandRectangle(ClosestIslandType.GrassyHills, ref texturetouse);
			break;
		case LandBattleMiddleLayer.LushPlateauWithTrees:
			DrawSheet = AssetContainer.vikingIslands2;
			result = new Rectangle(129, 620, 292, 48);
			break;
		case LandBattleMiddleLayer.HazyTreesBack:
			DrawSheet = AssetContainer.vikingIslands2;
			result = Game1.Rnd.Next(0, 3) switch
			{
				0 => new Rectangle(495, 440, 63, 57), 
				1 => new Rectangle(492, 500, 56, 55), 
				_ => new Rectangle(811, 520, 33, 51), 
			};
			break;
		case LandBattleMiddleLayer.GhostTown:
			switch (Game1.Rnd.Next(0, 3))
			{
			case 0:
				DrawSheet = AssetContainer.vikingIslands3;
				result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.HauntedShrine, ref DrawOrigin, ref texturetouse);
				break;
			case 1:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(855, 793, 16, 30);
				break;
			default:
				DrawSheet = AssetContainer.vikingIslands3;
				result = new Rectangle(875, 793, 22, 30);
				break;
			}
			break;
		case LandBattleMiddleLayer.GhostMountainsBack:
			DrawSheet = AssetContainer.vikingIslands3;
			result = DistantMountainsData.GetDistantMountainsRectangle(DistantMountainType.NightFoggyMountains, ref texturetouse);
			break;
		case LandBattleMiddleLayer.SnowTrees:
			DrawSheet = AssetContainer.vikingIslands3;
			result = new Rectangle(7, 615, 116, 38);
			break;
		case LandBattleMiddleLayer.SunsetCloudsFront:
			DrawSheet = AssetContainer.vikingIslands3;
			result = new Rectangle(7, 492, 262, 120);
			break;
		}
		DrawOrigin = new Vector2(result.Width, result.Height);
		SetDrawOrigingVertical(ref DrawOrigin, VerticalOffsetMin, VerticalOffsetMax);
		return result;
	}
}
