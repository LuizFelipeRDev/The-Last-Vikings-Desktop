using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class ScareCrow : GameObject
{
	public ScareCrow()
	{
		DrawRect = new Rectangle(220, 21, 39, 20);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = -1450f;
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight - 3f;
		SetZDepth(SceneData.ZDepthOfBarrel);
	}

	public void UpdateScareCrow(float DeltaTime)
	{
	}

	public void DrawScareCrow(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
