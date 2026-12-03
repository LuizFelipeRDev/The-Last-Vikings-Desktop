using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class Lumberjack : GameObject
{
	internal static int LumberjackFrame;

	private float Timer;

	private Rectangle BaseRect;

	public Lumberjack()
	{
		BaseRect = new Rectangle(260, 21, 27, 14);
		DrawRect = BaseRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		vLocation.X = 2250f;
		LumberjackFrame = 0;
		DrawRect = BaseRect;
	}

	public void UpdateLumberjack(float DeltaTime)
	{
		Timer -= DeltaTime;
		if (Timer < 0f)
		{
			Timer = Game1.Rnd.Next(5, 20);
			Timer *= 0.01f;
			if (LumberjackFrame > 3)
			{
				LumberjackFrame = 0;
			}
			if (LumberjackFrame == 0)
			{
				DrawRect = BaseRect;
			}
			else if (LumberjackFrame == 1)
			{
				DrawRect.X = 288;
			}
			else if (LumberjackFrame == 2)
			{
				DrawRect.X = 316;
			}
			else
			{
				DrawRect.X = 344;
			}
			LumberjackFrame++;
		}
	}

	public void DrawLumberjack(SpriteBatch pointspritebatch)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet, vLocation, scale, 0f);
	}
}
