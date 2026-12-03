using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine;

public class ScreenFade : GameObject
{
	public enum UPDATE_SCREEN_FADE_STATUS_KIND
	{
		FADE_INACTIVE,
		FADING_TO_BLACK,
		FADING_FROM_BLACK,
		FADING_TO_BLACK_COMPLETE,
		FADING_FROM_BLACK_COMPLETE
	}

	public bool fadingtoblack;

	public bool FadeActive;

	public bool FadeToBlackComplete;

	public bool FadeFromBlackComplete;

	private static Rectangle WhitePixelRect;

	private bool UseNewBlock;

	public ScreenFade(Rectangle _WhitePixelRect, bool _UseNewBlock = false)
	{
		UseNewBlock = _UseNewBlock;
		SetAlpha(AlphaTargetOnly: false, 0f, 0f, 0f);
		DrawtoRectangle = true;
		DrawRect = _WhitePixelRect;
		WhitePixelRect = _WhitePixelRect;
		SetAllColours(0f, 0f, 0f);
	}

	public bool IsFadingInOrOut()
	{
		if (fTargetAlpha == 0f)
		{
			return fAlpha != 0f;
		}
		return true;
	}

	public ScreenFade()
	{
		UseNewBlock = false;
		SetAlpha(AlphaTargetOnly: false, 0f, 0f, 0f);
		DrawtoRectangle = true;
		DrawRect = new Rectangle(1, 1, 1, 1);
		WhitePixelRect = DrawRect;
		SetAllColours(0f, 0f, 0f);
	}

	public void InstantFade(bool FadeToBlack)
	{
		if (FadeToBlack)
		{
			SetAlpha(AlphaTargetOnly: false, 0f, 1f, 1f);
		}
		else
		{
			SetAlpha(AlphaTargetOnly: false, 0f, 0f, 0f);
		}
	}

	public void BeginCustomFade(bool FadeToBlack, float FadeValue)
	{
		if (FadeToBlack)
		{
			SetAlpha(AlphaTargetOnly: true, 0.2f, fAlpha, FadeValue);
			fadingtoblack = true;
			FadeActive = true;
		}
		else
		{
			SetAlpha(AlphaTargetOnly: true, 0.4f, fAlpha, 0f);
			fadingtoblack = false;
			FadeActive = true;
		}
	}

	public void BeginFade(bool FadeToBlack)
	{
		BeginFade(FadeToBlack, 1f);
	}

	public void BeginFade(bool FadeToBlack, float SpeedMultiplier, float OverrieFadeTime = -1f)
	{
		if (FadeToBlack)
		{
			if (OverrieFadeTime > -1f)
			{
				SetAlpha(AlphaTargetOnly: true, OverrieFadeTime, 0f, 1f);
			}
			else
			{
				SetAlpha(AlphaTargetOnly: true, 0.2f * SpeedMultiplier, 0f, 1f);
			}
			fadingtoblack = true;
			FadeActive = true;
		}
		else
		{
			if (OverrieFadeTime > -1f)
			{
				SetAlpha(AlphaTargetOnly: true, OverrieFadeTime, 0f, 0f);
			}
			else
			{
				SetAlpha(AlphaTargetOnly: true, 0.4f * SpeedMultiplier, 0f, 0f);
			}
			fadingtoblack = false;
			FadeActive = true;
		}
	}

	public UPDATE_SCREEN_FADE_STATUS_KIND UpdateScreenFade(float DeltaTime)
	{
		UPDATE_SCREEN_FADE_STATUS_KIND result = UPDATE_SCREEN_FADE_STATUS_KIND.FADE_INACTIVE;
		if (FadeToBlackComplete)
		{
			FadeToBlackComplete = false;
			result = UPDATE_SCREEN_FADE_STATUS_KIND.FADING_TO_BLACK;
		}
		if (FadeFromBlackComplete)
		{
			FadeFromBlackComplete = false;
			result = UPDATE_SCREEN_FADE_STATUS_KIND.FADING_FROM_BLACK;
		}
		if (fAlpha != fTargetAlpha)
		{
			FadeActive = true;
			UpdateColours(DeltaTime);
			if (fAlpha == fTargetAlpha && !UseNewBlock)
			{
				if (fAlpha == 1f)
				{
					FadeToBlackComplete = true;
					result = UPDATE_SCREEN_FADE_STATUS_KIND.FADING_TO_BLACK_COMPLETE;
				}
				else
				{
					FadeFromBlackComplete = true;
					result = UPDATE_SCREEN_FADE_STATUS_KIND.FADING_FROM_BLACK_COMPLETE;
				}
			}
		}
		else if (FadeActive && UseNewBlock)
		{
			if (fAlpha == 1f)
			{
				FadeToBlackComplete = true;
				result = UPDATE_SCREEN_FADE_STATUS_KIND.FADING_TO_BLACK_COMPLETE;
			}
			else
			{
				FadeFromBlackComplete = true;
				result = UPDATE_SCREEN_FADE_STATUS_KIND.FADING_FROM_BLACK_COMPLETE;
			}
			FadeActive = false;
			result = UPDATE_SCREEN_FADE_STATUS_KIND.FADE_INACTIVE;
		}
		else
		{
			FadeActive = false;
			result = UPDATE_SCREEN_FADE_STATUS_KIND.FADE_INACTIVE;
		}
		return result;
	}

	public void DrawFade(SpriteBatch pointspritebatch, Texture2D spriteSheet)
	{
		if (fAlpha > 0f)
		{
			pointspritebatch.Draw(spriteSheet, Vector2.Zero, WhitePixelRect, GetColour() * fAlpha, 0f, Vector2.Zero, RenderMath.Reposition(Sengine.ReferenceScreenRes), SpriteEffects.None, 0f);
		}
	}

	public static void ForceDrawFade(SpriteBatch pointspritebatch, Texture2D spriteSheet, float AlphaValue)
	{
		ForceDrawFade(pointspritebatch, spriteSheet, AlphaValue, Vector2.Zero);
	}

	public static void ForceDrawFade(SpriteBatch pointspritebatch, Texture2D spriteSheet, float AlphaValue, Vector2 Offset)
	{
		if (AlphaValue > 0f)
		{
			pointspritebatch.Draw(spriteSheet, Vector2.Zero + Offset, WhitePixelRect, Color.Black * AlphaValue, 0f, Vector2.Zero, RenderMath.Reposition(Sengine.ReferenceScreenRes), SpriteEffects.None, 0f);
		}
	}
}
