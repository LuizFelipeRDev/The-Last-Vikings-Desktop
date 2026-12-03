using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.EnvironmentData;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.BeachBattle.BeachEnvironment;

internal class BeachBGLayerOnePiece : GameObject
{
	private BeachLayerOneObjecttype layerobjecttype;

	private TEXTUREToDrawWith texturetouse;

	public BeachBGLayerOnePiece(TownName townname)
	{
		BeachBGLayerOneData.SetUpBeahLayerOne(out layerobjecttype, out var _, townname);
		vLocation.Y = SceneData.FloorHeight;
		RenderMath.SetToHorizonRelativeForOffsetZoomOrigin(ref vLocation, GetZDepth());
		SetUpRect();
	}

	public BeachBGLayerOnePiece(BeachLayerOneObjecttype _layerobjecttype)
	{
		layerobjecttype = _layerobjecttype;
		SetUpRect();
	}

	private void SetUpRect()
	{
		texturetouse = TEXTUREToDrawWith.Tex_VikingIslands;
		DrawRect = LayerPiecesData.GetRectForLayerPiece(layerobjecttype, ref DrawOrigin, ref texturetouse);
		scale = SceneData.PixelScale;
	}

	public void DrawLayerPiece(SpriteBatch pointspritebatch)
	{
		SetZDepth(0f);
		switch (texturetouse)
		{
		case TEXTUREToDrawWith.Tex_VikingIslands:
			WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.vikingIslands, CheckCull: true);
			break;
		case TEXTUREToDrawWith.Tex_VikingIslands3:
			WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.vikingIslands3, CheckCull: true);
			break;
		default:
			WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.vikingIslands2, CheckCull: true);
			break;
		}
	}
}
