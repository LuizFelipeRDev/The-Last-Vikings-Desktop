using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine.Debug;

public class FPSCounter : GameObject
{
	private float RenderTime;

	private float LowestFrameRate;

	private float ClearLowestFrameRateTimer;

	public void UpdateFPS(float deltatime)
	{
		RenderTime += deltatime;
		ClearLowestFrameRateTimer += deltatime;
		if (ClearLowestFrameRateTimer > 10f)
		{
			ClearLowestFrameRateTimer = 0f;
			LowestFrameRate = 0f;
		}
	}

	public void DrawFPS(float DeltaTime, SpriteFont Font, SpriteBatch spritebatch)
	{
		DrawFPS(DeltaTime, Font, spritebatch, null);
	}

	public void DrawFPS(float DeltaTime, SpringFont Font, SpriteBatch spritebatch)
	{
		DrawFPS(DeltaTime, null, spritebatch, Font);
	}

	public void DrawFPS(float DeltaTime, SpriteFont Font, SpriteBatch spritebatch, SpringFont springfont)
	{
		if (Font == null && springfont == null)
		{
			return;
		}
		float num = 0.14f;
		if (springfont != null)
		{
			TextFunctions.DrawTextWithDropShadow("FPS: " + 1f / RenderTime, 3f, new Vector2(1024f, 20f), Color.HotPink, 1f, springfont, spritebatch, DrawWithDropShadow: false, RightJustified: true);
			if (DeltaTime != RenderTime)
			{
				TextFunctions.DrawTextWithDropShadow("Update: " + 1f / DeltaTime, 3f, new Vector2(1024f, 40f), Color.HotPink, 1f, springfont, spritebatch, DrawWithDropShadow: false, RightJustified: true);
			}
		}
		else
		{
			TextFunctions.DrawTextWithDropShadow("FPS: " + 1f / RenderTime, 3f, new Vector2(1024f, 20f), Color.White, 0.5f, Font, spritebatch, DrawWithDropShadow: false, RightJustified: true);
			if (DeltaTime != RenderTime)
			{
				TextFunctions.DrawTextWithDropShadow("Update: " + 1f / DeltaTime, 3f, new Vector2(1024f, 40f), Color.White, 0.5f, Font, spritebatch, DrawWithDropShadow: false, RightJustified: true);
			}
		}
		if (RenderTime > LowestFrameRate)
		{
			LowestFrameRate = RenderTime;
		}
		if (springfont != null)
		{
			TextFunctions.DrawTextWithDropShadow("Lowest: " + 1f / LowestFrameRate, 3f, new Vector2(1024f, 70f), Color.HotPink, 1f, springfont, spritebatch, DrawWithDropShadow: false, RightJustified: true);
		}
		else
		{
			TextFunctions.DrawTextWithDropShadow("Lowest: " + 1f / LowestFrameRate, 3f, new Vector2(1024f, 70f), Color.White, 0.5f, Font, spritebatch, DrawWithDropShadow: false, RightJustified: true);
		}
		RenderTime = 0f;
	}
}
