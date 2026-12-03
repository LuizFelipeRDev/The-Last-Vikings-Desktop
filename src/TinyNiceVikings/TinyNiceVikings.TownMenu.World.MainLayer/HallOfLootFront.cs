using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class HallOfLootFront : GameObject
{
	public HallOfLootFront()
	{
		DrawRect = new Rectangle(807, 434, 89, 93);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = -1100f;
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight + 8f;
		SetZDepth(SceneData.ZDepthOfFrontTrees);
	}

	public void UpdateHallOfLootFront(float DeltaTime)
	{
	}

	public void DrawHallOfLootFront(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
