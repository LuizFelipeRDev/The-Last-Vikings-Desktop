using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.LandBattles.LandBattleEnvironmentData.Sky;

internal class LandBattleSkyGetter : LayerGetterBase
{
	public override void GetGapsAndTint(int Stage, int Wave, ref int GapSet, ref Vector3 Clr, ref WorldLayerBehaviourType worldlayertype)
	{
		Clr = Vector3.One;
		worldlayertype = WorldLayerBehaviourType.Sky_rearstretch;
	}

	public override Rectangle GetLayerItem(int _skytype, ref Texture2D DrawSheet, ref Vector2 DrawOrigin, ref int MinGap, ref int MaxInt, int VerticalOffsetMin, int VerticalOffsetMax)
	{
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		switch ((LandBattleSky)_skytype)
		{
		case LandBattleSky.BlueSky:
			result = new Rectangle(0, 734, 1, 258);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleSky.YellowGreenForestSky:
			result = new Rectangle(3, 734, 1, 258);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleSky.DarkForestSky:
			result = new Rectangle(6, 734, 1, 258);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleSky.OrangeSunsetSky:
			result = new Rectangle(9, 734, 1, 258);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleSky.BrightYellowDesertSky:
			result = new Rectangle(12, 734, 1, 258);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleSky.SunsetPinkTintSky:
			result = new Rectangle(15, 734, 1, 258);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleSky.GreenishLightSky:
			result = new Rectangle(18, 734, 1, 258);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleSky.GreenishDarkSky:
			result = new Rectangle(21, 734, 1, 258);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleSky.Black:
			result = new Rectangle(24, 734, 1, 258);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleSky.YellowishGreenSky:
			result = new Rectangle(27, 734, 1, 258);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleSky.BlueOrangeSky:
			result = new Rectangle(30, 734, 1, 258);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleSky.HazySky:
			result = new Rectangle(482, 349, 1, 258);
			DrawSheet = AssetContainer.vikingIslands2;
			break;
		case LandBattleSky.GhostlySky:
			result = new Rectangle(4, 747, 1, 258);
			DrawSheet = AssetContainer.vikingIslands3;
			break;
		case LandBattleSky.DarkGreyOrangeSky:
			result = new Rectangle(36, 734, 1, 258);
			DrawSheet = AssetContainer.landBattle;
			break;
		}
		SetDrawOrigingVertical(ref DrawOrigin, VerticalOffsetMin, VerticalOffsetMax);
		return result;
	}
}
