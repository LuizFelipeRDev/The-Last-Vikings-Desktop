using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class BoatSkeleton : GameObject
{
	public BoatSkeleton()
	{
		DrawRect = new Rectangle(762, 261, 196, 84);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = 2000f;
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight - 20f;
		SetZDepth(SceneData.ZDepthOfBoatSkeleton);
	}

	public void UpdateBoatSkeleton(float DeltaTime)
	{
	}

	public void DrawBoatSkeleton(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
