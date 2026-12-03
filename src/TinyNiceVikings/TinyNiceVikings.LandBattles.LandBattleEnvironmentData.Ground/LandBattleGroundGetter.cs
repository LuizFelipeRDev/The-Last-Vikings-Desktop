using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle.EnvironmentData;

namespace TinyNiceVikings.LandBattles.LandBattleEnvironmentData.Ground;

internal class LandBattleGroundGetter : LayerGetterBase
{
	public override void GetGapsAndTint(int Stage, int Wave, ref int GapSet, ref Vector3 Clr, ref WorldLayerBehaviourType worldlayertype)
	{
		Clr = Vector3.One;
		worldlayertype = WorldLayerBehaviourType.Ground_NoDistanceTiled;
	}

	public override Rectangle GetLayerItem(int _groundtype, ref Texture2D DrawSheet, ref Vector2 DrawOrigin, ref int MinGap, ref int MaxInt, int VerticalOffsetMin, int VerticalOffsetMax)
	{
		TEXTUREToDrawWith texturetouse = TEXTUREToDrawWith.Tex_VikingIslands;
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		MinGap = 0;
		MaxInt = 0;
		DrawSheet = AssetContainer.landBattle;
		switch ((LandBattleGround)_groundtype)
		{
		case LandBattleGround.LushGrassGround:
			result = new Rectangle(896, 914, 128, 37);
			DrawSheet = AssetContainer.landBattle;
			DrawOrigin.Y = 4f;
			break;
		case LandBattleGround.CliffyGround:
			result = new Rectangle(795, 914, 98, 17);
			DrawSheet = AssetContainer.landBattle;
			DrawOrigin.Y = 0f;
			break;
		case LandBattleGround.MossyForestGround:
			result = new Rectangle(794, 932, 100, 16);
			DrawSheet = AssetContainer.landBattle;
			DrawOrigin.Y = 0f;
			break;
		case LandBattleGround.DarkForestGround:
			result = new Rectangle(505, 896, 100, 16);
			DrawSheet = AssetContainer.landBattle;
			DrawOrigin.Y = 0f;
			break;
		case LandBattleGround.SandyGround:
			result = new Rectangle(89, 1001, 100, 19);
			DrawSheet = AssetContainer.landBattle;
			DrawOrigin.Y = 0f;
			break;
		case LandBattleGround.DullSandyGround:
			result = new Rectangle(89, 981, 100, 19);
			DrawSheet = AssetContainer.landBattle;
			DrawOrigin.Y = 0f;
			break;
		case LandBattleGround.DesertCastleGround:
			result = new Rectangle(498, 575, 80, 34);
			DrawSheet = AssetContainer.landBattle;
			DrawOrigin.Y = 2f;
			break;
		case LandBattleGround.CastleBrickGround:
			result = new Rectangle(140, 463, 96, 17);
			DrawSheet = AssetContainer.landBattle;
			DrawOrigin.Y = 0f;
			break;
		case LandBattleGround.RedCastleBrickGround:
			result = new Rectangle(43, 463, 96, 17);
			DrawSheet = AssetContainer.landBattle;
			DrawOrigin.Y = 0f;
			break;
		case LandBattleGround.MudGround:
			DrawSheet = AssetContainer.vikingIslands;
			result = LayerPiecesData.GetrectForGroundType(BattleFieldGroundType.MudGround, ref texturetouse);
			DrawOrigin.Y = 0f;
			break;
		case LandBattleGround.HazyGround:
			DrawSheet = AssetContainer.vikingIslands2;
			result = new Rectangle(224, 526, 256, 37);
			DrawOrigin.Y = 20f;
			break;
		case LandBattleGround.GrayBrickGround:
			DrawSheet = AssetContainer.vikingIslands3;
			result = LayerPiecesData.GetrectForGroundType(BattleFieldGroundType.GrayBrickGround, ref texturetouse);
			DrawOrigin.Y = 0f;
			break;
		case LandBattleGround.GhostSandGround:
			DrawSheet = AssetContainer.vikingIslands3;
			result = new Rectangle(173, 616, 66, 66);
			DrawOrigin.Y = 47f;
			break;
		}
		return result;
	}
}
