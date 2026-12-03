using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.TreeLayer;

internal class MoneyPile : GameObject
{
	public MoneyPile()
	{
		DrawRect = new Rectangle(372, 10, 135, 25);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = -5100f;
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight - 14f;
		SetZDepth(0.3f);
	}

	public void UpdateMoneyPile(float DeltaTime)
	{
	}

	public void DrawMoneyPile(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
