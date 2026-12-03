using System;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Rendering;

namespace SEngine.Text;

public class Measure_String
{
	public static string SetStringLength_ForOrientationSnappedPixelScale(float TargetMaxWidth, float BaseScale, SpriteFont spritefont)
	{
		return SetStringLength_ForOrientationSnappedPixelScale(TargetMaxWidth, BaseScale, spritefont, null);
	}

	public static string SetStringLength_ForOrientationSnappedPixelScale(float TargetMaxWidth, float BaseScale, SpringFont springFont)
	{
		return SetStringLength_ForOrientationSnappedPixelScale(TargetMaxWidth, BaseScale, null, springFont);
	}

	private static string SetStringLength_ForOrientationSnappedPixelScale(float TargetMaxWidth, float BaseScale, SpriteFont spritefont = null, SpringFont springFont = null)
	{
		float num = 0f;
		string text = "";
		float resolutionSnappedScaleToMatchRotation = OrientationMath.GetResolutionSnappedScaleToMatchRotation(BaseScale);
		if (spritefont != null)
		{
			while (num < 460f)
			{
				text += "x";
				num = spritefont.MeasureString(text).X * resolutionSnappedScaleToMatchRotation;
			}
		}
		else if (springFont != null)
		{
			while (num < 460f)
			{
				text += "x";
				num = SpringFontUtil.MeasureString(text, springFont).X * resolutionSnappedScaleToMatchRotation;
			}
		}
		return text;
	}

	public static Vector2 MeasuerstringFromBuilder(StringBuilder builder, SpriteFont GameFont, ref string TextAsString_WithStrippedCharacters)
	{
		return MeasuerstringFromBuilder(builder, ref TextAsString_WithStrippedCharacters, GameFont);
	}

	public static Vector2 MeasuerstringFromBuilder(StringBuilder builder, SpringFont SpringFontDictionary, ref string TextAsString_WithStrippedCharacters)
	{
		return MeasuerstringFromBuilder(builder, ref TextAsString_WithStrippedCharacters, null, SpringFontDictionary);
	}

	private static Vector2 MeasuerstringFromBuilder(StringBuilder builder, ref string TextAsString_WithStrippedCharacters, SpriteFont GameFont = null, SpringFont springFont = null)
	{
		TextAsString_WithStrippedCharacters = "";
		Vector2 result = Vector2.Zero;
		try
		{
			TextAsString_WithStrippedCharacters = Convert.ToString(builder);
			if (GameFont != null)
			{
				result = GameFont.MeasureString(TextAsString_WithStrippedCharacters);
			}
			else if (springFont != null)
			{
				result = SpringFontUtil.MeasureString(TextAsString_WithStrippedCharacters, springFont);
			}
			return result;
		}
		catch
		{
		}
		TextAsString_WithStrippedCharacters = "";
		if (GameFont != null)
		{
			for (int i = 0; i < builder.Length; i++)
			{
				if (GameFont.Characters.Contains(builder[i]))
				{
					TextAsString_WithStrippedCharacters += builder[i];
				}
			}
			result = GameFont.MeasureString(TextAsString_WithStrippedCharacters);
		}
		else if (springFont != null)
		{
			for (int j = 0; j < builder.Length; j++)
			{
				if (springFont.SpringFontDictionary.ContainsKey(builder[j]))
				{
					TextAsString_WithStrippedCharacters += builder[j];
				}
			}
			result = SpringFontUtil.MeasureString(TextAsString_WithStrippedCharacters, springFont);
		}
		return result;
	}
}
