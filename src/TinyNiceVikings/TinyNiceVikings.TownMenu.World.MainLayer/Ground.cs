using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class Ground : GameObject
{
	private Rectangle BaseRect;

	public Ground()
	{
		BaseRect = new Rectangle(0, 245, 512, 23);
		DrawRect = BaseRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight - 2f;
		DrawRect = BaseRect;
	}

	public void UpdateGround(float DeltaTime)
	{
	}

	public void DrawGround(SpriteBatch pointspritebatch)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet, vLocation, scale, 0f);
	}
}
