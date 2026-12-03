using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class Moon : GameObject
{
	public Moon()
	{
		DrawRect = new Rectangle(0, 0, 42, 42);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = 3000f;
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight + 65f;
		SetZDepth(SceneData.ZDepthMoon);
	}

	public void UpdateMoon(float DeltaTime)
	{
	}

	public void DrawMoon(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
