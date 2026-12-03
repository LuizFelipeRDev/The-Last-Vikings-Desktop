using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.PremiumCurrency;

internal class FadingBackground : GameObject
{
	private const float MAX_ALPHA = 0.85f;

	private Vector2 scaleVec;

	public FadingBackground()
	{
		DrawRect = Game1.WHitePixelRect;
		fAlpha = 0f;
		SetAllColours(0f, 0f, 0f);
		scaleVec = new Vector2(Sengine.ReferenceScreenRes.X, Sengine.ReferenceScreenRes.Y);
	}

	public bool HasFadedOut()
	{
		return fAlpha == 0f;
	}

	public void FadeIn()
	{
		SetAlpha(AlphaTargetOnly: false, 0.15f, 0f, 0.85f);
	}

	public void FadeOut()
	{
		SetAlpha(AlphaTargetOnly: false, 0.15f, 0.85f, 0f);
	}

	public void UpdateFadingBackground(float DeltaTime)
	{
		UpdateColours(DeltaTime);
	}

	public void DrawFadingBackground(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Vector2.Zero, scaleVec);
	}
}
