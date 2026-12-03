using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.GenericUI;

internal class HackSilverSparkle : GameObject
{
	private Vector2 VScale;

	private float DeathTimer;

	private float Speed;

	private bool FadingIn;

	private float FullSpawnWith;

	public HackSilverSparkle(float ParentScale, int ParentWidth)
	{
		SetScale(ParentScale, ParentWidth);
		DrawRect = Game1.WHitePixelRect;
		DeathTimer = 0f;
		DrawOrigin.Y = 1f;
		DrawOrigin.X = 0.5f;
		SetUpNew();
		vLocation.Y -= Game1.Rnd.Next(0, 15);
		if (Game1.Rnd.Next(0, 2) == 0)
		{
			bActive = false;
			bActive = false;
			DeathTimer = Game1.Rnd.Next(100, 300);
			DeathTimer *= 0.003f;
		}
	}

	public void SetScale(float ParentScale, int ParentWidth)
	{
		scale = ParentScale;
		FullSpawnWith = ParentScale * (float)ParentWidth;
	}

	public void UpdateHackSilverSparkle(float DeltaTime)
	{
		if (!bActive)
		{
			DeathTimer -= DeltaTime;
			if (DeathTimer <= 0f)
			{
				SetUpNew();
			}
			return;
		}
		vLocation.Y -= Speed * DeltaTime;
		UpdateColours(DeltaTime);
		if (FadingIn && fAlpha == 1f)
		{
			FadingIn = false;
			float num = Game1.Rnd.Next(100, 400);
			SetAlpha(AlphaTargetOnly: false, num * 0.006f, 1f, 0f);
		}
		else if (fAlpha == 0f)
		{
			bActive = false;
			DeathTimer = Game1.Rnd.Next(100, 300);
			DeathTimer *= 0.003f;
		}
	}

	private void SetUpNew()
	{
		bActive = true;
		Speed = Game1.Rnd.Next(150, 300);
		Speed *= 0.1f;
		FadingIn = true;
		SetAlpha(AlphaTargetOnly: true, 0.1f, 0f, 1f);
		vLocation.X = (float)Game1.Rnd.Next(0, (int)FullSpawnWith) - FullSpawnWith / 2f;
		vLocation.Y = FullSpawnWith / 2f;
		VScale = new Vector2(Game1.Rnd.Next(50, 100), Game1.Rnd.Next(200, 400));
		VScale *= 0.01f;
		VScale *= scale;
	}

	public void DrawHackSilverSparkle(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (bActive)
		{
			Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, VScale);
		}
	}
}
