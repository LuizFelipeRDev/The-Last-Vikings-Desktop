using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle.EnvironmentData;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.LandBattles.LandBattleEnvironmentData.Sky;

internal class LandBattleCloudGetter : LayerGetterBase
{
	public override void GetGapsAndTint(int Stage, int Wave, ref int GapSet, ref Vector3 Clr, ref WorldLayerBehaviourType worldlayertype)
	{
		Clr = Vector3.One;
		worldlayertype = WorldLayerBehaviourType.Clouds_Scrolling;
	}

	public override Rectangle GetLayerItem(int piecetype, ref Texture2D DrawSheet, ref Vector2 DrawOrigin, ref int MinGap, ref int MaxInt, int VerticalOffsetMin, int VerticalOffsetMax)
	{
		int num = Game1.Rnd.Next(0, 2);
		Rectangle result = new Rectangle(0, 0, 1000, 1000);
		TEXTUREToDrawWith texturetouse = TEXTUREToDrawWith.Tex_VikingIslands;
		switch ((LandBattleClouds)piecetype)
		{
		case LandBattleClouds.Ghibli:
			result = CloudData.GetCloudRectangle(GameCloudType.Ghibli, ref texturetouse);
			DrawSheet = AssetContainer.vikingIslands;
			break;
		case LandBattleClouds.OrangeGhibli:
			result = CloudData.GetCloudRectangle(GameCloudType.OrangeGhibli, ref texturetouse);
			DrawSheet = AssetContainer.vikingIslands;
			break;
		case LandBattleClouds.OrangeSunset:
			result = ((Game1.Rnd.Next(0, 2) != 0) ? new Rectangle(626, 615, 80, 18) : new Rectangle(599, 634, 107, 23));
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleClouds.OrangeDesert:
			result = ((Game1.Rnd.Next(0, 2) != 0) ? new Rectangle(518, 634, 80, 18) : new Rectangle(518, 610, 107, 23));
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleClouds.DarkBlue:
			result = ((Game1.Rnd.Next(0, 2) != 0) ? new Rectangle(445, 651, 80, 26) : new Rectangle(269, 394, 109, 33));
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleClouds.OrangeGiantRoundish:
			result = new Rectangle(818, 843, 206, 69);
			DrawSheet = AssetContainer.landBattle;
			break;
		case LandBattleClouds.HazyClouds:
			result = new Rectangle(223, 349, 257, 177);
			DrawSheet = AssetContainer.vikingIslands2;
			break;
		case LandBattleClouds.GhostClouds:
			result = LayerPiecesData.GetRectForLayerPiece(BeachLayerOneObjecttype.SpookyCloud, ref DrawOrigin, ref texturetouse);
			DrawSheet = AssetContainer.vikingIslands3;
			break;
		case LandBattleClouds.Stars:
			result = new Rectangle(270, 522, 100, 116);
			DrawSheet = AssetContainer.vikingIslands3;
			break;
		}
		SetDrawOrigingVertical(ref DrawOrigin, VerticalOffsetMin, VerticalOffsetMax);
		return result;
	}
}
