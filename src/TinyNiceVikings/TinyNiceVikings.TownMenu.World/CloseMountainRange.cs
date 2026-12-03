using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World;

internal class CloseMountainRange : GameObject
{
	private WorldOffsetDistanceTileDraw tiledrawer;

	public CloseMountainRange(MountainRangeType rangetype)
	{
		switch (rangetype)
		{
		case MountainRangeType.normal:
			DrawRect = new Rectangle(512, 0, 512, 244);
			break;
		case MountainRangeType.DownToWaterMountainPiece:
			DrawRect = new Rectangle(279, 472, 408, 244);
			break;
		case MountainRangeType.DownToWaterLeftMountainPiece:
			DrawRect = new Rectangle(279, 763, 410, 244);
			break;
		default:
			DrawRect = new Rectangle(512, 0, 512, 244);
			break;
		}
		DrawOrigin.Y = DrawRect.Height - 5;
		scale = SceneData.PixelScale;
		vLocation.X = -256f;
		vLocation.Y = 220f;
		SetZDepth(SceneData.ZDepthOfMountains);
		tiledrawer = new WorldOffsetDistanceTileDraw();
		RenderMath.SetToHorizonRelativeForOffsetZoomOrigin(ref vLocation, GetZDepth());
	}

	public void UpdateCloseMountains()
	{
	}

	public void DrawCloseMountains(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: true);
	}
}
