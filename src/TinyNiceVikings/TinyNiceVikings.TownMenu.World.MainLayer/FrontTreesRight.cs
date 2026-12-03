using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.World.FrontTreeLayer;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class FrontTreesRight : GameObject
{
	internal static int FrontTreesFrame;

	private float Timer;

	private Rectangle BaseRect;

	public FrontTreesRight()
	{
		BaseRect = new Rectangle(404, 267, 130, 106);
		DrawRect = BaseRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = 450f;
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight + 6f;
		SetZDepth(SceneData.ZDepthOfFrontTrees);
		FrontTreesFrame = 0;
		DrawRect = BaseRect;
	}

	public void UpdateFrontTreesRight(float DeltaTime)
	{
		if (FireglowAnimation.GlowFrameSwitch)
		{
			if (FireglowAnimation.FireglowFrame == 0)
			{
				DrawRect = BaseRect;
			}
			else
			{
				DrawRect.X = 535;
			}
		}
	}

	public void DrawFrontTreesRight(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
