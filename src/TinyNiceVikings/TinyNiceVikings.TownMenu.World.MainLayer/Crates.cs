using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class Crates : GameObject
{
	public Crates()
	{
		DrawRect = new Rectangle(152, 15, 33, 26);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = 4000f;
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight + 8f;
		SetZDepth(SceneData.ZDepthOfFrontTrees);
	}

	public void UpdateCrates(float DeltaTime)
	{
	}

	public void DrawCrates(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
