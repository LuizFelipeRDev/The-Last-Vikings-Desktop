using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Font;
using TinyNiceVikings.PremiumCurrency.Layout;

namespace TinyNiceVikings.GenericUI;

internal class UITextButton : UIButton
{
	protected GameObject buttonFrame;

	private string title = "";

	private bool textExceedsFrameWidth = false;

	private float fontSize;

	private int centerLocalWidth;

	private Rectangle[] buttonRects;

	private float titleSizeMod;

	public Color textColor;

	public void SetScale(float _scale)
	{
		scale = _scale;
		fontSize = 2f * scale * titleSizeMod;
		buttonFrame.scale = scale;
	}

	public UITextButton(string _title, float _titleSizeMod = 1f)
	{
		titleSizeMod = _titleSizeMod;
		title = _title;
		fontSize = 2f * scale * titleSizeMod;
		Vector2 vector = SpringFontUtil.MeasureString(title, CommonData.FrameTextFont);
		buttonFrame = new GameObject();
		buttonFrame.DrawRect = new Rectangle(271, 24, 45, 18);
		buttonFrame.SetDrawOriginToCentre();
		buttonFrame.scale = scale;
		float num = vector.X * fontSize;
		if (num > (float)buttonFrame.DrawRect.Width * scale - 10f)
		{
			textExceedsFrameWidth = true;
			buttonRects = new Rectangle[3]
			{
				new Rectangle(271, 24, 3, 18),
				new Rectangle(274, 24, 1, 18),
				new Rectangle(313, 24, 3, 18)
			};
			DrawRect = buttonFrame.DrawRect;
			centerLocalWidth = (int)(num / scale + 0.5f) + 2;
			DrawRect.Width = buttonRects[0].Width + buttonRects[2].Width + buttonRects[1].Width * centerLocalWidth;
		}
		else
		{
			DrawRect = buttonFrame.DrawRect;
		}
		SetToRed(toRed: false);
	}

	public void SetText(string text)
	{
		title = text;
	}

	public void SetToRed(bool toRed = true)
	{
		if (toRed)
		{
			buttonFrame.SetAllColours(1f, 0.25f, 0.25f);
			textColor = CommonData.FrameTextRedColor;
		}
		else
		{
			buttonFrame.SetAllColours(1f, 1f, 1f);
			textColor = CommonData.FrameTextOrangeColor;
		}
	}

	public void SetToGreyedOut()
	{
		bActive = false;
	}

	public void SetToGreen(bool toGreen = true)
	{
		if (toGreen)
		{
			textColor = CommonData.FrameTextGreenColor;
		}
		else
		{
			textColor = CommonData.FrameTextOrangeColor;
		}
	}

	private void DrawFrame(SpriteBatch pointspritebatch, Vector2 offset)
	{
		if (textExceedsFrameWidth)
		{
			buttonFrame.DrawOrigin = new Vector2(0f, 0f);
			buttonFrame.vLocation.X = vLocation.X + offset.X - (float)DrawRect.Width * 0.5f * scale * Sengine.UltraWideSreenDownardsMultiplier;
			buttonFrame.vLocation.Y = vLocation.Y + offset.Y - (float)DrawRect.Height * 0.5f * scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
			buttonFrame.vLocation.X += 1f * scale;
			buttonFrame.DrawRect = buttonRects[0];
			buttonFrame.Draw(pointspritebatch, AssetContainer.UISheet, Vector2.Zero, new Vector2(buttonFrame.scale, buttonFrame.scale * Sengine.UltraWideSreenDownardsMultiplier * Sengine.ScreenRatioUpwardsMultiplier.Y));
			buttonFrame.vLocation.X += (float)buttonRects[0].Width * scale;
			buttonFrame.DrawRect = buttonRects[1];
			buttonFrame.Draw(pointspritebatch, AssetContainer.UISheet, Vector2.Zero, new Vector2((float)centerLocalWidth * scale * Sengine.UltraWideSreenDownardsMultiplier, buttonFrame.scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier));
			buttonFrame.vLocation.X += (float)centerLocalWidth * scale * Sengine.UltraWideSreenDownardsMultiplier;
			buttonFrame.DrawRect = buttonRects[2];
			buttonFrame.Draw(pointspritebatch, AssetContainer.UISheet, Vector2.Zero, new Vector2(buttonFrame.scale, buttonFrame.scale * Sengine.UltraWideSreenDownardsMultiplier * Sengine.ScreenRatioUpwardsMultiplier.Y));
		}
		else
		{
			buttonFrame.vLocation = vLocation + offset;
			buttonFrame.Draw(pointspritebatch, AssetContainer.UISheet, Vector2.Zero, new Vector2(buttonFrame.scale, buttonFrame.scale * Sengine.UltraWideSreenDownardsMultiplier * Sengine.ScreenRatioUpwardsMultiplier.Y));
		}
	}

	public override void DrawButton(SpriteBatch pointspritebatch, Vector2 offset, float alpha = 1f)
	{
		if (!bActive)
		{
			alpha = 0.25f;
		}
		buttonFrame.fAlpha = alpha;
		DrawFrame(pointspritebatch, offset);
		TextFunctions.DrawJustifiedText(title, fontSize * Sengine.UltraWideSreenDownardsMultiplier * FontHolder.PixelFontScaleMod, offset + vLocation + new Vector2(0f, 3f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier), textColor, alpha, CommonData.FrameTextFont, pointspritebatch);
	}
}
