using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.World.FrontTreeLayer;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class FrontTreesLeft : GameObject
{
	internal static int FrontTreesFrame;

	private float Timer;

	private Rectangle BaseRect;

	public FrontTreesLeft()
	{
		BaseRect = new Rectangle(0, 267, 201, 123);
		DrawRect = BaseRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = -450f;
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight + 6f;
		SetZDepth(SceneData.ZDepthOfFrontTrees);
		FrontTreesFrame = 0;
		DrawRect = BaseRect;
	}

	public void UpdateFrontTreesLeft(float DeltaTime)
	{
		if (FireglowAnimation.GlowFrameSwitch)
		{
			if (FireglowAnimation.FireglowFrame == 0)
			{
				DrawRect = BaseRect;
			}
			else
			{
				DrawRect.X = 202;
			}
		}
	}

	public void DrawFrontTreesLeft(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
