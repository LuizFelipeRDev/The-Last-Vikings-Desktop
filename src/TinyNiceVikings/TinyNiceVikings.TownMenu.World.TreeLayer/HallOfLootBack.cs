using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.TreeLayer;

internal class HallOfLootBack : GameObject
{
	public HallOfLootBack()
	{
		DrawRect = new Rectangle(897, 433, 124, 140);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = -1057f;
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight - 3f;
		SetZDepth(SceneData.ZDepthOfBarrel);
	}

	public void UpdateHallOfLootBack(float DeltaTime)
	{
	}

	public void DrawHallOfLootBack(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
