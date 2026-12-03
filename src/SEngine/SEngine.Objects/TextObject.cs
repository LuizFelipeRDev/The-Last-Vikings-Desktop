using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine.Objects;

public class TextObject : BObject
{
	public string stringToDraw = string.Empty;

	private Vector2 StringSize;

	public string StringToDraw
	{
		get
		{
			return stringToDraw;
		}
		set
		{
			stringToDraw = value;
		}
	}

	public Vector2 MeasuredStringSize => StringSize;

	public TextObject()
	{
		fAlpha = 1f;
		fTargetAlpha = 1f;
		SetAllColours(1f, 1f, 1f);
		scale = 1f;
	}

	public void SetText(string StringToDraw)
	{
		stringToDraw = StringToDraw;
	}

	public void SetText(string StringToDraw, SpringFont springFont, bool CenterJustify, bool RightJustify = false, bool ForceUpperCase = false, string StringToMeasure = "")
	{
		SetText(StringToDraw, CenterJustify, RightJustify, ForceUpperCase, StringToMeasure, null, springFont);
	}

	public void SetText(string StringToDraw, SpriteFont FontThatWillBeUsedToDraw, bool CenterJustify, bool RightJustify = false, bool ForceUpperCase = false, string StringToMeasure = "")
	{
		SetText(StringToDraw, CenterJustify, RightJustify, ForceUpperCase, StringToMeasure, FontThatWillBeUsedToDraw);
	}

	private void SetText(string StringToDraw, bool CenterJustify, bool RightJustify = false, bool ForceUpperCase = false, string StringToMeasure = "", SpriteFont FontThatWillBeUsedToDraw = null, SpringFont springFont = null)
	{
		stringToDraw = StringToDraw;
		if (ForceUpperCase)
		{
			stringToDraw = stringToDraw.ToUpper();
		}
		if (StringToMeasure == "")
		{
			StringToMeasure = stringToDraw;
		}
		if (FontThatWillBeUsedToDraw != null)
		{
			StringSize = FontThatWillBeUsedToDraw.MeasureString(StringToMeasure);
		}
		else if (springFont != null)
		{
			StringSize = SpringFontUtil.MeasureString(StringToMeasure, springFont);
		}
		if (CenterJustify)
		{
			DrawOrigin = new Vector2(StringSize.X * 0.5f, 0f);
		}
		else if (RightJustify)
		{
			DrawOrigin = new Vector2(StringSize.X, 0f);
		}
		else
		{
			DrawOrigin = Vector2.Zero;
		}
	}

	public void SetVerticalAllignment(float PercentZero_ToOne)
	{
		DrawOrigin.Y = StringSize.Y * PercentZero_ToOne;
	}

	public void DrawText(SpriteFont font, SpriteBatch spritebatch, Vector2 Offset, bool DrawWithDropShadow)
	{
		DrawText(stringToDraw, font, Offset, scale, vLocation, GetColour(), fAlpha, spritebatch, DrawWithDropShadow, drawFullShadow: true);
	}

	public void DrawText(string stringToDraw, SpriteFont BigFont, Vector2 Offset, float scale, Vector2 Location, Color clr, float Alpha, SpriteBatch spritebatch, bool DrawWithDropShadow, bool drawFullShadow)
	{
		DrawText(stringToDraw, Offset, scale, Location, clr, Alpha, spritebatch, DrawWithDropShadow, drawFullShadow, BigFont);
	}

	public void DrawText(SpringFont springFont, SpriteBatch spritebatch, Vector2 Offset, bool DrawWithDropShadow)
	{
		DrawText(stringToDraw, springFont, Offset, scale, vLocation, GetColour(), fAlpha, spritebatch, DrawWithDropShadow, drawFullShadow: true);
	}

	public void DrawText(string stringToDraw, SpringFont springFont, Vector2 Offset, float scale, Vector2 Location, Color clr, float Alpha, SpriteBatch spritebatch, bool DrawWithDropShadow, bool drawFullShadow)
	{
		DrawText(stringToDraw, Offset, scale, Location, clr, Alpha, spritebatch, DrawWithDropShadow, drawFullShadow, null, springFont);
	}

	private void DrawText(string stringToDraw, Vector2 Offset, float scale, Vector2 Location, Color clr, float Alpha, SpriteBatch spritebatch, bool DrawWithDropShadow, bool drawFullShadow, SpriteFont BigFont = null, SpringFont springFont = null)
	{
		scale = RenderMath.Rescale(scale);
		Location = RenderMath.Reposition(Location + Offset);
		if (DrawWithDropShadow)
		{
			float num = Game1.ScreenResolution.X * 0.0025f;
			if (BigFont != null)
			{
				spritebatch.DrawString(BigFont, stringToDraw, Location + new Vector2(num, num), Color.Black * Alpha, Rotation, DrawOrigin, scale, SpriteEffects.None, 0f);
			}
			else if (springFont != null)
			{
				SpringFontUtil.DrawString(spritebatch, springFont, stringToDraw, Location + new Vector2(num, num), Color.Black * Alpha, Rotation, DrawOrigin, scale, SpriteEffects.None, 0f);
			}
			if (drawFullShadow)
			{
				if (BigFont != null)
				{
					spritebatch.DrawString(BigFont, stringToDraw, Location + new Vector2(num, 0f), Color.Black * Alpha, Rotation, DrawOrigin, scale, SpriteEffects.None, 0f);
					spritebatch.DrawString(BigFont, stringToDraw, Location + new Vector2(0f, num), Color.Black * Alpha, Rotation, DrawOrigin, scale, SpriteEffects.None, 0f);
				}
				else if (springFont != null)
				{
					SpringFontUtil.DrawString(spritebatch, springFont, stringToDraw, Location + new Vector2(num, 0f), Color.Black * Alpha, Rotation, DrawOrigin, scale, SpriteEffects.None, 0f);
					SpringFontUtil.DrawString(spritebatch, springFont, stringToDraw, Location + new Vector2(0f, num), Color.Black * Alpha, Rotation, DrawOrigin, scale, SpriteEffects.None, 0f);
				}
			}
		}
		if (BigFont != null)
		{
			spritebatch.DrawString(BigFont, stringToDraw, Location, clr * Alpha, Rotation, DrawOrigin, scale, SpriteEffects.None, 0f);
		}
		else if (springFont != null)
		{
			SpringFontUtil.DrawString(spritebatch, springFont, stringToDraw, Location, clr * Alpha, Rotation, DrawOrigin, scale, SpriteEffects.None, 0f);
		}
	}
}
