using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.TreeLayer;

internal class Barrel : GameObject
{
	public Barrel()
	{
		DrawRect = new Rectangle(186, 5, 33, 34);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = 3900f;
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight - 3f;
		SetZDepth(SceneData.ZDepthOfBarrel);
	}

	public void UpdateBarrel(float DeltaTime)
	{
	}

	public void DrawBarrel(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
