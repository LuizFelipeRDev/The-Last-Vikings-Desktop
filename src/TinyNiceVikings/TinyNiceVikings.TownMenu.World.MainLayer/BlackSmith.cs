using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class BlackSmith : GameObject
{
	internal static int BlackSmithFrame;

	private float Timer;

	private Rectangle BaseRect;

	public BlackSmith()
	{
		BaseRect = new Rectangle(220, 5, 26, 15);
		DrawRect = BaseRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		vLocation.X = -1550f;
		BlackSmithFrame = 0;
		DrawRect = BaseRect;
	}

	public void UpdateBlackSmith(float DeltaTime)
	{
		Timer -= DeltaTime;
		if (Timer < 0f)
		{
			Timer = Game1.Rnd.Next(5, 20);
			Timer *= 0.01f;
			if (BlackSmithFrame > 3)
			{
				BlackSmithFrame = 0;
			}
			if (BlackSmithFrame == 0)
			{
				DrawRect = BaseRect;
			}
			else if (BlackSmithFrame == 1)
			{
				DrawRect.X = 247;
			}
			else if (BlackSmithFrame == 2)
			{
				DrawRect.X = 274;
			}
			else
			{
				DrawRect.X = 301;
			}
			BlackSmithFrame++;
		}
	}

	public void DrawBlackSmith(SpriteBatch pointspritebatch)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet, vLocation, scale, 0f);
	}
}
