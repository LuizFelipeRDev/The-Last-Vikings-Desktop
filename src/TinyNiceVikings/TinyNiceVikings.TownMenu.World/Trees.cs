using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World;

internal class Trees : GameObject
{
	private WorldOffsetDistanceTileDraw tiledrawer;

	public Trees(TreeType treetype)
	{
		switch (treetype)
		{
		case TreeType.normal:
			DrawRect = new Rectangle(0, 42, 512, 202);
			break;
		case TreeType.DownToGroundTreePiece:
			DrawRect = new Rectangle(0, 472, 278, 198);
			break;
		case TreeType.DownToGroundLeftTreePiece:
			DrawRect = new Rectangle(0, 763, 278, 198);
			break;
		default:
			DrawRect = new Rectangle(0, 42, 512, 202);
			break;
		}
		DrawOrigin.Y = DrawRect.Height - 32;
		scale = SceneData.PixelScale;
		vLocation.X = -256f;
		SetZDepth(SceneData.ZDepthOfDarkerTrees);
		tiledrawer = new WorldOffsetDistanceTileDraw();
		RenderMath.SetToHorizonRelativeForOffsetZoomOrigin(ref vLocation, GetZDepth());
	}

	public void UpdateTrees()
	{
	}

	public void DrawTrees(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: true);
	}
}
