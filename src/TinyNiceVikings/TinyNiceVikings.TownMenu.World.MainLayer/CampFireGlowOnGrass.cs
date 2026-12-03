using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class CampFireGlowOnGrass : GameObject
{
	internal static int CampFireFrame;

	private float Timer;

	private Rectangle BaseRect;

	public CampFireGlowOnGrass()
	{
		BaseRect = new Rectangle(171, 0, 122, 4);
		DrawRect = BaseRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = 51f;
		DrawOrigin.Y = DrawRect.Height - 1;
		CampFireFrame = 0;
		DrawRect = BaseRect;
	}

	public void UpdateCampFireGlowOnGrass(float DeltaTime)
	{
		Timer -= DeltaTime;
		if (Timer < 0f)
		{
			Timer = Game1.Rnd.Next(20, 50);
			Timer *= 0.01f;
			CampFireFrame++;
			if (CampFireFrame > 1)
			{
				CampFireFrame = 0;
			}
			if (CampFireFrame == 0)
			{
				DrawRect = BaseRect;
			}
			else
			{
				DrawRect.X = 294;
			}
		}
	}

	public void DrawCampFireGlowOnGrass(SpriteBatch pointspritebatch)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet, vLocation, scale, 0f);
	}
}
