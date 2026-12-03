using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class CastleTorch : GameObject
{
	private int TorchFrame;

	private float Timer;

	private Rectangle BaseRect;

	public CastleTorch()
	{
		BaseRect = new Rectangle(959, 309, 16, 32);
		DrawRect = BaseRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = -1212f;
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight + 8f;
		vLocation.Y = -20f * SceneData.PixelScale;
		SetZDepth(SceneData.ZDepthOfFrontTrees);
	}

	public void UpdateCastleTorch(float DeltaTime)
	{
		Timer -= DeltaTime;
		if (Timer < 0f)
		{
			Timer = Game1.Rnd.Next(10, 30);
			Timer *= 0.01f;
			if (TorchFrame > 2)
			{
				TorchFrame = 0;
			}
			if (TorchFrame == 0)
			{
				DrawRect = BaseRect;
			}
			else if (TorchFrame == 0)
			{
				DrawRect = BaseRect;
			}
			else if (TorchFrame == 1)
			{
				DrawRect.X = 976;
			}
			else
			{
				DrawRect.X = 993;
			}
			TorchFrame++;
		}
	}

	public void DrawCastleTorch(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
