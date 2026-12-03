using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class Shoreleft : GameObject
{
	internal static int ShoreleftFrame;

	private float Timer;

	private Rectangle BaseRect;

	public Shoreleft()
	{
		BaseRect = new Rectangle(0, 730, 188, 32);
		DrawRect = BaseRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight;
		vLocation.X = -5550f;
		ShoreleftFrame = 0;
		DrawRect = BaseRect;
	}

	public void UpdateShoreleft(float DeltaTime)
	{
		Timer -= DeltaTime;
		if (Timer < 0f)
		{
			Timer = Game1.Rnd.Next(30, 50);
			Timer *= 0.01f;
			if (ShoreleftFrame > 2)
			{
				ShoreleftFrame = 0;
			}
			if (ShoreleftFrame == 0)
			{
				DrawRect = BaseRect;
			}
			else if (ShoreleftFrame == 1)
			{
				DrawRect.X = 190;
			}
			else
			{
				DrawRect.X = 380;
			}
			ShoreleftFrame++;
		}
	}

	public void DrawShoreleft(SpriteBatch pointspritebatch)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet, vLocation, scale, 0f);
	}
}
