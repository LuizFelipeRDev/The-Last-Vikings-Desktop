using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.Swipe;

internal class SwipeHand : GameObject
{
	public static float ShowDelay = 0.25f;

	private LerpHandler_Float oAlphaLerper = new LerpHandler_Float();

	private float fDelayElapsed = 0f;

	public SwipeHand()
	{
		DrawRect = SwipeData.GetRectange(SwipeData.SPRITE.HAND);
		DrawOrigin = new Vector2(5f, 0f);
		scale = 5f;
	}

	public void SetLocation(float X, float Y)
	{
		vLocation.X = X;
		vLocation.Y = Y;
	}

	public void Show()
	{
		oAlphaLerper.SetLerp(SetStartingSize: false, 0f, 1f, 1f);
		fDelayElapsed = ShowDelay;
	}

	public void Hide()
	{
		oAlphaLerper.SetLerp(SetStartingSize: false, 1f, 0f, 1f);
		fDelayElapsed = 0f;
	}

	public void UpdateHand(float DeltaTime)
	{
		fDelayElapsed -= DeltaTime;
		if (fDelayElapsed <= 0f)
		{
			oAlphaLerper.UpdateLerpHandler(DeltaTime);
		}
		fAlpha = (fTargetAlpha = oAlphaLerper.Value);
	}

	public void DrawHand(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, SwipeData.GetTexture(SwipeData.SPRITE.HAND));
	}
}
