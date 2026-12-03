using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle.EnvironmentData;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.LandBattles.LandBattleEnvironmentData.BackLayer;

internal class LandBattleBackLayerGetter : LayerGetterBase
{
	public override void GetGapsAndTint(int Stage, int Wave, ref int GapSet, ref Vector3 Clr, ref WorldLayerBehaviourType worldlayertype)
	{
		Clr = Vector3.One;
		worldlayertype = WorldLayerBehaviourType.DistanceDraw;
	}

	public override Rectangle GetLayerItem(int _backlayertype, ref Texture2D DrawSheet, ref Vector2 DrawOrigin, ref int MinGap, ref int MaxInt, int VerticalOffsetMin, int VerticalOffsetMax)
	{
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		int num = Game1.Rnd.Next(0, 2);
		TEXTUREToDrawWith texturetouse = TEXTUREToDrawWith.Tex_VikingIslands;
		switch ((LandBattleBackLayer)_backlayertype)
		{
		case LandBattleBackLayer.BigBlueMountains:
			result = DistantMountainsData.GetDistantMountainsRectangle(DistantMountainType.BigBlueMountains, ref texturetouse);
			DrawSheet = AssetContainer.vikingIslands;
			break;
		case LandBattleBackLayer.DarkTreeSilhouette:
			result = new Rectangle(564, 831, 253, 60);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleBackLayer.Pyramids:
			DrawSheet = AssetContainer.landBattle;
			result = ((Game1.Rnd.Next(0, 2) != 0) ? new Rectangle(759, 270, 265, 128) : new Rectangle(579, 525, 171, 84));
			break;
		case LandBattleBackLayer.YellowTreesTreeline:
			result = new Rectangle(613, 510, 137, 14);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleBackLayer.PinkTintMountainLine:
			result = new Rectangle(379, 392, 125, 35);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleBackLayer.BlueSilhouetteMountain:
			result = new Rectangle(455, 256, 303, 90);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleBackLayer.BambooForestBack:
			result = new Rectangle(0, 272, 150, 190);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleBackLayer.CastleWallBack:
			result = new Rectangle(269, 273, 96, 120);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleBackLayer.Sun:
			result = new Rectangle(73, 713, 90, 86);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleBackLayer.DesertMountains:
			result = DistantMountainsData.GetDistantMountainsRectangle(DistantMountainType.DesertMountains, ref texturetouse);
			DrawSheet = AssetContainer.vikingIslands2;
			break;
		case LandBattleBackLayer.OrangeBrownMountains:
			result = DistantMountainsData.GetDistantMountainsRectangle(DistantMountainType.OrangeBrownMountains, ref texturetouse);
			DrawSheet = AssetContainer.vikingIslands2;
			break;
		case LandBattleBackLayer.FurtherPlateau:
			result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.FurtherPlateau, ref DrawOrigin, ref texturetouse);
			DrawSheet = AssetContainer.vikingIslands;
			break;
		case LandBattleBackLayer.SnowyMountains:
			result = DistantMountainsData.GetDistantMountainsRectangle(DistantMountainType.SnowyMountains, ref texturetouse);
			DrawSheet = AssetContainer.vikingIslands;
			break;
		case LandBattleBackLayer.ChinaMountains:
			result = DistantMountainsData.GetDistantMountainsRectangle(DistantMountainType.ChinaMountains, ref texturetouse);
			DrawSheet = AssetContainer.vikingIslands;
			break;
		case LandBattleBackLayer.TallThinTreesBack:
			result = new Rectangle(163, 630, 46, 169);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleBackLayer.OrangeRuinsBack:
			result = new Rectangle(0, 143, 326, 129);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleBackLayer.SmallOrangeMountains:
			result = new Rectangle(0, 67, 274, 75);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleBackLayer.BrownMountains:
			DrawSheet = AssetContainer.vikingIslands;
			result = DistantMountainsData.GetDistantMountainsRectangle(DistantMountainType.BrownMountains, ref texturetouse);
			break;
		case LandBattleBackLayer.LushPlateauBack:
			DrawSheet = AssetContainer.landBattle;
			result = new Rectangle(198, 558, 270, 55);
			break;
		case LandBattleBackLayer.HazyMountains:
			DrawSheet = AssetContainer.vikingIslands2;
			result = new Rectangle(99, 203, 359, 79);
			break;
		case LandBattleBackLayer.GhostMountainsBack:
			DrawSheet = AssetContainer.vikingIslands3;
			result = DistantMountainsData.GetDistantMountainsRectangle(DistantMountainType.NightFoggyMountains, ref texturetouse);
			break;
		case LandBattleBackLayer.GiantMoon:
			DrawSheet = AssetContainer.vikingIslands3;
			result = new Rectangle(378, 48, 149, 149);
			break;
		case LandBattleBackLayer.SunsetClouds:
			DrawSheet = AssetContainer.vikingIslands3;
			result = new Rectangle(371, 536, 172, 33);
			break;
		}
		DrawOrigin = new Vector2(result.Width, result.Height);
		SetDrawOrigingVertical(ref DrawOrigin, VerticalOffsetMin, VerticalOffsetMax);
		return result;
	}
}
