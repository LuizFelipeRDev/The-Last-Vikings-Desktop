using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle.EnvironmentData;

namespace TinyNiceVikings.LandBattles.LandBattleEnvironmentData.Grass;

internal class LandBattleGrasseGetter : LayerGetterBase
{
	public override void GetGapsAndTint(int Stage, int Wave, ref int GapSet, ref Vector3 Clr, ref WorldLayerBehaviourType worldlayertype)
	{
		Clr = Vector3.One;
		worldlayertype = WorldLayerBehaviourType.NoDistanceDraw;
	}

	public override Rectangle GetLayerItem(int _landtype, ref Texture2D DrawSheet, ref Vector2 DrawOrigin, ref int MinGap, ref int MaxInt, int VerticalOffsetMin, int VerticalOffsetMax)
	{
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		TEXTUREToDrawWith texturetouse = TEXTUREToDrawWith.Tex_VikingIslands;
		DrawOrigin.Y = 16f;
		int num = Game1.Rnd.Next(0, 2);
		switch ((LandBattleGrass)_landtype)
		{
		case LandBattleGrass.BushGrass:
			result = new Rectangle(515, 952, 509, 16);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleGrass.TallGrass:
			result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.TallGrass, ref DrawOrigin, ref texturetouse);
			DrawSheet = AssetContainer.vikingIslands;
			DrawOrigin.Y += 2f;
			break;
		case LandBattleGrass.DarkGreenGrass:
			result = new Rectangle(449, 964, 65, 4);
			DrawSheet = AssetContainer.landBattle;
			DrawOrigin.Y -= 12f;
			break;
		case LandBattleGrass.CastleLedge:
			result = new Rectangle(499, 914, 35, 6);
			DrawOrigin.Y -= 10f;
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleGrass.DryBrownGrass:
			result = new Rectangle(564, 658, 142, 13);
			DrawSheet = AssetContainer.landBattle;
			DrawOrigin.Y -= 3f;
			break;
		case LandBattleGrass.DesertCastleLedge:
			result = new Rectangle(470, 558, 108, 16);
			DrawSheet = AssetContainer.landBattle;
			DrawOrigin.Y -= 3f;
			break;
		case LandBattleGrass.WheatGrass:
			result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.WheatGrass, ref DrawOrigin, ref texturetouse);
			DrawSheet = AssetContainer.vikingIslands;
			DrawOrigin.Y += 2f;
			break;
		case LandBattleGrass.YellowGreenGrass:
			result = LayerPiecesData.GetBattleFieldTopEdgeType(BattleFieldTopEdgeType.YellowGrass, ref DrawOrigin, ref texturetouse);
			DrawSheet = AssetContainer.vikingIslands;
			break;
		case LandBattleGrass.TallStraightForestGrass:
			result = new Rectangle(606, 894, 124, 19);
			DrawSheet = AssetContainer.landBattle;
			DrawOrigin.Y += 3f;
			break;
		case LandBattleGrass.NormalGreenGrass:
			result = LayerPiecesData.GetBattleFieldTopEdgeType(BattleFieldTopEdgeType.Grass, ref DrawOrigin, ref texturetouse);
			DrawSheet = AssetContainer.vikingIslands;
			break;
		case LandBattleGrass.LushGreenShortOverGrowth:
			result = new Rectangle(713, 980, 75, 15);
			DrawSheet = AssetContainer.vikingIslands3;
			DrawOrigin.Y -= 9f;
			break;
		case LandBattleGrass.LushGreenLongOverGrowth:
			result = new Rectangle(739, 960, 49, 19);
			DrawSheet = AssetContainer.vikingIslands3;
			DrawOrigin.Y -= 5f;
			break;
		case LandBattleGrass.GreenWheatGrass:
			result = new Rectangle(517, 976, 128, 19);
			DrawSheet = AssetContainer.vikingIslands3;
			break;
		case LandBattleGrass.DarkTallGrass:
			result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.NightTallGrass, ref DrawOrigin, ref texturetouse);
			DrawSheet = AssetContainer.vikingIslands3;
			DrawOrigin.Y += 2f;
			break;
		case LandBattleGrass.SnowCoveredGrass:
			result = ((Game1.Rnd.Next(0, 2) != 0) ? new Rectangle(516, 919, 78, 10) : new Rectangle(516, 930, 78, 11));
			DrawSheet = AssetContainer.vikingIslands3;
			DrawOrigin.Y -= 12f;
			break;
		}
		DrawOrigin.X = result.Width;
		SetDrawOrigingVertical(ref DrawOrigin, VerticalOffsetMin, VerticalOffsetMax);
		return result;
	}
}
