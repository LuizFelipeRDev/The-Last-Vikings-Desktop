using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class Sea : GameObject
{
	internal static int SeaFrame;

	private float Timer;

	private Rectangle BaseRect;

	public Sea()
	{
		BaseRect = new Rectangle(512, 245, 256, 12);
		DrawRect = BaseRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight;
		vLocation.X = 4600f;
		SeaFrame = 0;
		DrawRect = BaseRect;
	}

	public void UpdateSea(float DeltaTime)
	{
		Timer -= DeltaTime;
		if (Timer < 0f)
		{
			Timer = Game1.Rnd.Next(20, 40);
			Timer *= 0.01f;
			if (SeaFrame > 1)
			{
				SeaFrame = 0;
			}
			if (SeaFrame == 0)
			{
				DrawRect = BaseRect;
			}
			else
			{
				DrawRect.X = 768;
			}
			SeaFrame++;
		}
	}

	public void DrawSea(SpriteBatch pointspritebatch)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet, vLocation, scale, 0f);
	}
}
