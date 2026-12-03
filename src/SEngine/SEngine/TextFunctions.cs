using System;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine;

public class TextFunctions
{
	public static Color ShadowColour = Color.Black;

	public static float GetStringPercentageReScaledToSpecificLength(string stringtodraw, string TargetLengthString, SpringFont springFont, bool clampTo1)
	{
		return GetStringPercentageReScaledToSpecificLength(stringtodraw, TargetLengthString, clampTo1, null, springFont);
	}

	public static float GetStringPercentageReScaledToSpecificLength(string stringtodraw, string TargetLengthString, SpriteFont ThisFont, bool clampTo1)
	{
		return GetStringPercentageReScaledToSpecificLength(stringtodraw, TargetLengthString, clampTo1, ThisFont);
	}

	private static float GetStringPercentageReScaledToSpecificLength(string stringtodraw, string TargetLengthString, bool clampTo1, SpriteFont ThisFont = null, SpringFont springFont = null)
	{
		Vector2 vector = Vector2.Zero;
		Vector2 vector2 = Vector2.Zero;
		if (ThisFont != null)
		{
			vector = ThisFont.MeasureString(stringtodraw);
			vector2 = ThisFont.MeasureString(TargetLengthString);
		}
		else if (springFont != null)
		{
			vector = SpringFontUtil.MeasureString(stringtodraw, springFont);
			vector2 = SpringFontUtil.MeasureString(TargetLengthString, springFont);
		}
		float num = vector2.X / vector.X;
		if (clampTo1)
		{
			num = MathHelper.Min(1f, num);
		}
		return num;
	}

	public static float GetStringPercentageReScaledToSpecificLength(string stringtodraw, float TargetLength, float NormalScale, SpringFont springFont, bool AllowUpscale = false, float MinClamp = 1f)
	{
		return GetStringPercentageReScaledToLength(stringtodraw, TargetLength, NormalScale, null, springFont, AllowUpscale, MinClamp);
	}

	public static float GetStringPercentageReScaledToSpecificLength(string stringtodraw, float TargetLength, float NormalScale, SpriteFont ThisFont, bool AllowUpscale = false, float MinClamp = 1f)
	{
		return GetStringPercentageReScaledToLength(stringtodraw, TargetLength, NormalScale, ThisFont, null, AllowUpscale, MinClamp);
	}

	private static float GetStringPercentageReScaledToLength(string stringtodraw, float TargetLength, float NormalScale, SpriteFont ThisFont = null, SpringFont springFont = null, bool AllowUpscale = false, float MinClamp = 1f)
	{
		Vector2 vector = Vector2.Zero;
		Vector2 zero = Vector2.Zero;
		if (ThisFont != null)
		{
			vector = ThisFont.MeasureString(stringtodraw) * NormalScale;
		}
		else if (springFont != null)
		{
			vector = SpringFontUtil.MeasureString(stringtodraw, springFont) * NormalScale;
		}
		float num = TargetLength / vector.X;
		if (!AllowUpscale && num > 1f)
		{
			num = 1f;
		}
		if (num * NormalScale < MinClamp)
		{
			return MinClamp / NormalScale;
		}
		return num;
	}

	public static bool IsNullOrWhiteSpace(string Text)
	{
		return string.IsNullOrWhiteSpace(Text);
	}

	public static string GetTimeRemainingStatusString(TimeSpan TimeNow, TimeSpan TimeAtEnd)
	{
		TimeAtEnd = TimeAtEnd.Subtract(TimeNow);
		int num = (int)Math.Ceiling((float)TimeAtEnd.Seconds + (float)TimeAtEnd.Milliseconds / 1000f);
		string text = TimeAtEnd.Days * 24 + TimeAtEnd.Hours + "h:";
		text = text + TimeAtEnd.Minutes + "m:";
		return text + num + "s";
	}

	public static string TrimString(float MaxLength, string StringToTrim, SpriteFont font, bool IfTrimRemoveOneExtraCharacterSoYouCanAddADashOrSomethingOutsideOfThisFunction, out bool WasTrimmed)
	{
		return TrimString(MaxLength, StringToTrim, IfTrimRemoveOneExtraCharacterSoYouCanAddADashOrSomethingOutsideOfThisFunction, out WasTrimmed, font);
	}

	public static string TrimString(float MaxLength, string StringToTrim, SpringFont springFont, bool IfTrimRemoveOneExtraCharacterSoYouCanAddADashOrSomethingOutsideOfThisFunction, out bool WasTrimmed)
	{
		return TrimString(MaxLength, StringToTrim, IfTrimRemoveOneExtraCharacterSoYouCanAddADashOrSomethingOutsideOfThisFunction, out WasTrimmed, null, springFont);
	}

	private static string TrimString(float MaxLength, string StringToTrim, bool IfTrimRemoveOneExtraCharacterSoYouCanAddADashOrSomethingOutsideOfThisFunction, out bool WasTrimmed, SpriteFont font = null, SpringFont springFont = null)
	{
		string result = StringToTrim;
		StringBuilder stringBuilder = new StringBuilder();
		float num = 0f;
		int num2 = 0;
		bool flag = false;
		WasTrimmed = false;
		while (num < MaxLength)
		{
			if (num2 < StringToTrim.Length)
			{
				stringBuilder.Append(StringToTrim[num2]);
				num2++;
				if (font != null)
				{
					num = font.MeasureString(stringBuilder.ToString()).X;
				}
				else if (springFont != null)
				{
					num = SpringFontUtil.MeasureString(stringBuilder.ToString(), springFont).X;
				}
				if (num >= MaxLength)
				{
					flag = true;
				}
			}
			else
			{
				num = MaxLength + 1f;
			}
		}
		if (flag)
		{
			if (IfTrimRemoveOneExtraCharacterSoYouCanAddADashOrSomethingOutsideOfThisFunction)
			{
				stringBuilder.Remove(stringBuilder.Length - 2, 2);
			}
			else
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			WasTrimmed = true;
			result = stringBuilder.ToString();
		}
		return result;
	}

	public static void DrawVerticalCentredTextWithDropShadow(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpriteFont ThisFont, SpriteBatch spritebatch, bool DrawWithDropShadow, bool RightJustified)
	{
		DrawVerticalCentredTextWithDropShadow(stringToDraw, scale, Location, clr, Alpha, spritebatch, DrawWithDropShadow, RightJustified, ThisFont);
	}

	public static void DrawVerticalCentredTextWithDropShadow(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpringFont springFont, SpriteBatch spritebatch, bool DrawWithDropShadow, bool RightJustified)
	{
		DrawVerticalCentredTextWithDropShadow(stringToDraw, scale, Location, clr, Alpha, spritebatch, DrawWithDropShadow, RightJustified, null, springFont);
	}

	private static void DrawVerticalCentredTextWithDropShadow(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpriteBatch spritebatch, bool DrawWithDropShadow, bool RightJustified, SpriteFont ThisFont = null, SpringFont springFont = null)
	{
		Vector2 zero = Vector2.Zero;
		if (ThisFont != null)
		{
			zero = ThisFont.MeasureString(stringToDraw) * scale;
			DrawTextWithDropShadow(stringToDraw, scale, new Vector2(Location.X, Location.Y -= zero.Y * 0.42f), clr, Alpha, ThisFont, spritebatch, DrawWithDropShadow, RightJustified);
		}
		else if (springFont != null)
		{
			zero = SpringFontUtil.MeasureString(stringToDraw, springFont) * scale;
			DrawTextWithDropShadow(stringToDraw, scale, new Vector2(Location.X, Location.Y -= zero.Y * 0.42f), clr, Alpha, springFont, spritebatch, DrawWithDropShadow, RightJustified);
		}
	}

	public static void DrawTextWithDropShadow(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpriteFont ThisFont, SpriteBatch spritebatch, bool DrawWithDropShadow, bool RightJustified)
	{
		DrawTextWithDropShadow(stringToDraw, scale, Location, clr, Alpha, ThisFont, spritebatch, DrawWithDropShadow, RightJustified, ConvertToUpper: true, 1f, 0);
	}

	public static void DrawTextWithDropShadow(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpriteFont ThisFont, SpriteBatch spritebatch, bool ConvertToUppr)
	{
		DrawTextWithDropShadow(stringToDraw, scale, Location, clr, Alpha, ThisFont, spritebatch, DrawWithDropShadow: false, RightJustified: false, ConvertToUppr, 1f, 0);
	}

	public static void DrawTextWithDropShadow(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpriteFont ThisFont, SpriteBatch spritebatch, bool DrawWithDropShadow, bool RightJustified, bool ConvertToUpper, float DropShadowAlpha, int VerticalHandle_Top_Middle_Bottom)
	{
		DrawTextWithDropShadow(stringToDraw, scale, Location, clr, Alpha, ThisFont, spritebatch, DrawWithDropShadow, RightJustified, ConvertToUpper, 1f, VerticalHandle_Top_Middle_Bottom, RepositionAndRescale: true);
	}

	public static void DrawTextWithDropShadow(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpriteFont ThisFont, SpriteBatch spritebatch, bool DrawWithDropShadow, bool RightJustified, bool ConvertToUpper, float DropShadowAlpha, int VerticalHandle_Top_Middle_Bottom, bool RepositionAndRescale)
	{
		DrawTextWithDropShadow(stringToDraw, scale, Location, clr, Alpha, ThisFont, spritebatch, DrawWithDropShadow, RightJustified, ConvertToUpper, DropShadowAlpha, VerticalHandle_Top_Middle_Bottom, RepositionAndRescale, DrawFullShadow: false);
	}

	public static void DrawTextWithDropShadow(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpriteFont ThisFont, SpriteBatch spritebatch, bool DrawWithDropShadow, bool RightJustified, bool ConvertToUpper, float DropShadowAlpha, int VerticalHandle_Top_Middle_Bottom, bool RepositionAndRescale, bool DrawFullShadow)
	{
		DrawTextWithDropShadow(stringToDraw, scale, Location, clr, Alpha, spritebatch, DrawWithDropShadow, RightJustified, ConvertToUpper, DropShadowAlpha, VerticalHandle_Top_Middle_Bottom, RepositionAndRescale, DrawFullShadow, ThisFont);
	}

	public static void DrawTextWithDropShadow(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpringFont springFont, SpriteBatch spritebatch, bool ConvertToUppr)
	{
		DrawTextWithDropShadow(stringToDraw, scale, Location, clr, Alpha, springFont, spritebatch, DrawWithDropShadow: false, RightJustified: false, ConvertToUppr, 1f, 0);
	}

	public static void DrawTextWithDropShadow(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpringFont springFont, SpriteBatch spritebatch, bool DrawWithDropShadow, bool RightJustified)
	{
		DrawTextWithDropShadow(stringToDraw, scale, Location, clr, Alpha, springFont, spritebatch, DrawWithDropShadow, RightJustified, ConvertToUpper: true, 1f, 0);
	}

	public static void DrawTextWithDropShadow(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpringFont springFont, SpriteBatch spritebatch, bool DrawWithDropShadow, bool RightJustified, bool ConvertToUpper, float DropShadowAlpha, int VerticalHandle_Top_Middle_Bottom)
	{
		DrawTextWithDropShadow(stringToDraw, scale, Location, clr, Alpha, springFont, spritebatch, DrawWithDropShadow, RightJustified, ConvertToUpper, 1f, VerticalHandle_Top_Middle_Bottom, RepositionAndRescale: true);
	}

	public static void DrawTextWithDropShadow(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpringFont springFont, SpriteBatch spritebatch, bool DrawWithDropShadow, bool RightJustified, bool ConvertToUpper, float DropShadowAlpha, int VerticalHandle_Top_Middle_Bottom, bool RepositionAndRescale)
	{
		DrawTextWithDropShadow(stringToDraw, scale, Location, clr, Alpha, springFont, spritebatch, DrawWithDropShadow, RightJustified, ConvertToUpper, DropShadowAlpha, VerticalHandle_Top_Middle_Bottom, RepositionAndRescale, DrawFullShadow: false);
	}

	public static void DrawTextWithDropShadow(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpringFont springFont, SpriteBatch spritebatch, bool DrawWithDropShadow, bool RightJustified, bool ConvertToUpper, float DropShadowAlpha, int VerticalHandle_Top_Middle_Bottom, bool RepositionAndRescale, bool DrawFullShadow)
	{
		DrawTextWithDropShadow(stringToDraw, scale, Location, clr, Alpha, spritebatch, DrawWithDropShadow, RightJustified, ConvertToUpper, DropShadowAlpha, VerticalHandle_Top_Middle_Bottom, RepositionAndRescale, DrawFullShadow, null, springFont);
	}

	private static void DrawTextWithDropShadow(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpriteBatch spritebatch, bool DrawWithDropShadow, bool RightJustified, bool ConvertToUpper, float DropShadowAlpha, int VerticalHandle_Top_Middle_Bottom, bool RepositionAndRescale, bool DrawFullShadow, SpriteFont ThisFont = null, SpringFont springFont = null)
	{
		if (string.IsNullOrEmpty(stringToDraw))
		{
			return;
		}
		Vector2 zero = Vector2.Zero;
		if (RepositionAndRescale)
		{
			scale = RenderMath.Rescale(scale);
			Location = RenderMath.Reposition(Location + zero);
		}
		if (ConvertToUpper)
		{
			stringToDraw = stringToDraw.ToUpper();
		}
		zero = Vector2.Zero;
		if (VerticalHandle_Top_Middle_Bottom == 0)
		{
			zero.Y = 0f;
			if (RightJustified)
			{
				Vector2 vector = Vector2.Zero;
				if (ThisFont != null)
				{
					vector = ThisFont.MeasureString(stringToDraw);
				}
				else if (springFont != null)
				{
					vector = SpringFontUtil.MeasureString(stringToDraw, springFont);
				}
				zero.X = vector.X;
			}
		}
		else
		{
			switch (VerticalHandle_Top_Middle_Bottom)
			{
			case 1:
				zero.Y = 0.5f;
				break;
			case 2:
				zero.Y = 1f;
				break;
			}
			Vector2 vector2 = Vector2.Zero;
			if (ThisFont != null)
			{
				vector2 = ThisFont.MeasureString(stringToDraw);
			}
			else if (springFont != null)
			{
				vector2 = SpringFontUtil.MeasureString(stringToDraw, springFont);
			}
			zero.Y *= vector2.Y;
			if (RightJustified)
			{
				zero.X = vector2.X;
			}
		}
		if (ThisFont != null)
		{
			if (DrawWithDropShadow)
			{
				float num = 3f;
				spritebatch.DrawString(ThisFont, stringToDraw, new Vector2(Location.X + num, Location.Y + num) - zero * scale, Color.Black * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
				if (DrawFullShadow)
				{
					spritebatch.DrawString(ThisFont, stringToDraw, new Vector2(Location.X, Location.Y + num) - zero * scale, ShadowColour * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
					spritebatch.DrawString(ThisFont, stringToDraw, new Vector2(Location.X + num, Location.Y) - zero * scale, ShadowColour * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
				}
			}
			spritebatch.DrawString(ThisFont, stringToDraw, Location - zero * scale, clr * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
		}
		else
		{
			if (springFont == null)
			{
				return;
			}
			if (DrawWithDropShadow)
			{
				float num2 = 3f;
				SpringFontUtil.DrawString(spritebatch, springFont, stringToDraw, new Vector2(Location.X + num2, Location.Y + num2) - zero * scale, ShadowColour * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
				if (DrawFullShadow)
				{
					SpringFontUtil.DrawString(spritebatch, springFont, stringToDraw, new Vector2(Location.X, Location.Y + num2) - zero * scale, ShadowColour * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
					SpringFontUtil.DrawString(spritebatch, springFont, stringToDraw, new Vector2(Location.X + num2, Location.Y) - zero * scale, ShadowColour * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
				}
			}
			SpringFontUtil.DrawString(spritebatch, springFont, stringToDraw, Location - zero * scale, clr * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
		}
	}

	public static void DrawConcatinatedText(string[] stings, Color[] Colours, float scale, Vector2 Location, float Alpha, SpriteFont ThisFont, SpriteBatch spritebatch, Vector2 ScreenResolution, bool DrawWithDropShadow, bool RightJustified, bool ConvertToUpper, float DropShadowAlpha)
	{
		DrawConcatinatedText(stings, Colours, scale, Location, Alpha, spritebatch, ScreenResolution, DrawWithDropShadow, RightJustified, ConvertToUpper, DropShadowAlpha, ThisFont);
	}

	public static void DrawConcatinatedText(string[] stings, Color[] Colours, float scale, Vector2 Location, float Alpha, SpringFont springFont, SpriteBatch spritebatch, Vector2 ScreenResolution, bool DrawWithDropShadow, bool RightJustified, bool ConvertToUpper, float DropShadowAlpha)
	{
		DrawConcatinatedText(stings, Colours, scale, Location, Alpha, spritebatch, ScreenResolution, DrawWithDropShadow, RightJustified, ConvertToUpper, DropShadowAlpha, null, springFont);
	}

	private static void DrawConcatinatedText(string[] stings, Color[] Colours, float scale, Vector2 Location, float Alpha, SpriteBatch spritebatch, Vector2 ScreenResolution, bool DrawWithDropShadow, bool RightJustified, bool ConvertToUpper, float DropShadowAlpha, SpriteFont ThisFont = null, SpringFont springFont = null)
	{
		string text = "";
		Vector2 zero = Vector2.Zero;
		scale = RenderMath.Rescale(scale);
		Location = RenderMath.Reposition(Location);
		for (int i = 0; i < stings.Length; i++)
		{
			text += stings[i];
		}
		if (ConvertToUpper)
		{
			text = text.ToUpper();
		}
		Vector2 zero2 = Vector2.Zero;
		if (ThisFont != null)
		{
			zero2 = ThisFont.MeasureString(text);
		}
		else if (springFont != null)
		{
			zero2 = SpringFontUtil.MeasureString(text, springFont);
		}
		string text2 = "";
		for (int j = 0; j < stings.Length; j++)
		{
			Vector2 vector = Vector2.Zero;
			if (ThisFont != null)
			{
				vector = ThisFont.MeasureString(text2);
			}
			else if (springFont != null)
			{
				vector = SpringFontUtil.MeasureString(text2, springFont);
			}
			vector.X *= scale;
			vector.Y = 0f;
			Vector2 vector2 = vector + Location;
			if (DrawWithDropShadow)
			{
				float num = 3f;
				if (ThisFont != null)
				{
					spritebatch.DrawString(ThisFont, stings[j], vector2 + new Vector2(0f - num, num) - zero * scale, Color.Black * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
				}
				else if (springFont != null)
				{
					SpringFontUtil.DrawString(spritebatch, springFont, stings[j], vector2 + new Vector2(0f - num, num) - zero * scale, Color.Black * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
				}
			}
			if (ThisFont != null)
			{
				spritebatch.DrawString(ThisFont, stings[j], vector2, Colours[j] * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
			}
			else if (springFont != null)
			{
				SpringFontUtil.DrawString(spritebatch, springFont, stings[j], vector2, Colours[j] * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
			}
			text2 += stings[j];
		}
	}

	public static string GetFloatToDecimalPoints(float Value, int NumberOfDecimalPoints)
	{
		string result = "0.0";
		StringBuilder stringBuilder = new StringBuilder("                         ");
		float num = 10f;
		if (NumberOfDecimalPoints == 2)
		{
			num = 100f;
			result = "0.00";
		}
		if (NumberOfDecimalPoints == 3)
		{
			num = 1000f;
			result = "0.000";
		}
		if (NumberOfDecimalPoints == 4)
		{
			num = 10000f;
			result = "0.0000";
		}
		if (Value != 0f)
		{
			string text = ((int)(Value * num)).ToString();
			int num2 = 0;
			for (int i = 0; i < text.Length; i++)
			{
				stringBuilder[i + num2] = text[i];
				if (i == text.Length - (NumberOfDecimalPoints + 1))
				{
					num2 = 1;
					stringBuilder[i + num2] = '.';
				}
			}
			StringBuilder stringBuilder2 = new StringBuilder("");
			for (int j = 0; j < stringBuilder.Length; j++)
			{
				if (stringBuilder[j] != ' ')
				{
					stringBuilder2.Append(stringBuilder[j]);
				}
			}
			result = stringBuilder2.ToString();
		}
		return result;
	}

	public static void DrawConcatinatedJustifiedText(string FirststringToDraw, float Firstscale, Color Firstclr, float FirstAlpha, string SecondstringToDraw, float Secondscale, Color Secondclr, float SecondAlpha, string ThirdstringToDraw, float Thirdscale, Color Thirdclr, float ThirdAlpha, string FourthstringToDraw, float Fourthscale, Color Fourthclr, float FourthAlpha, Vector2 Location, SpriteFont BigFont, SpriteBatch spritebatch, bool Uppercase, bool CentreJustify, bool DrawWithDropShadow)
	{
		DrawConcatinatedJustifiedText(FirststringToDraw, Firstscale, Firstclr, FirstAlpha, SecondstringToDraw, Secondscale, Secondclr, SecondAlpha, ThirdstringToDraw, Thirdscale, Thirdclr, ThirdAlpha, FourthstringToDraw, Fourthscale, Fourthclr, FourthAlpha, Location, spritebatch, Uppercase, CentreJustify, DrawWithDropShadow, BigFont);
	}

	public static void DrawConcatinatedJustifiedText(string FirststringToDraw, float Firstscale, Color Firstclr, float FirstAlpha, string SecondstringToDraw, float Secondscale, Color Secondclr, float SecondAlpha, string ThirdstringToDraw, float Thirdscale, Color Thirdclr, float ThirdAlpha, string FourthstringToDraw, float Fourthscale, Color Fourthclr, float FourthAlpha, Vector2 Location, SpringFont springFont, SpriteBatch spritebatch, bool Uppercase, bool CentreJustify, bool DrawWithDropShadow)
	{
		DrawConcatinatedJustifiedText(FirststringToDraw, Firstscale, Firstclr, FirstAlpha, SecondstringToDraw, Secondscale, Secondclr, SecondAlpha, ThirdstringToDraw, Thirdscale, Thirdclr, ThirdAlpha, FourthstringToDraw, Fourthscale, Fourthclr, FourthAlpha, Location, spritebatch, Uppercase, CentreJustify, DrawWithDropShadow, null, springFont);
	}

	private static void DrawConcatinatedJustifiedText(string FirststringToDraw, float Firstscale, Color Firstclr, float FirstAlpha, string SecondstringToDraw, float Secondscale, Color Secondclr, float SecondAlpha, string ThirdstringToDraw, float Thirdscale, Color Thirdclr, float ThirdAlpha, string FourthstringToDraw, float Fourthscale, Color Fourthclr, float FourthAlpha, Vector2 Location, SpriteBatch spritebatch, bool Uppercase, bool CentreJustify, bool DrawWithDropShadow, SpriteFont BigFont = null, SpringFont springFont = null)
	{
		if (!string.IsNullOrEmpty(FirststringToDraw))
		{
			if (Uppercase)
			{
				FirststringToDraw = FirststringToDraw.ToUpper();
				SecondstringToDraw = SecondstringToDraw.ToUpper();
				ThirdstringToDraw = ThirdstringToDraw.ToUpper();
				FourthstringToDraw = FourthstringToDraw.ToUpper();
			}
			Vector2 vector = Vector2.Zero;
			Vector2 vector2 = Vector2.Zero;
			Vector2 vector3 = Vector2.Zero;
			Vector2 vector4 = Vector2.Zero;
			if (BigFont != null)
			{
				vector = BigFont.MeasureString(FirststringToDraw) * Firstscale;
				vector2 = BigFont.MeasureString(SecondstringToDraw) * Secondscale;
				vector3 = BigFont.MeasureString(ThirdstringToDraw) * Thirdscale;
				vector4 = BigFont.MeasureString(FourthstringToDraw) * Fourthscale;
			}
			else if (springFont != null)
			{
				vector = SpringFontUtil.MeasureString(FirststringToDraw, springFont) * Firstscale;
				vector2 = SpringFontUtil.MeasureString(SecondstringToDraw, springFont) * Secondscale;
				vector3 = SpringFontUtil.MeasureString(ThirdstringToDraw, springFont) * Thirdscale;
				vector4 = SpringFontUtil.MeasureString(FourthstringToDraw, springFont) * Fourthscale;
			}
			Firstscale = RenderMath.Rescale(Firstscale);
			Secondscale = RenderMath.Rescale(Secondscale);
			Thirdscale = RenderMath.Rescale(Thirdscale);
			Fourthscale = RenderMath.Rescale(Fourthscale);
			Vector2 vector5 = Location;
			if (CentreJustify)
			{
				vector5 = Location - (vector + vector2 + vector3) * 0.5f;
			}
			vector5.Y = Location.Y;
			float num = 1f;
			if (DrawWithDropShadow)
			{
				Vector2 vector6 = new Vector2(2f, 2f);
				spritebatch.DrawString(BigFont, FirststringToDraw, vector6 + RenderMath.Reposition(new Vector2(vector5.X, Location.Y - vector.Y * num)), Color.Black * FirstAlpha, 0f, new Vector2(0f, 0f), Firstscale, SpriteEffects.None, 0f);
				spritebatch.DrawString(BigFont, SecondstringToDraw, vector6 + RenderMath.Reposition(new Vector2(vector5.X + vector.X, Location.Y - vector2.Y * num)), Color.Black * SecondAlpha, 0f, new Vector2(0f, 0f), Secondscale, SpriteEffects.None, 0f);
				spritebatch.DrawString(BigFont, ThirdstringToDraw, vector6 + RenderMath.Reposition(new Vector2(vector5.X + vector.X + vector2.X, Location.Y - vector3.Y * num)), Color.Black * ThirdAlpha, 0f, new Vector2(0f, 0f), Thirdscale, SpriteEffects.None, 0f);
				spritebatch.DrawString(BigFont, FourthstringToDraw, vector6 + RenderMath.Reposition(new Vector2(vector5.X + vector.X + vector2.X + vector3.X, Location.Y - vector4.Y * num)), Color.Black * FourthAlpha, 0f, new Vector2(0f, 0f), Fourthscale, SpriteEffects.None, 0f);
			}
			spritebatch.DrawString(BigFont, FirststringToDraw, RenderMath.Reposition(new Vector2(vector5.X, Location.Y - vector.Y * num)), Firstclr * FirstAlpha, 0f, new Vector2(0f, 0f), Firstscale, SpriteEffects.None, 0f);
			spritebatch.DrawString(BigFont, SecondstringToDraw, RenderMath.Reposition(new Vector2(vector5.X + vector.X, Location.Y - vector2.Y * num)), Secondclr * SecondAlpha, 0f, new Vector2(0f, 0f), Secondscale, SpriteEffects.None, 0f);
			spritebatch.DrawString(BigFont, ThirdstringToDraw, RenderMath.Reposition(new Vector2(vector5.X + vector.X + vector2.X, Location.Y - vector3.Y * num)), Thirdclr * ThirdAlpha, 0f, new Vector2(0f, 0f), Thirdscale, SpriteEffects.None, 0f);
			spritebatch.DrawString(BigFont, FourthstringToDraw, RenderMath.Reposition(new Vector2(vector5.X + vector.X + vector2.X + vector3.X, Location.Y - vector4.Y * num)), Fourthclr * FourthAlpha, 0f, new Vector2(0f, 0f), Fourthscale, SpriteEffects.None, 0f);
		}
	}

	public static void DrawJustifiedText(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpriteFont BigFont, SpriteBatch spritebatch, bool DrawWithDropShadow = false, bool Uppercase = false)
	{
		DrawJustifiedText(stringToDraw, scale, Location, clr, Alpha, BigFont, spritebatch, DrawWithDropShadow, Uppercase, stringToDraw);
	}

	public static void DrawJustifiedText(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpriteFont BigFont, SpriteBatch spritebatch, bool DrawWithDropShadow, bool Uppercase, string StringToMeasure)
	{
		DrawJustifiedText(stringToDraw, scale, Location, clr, Alpha, BigFont, spritebatch, DrawWithDropShadow, Uppercase, StringToMeasure, drawFullShadow: false);
	}

	public static void DrawJustifiedText(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpriteFont BigFont, SpriteBatch spritebatch, bool DrawWithDropShadow, bool Uppercase, string StringToMeasure, bool drawFullShadow)
	{
		DrawJustifiedText(stringToDraw, scale, Location, clr, Alpha, spritebatch, DrawWithDropShadow, Uppercase, StringToMeasure, drawFullShadow, BigFont, null);
	}

	public static void DrawJustifiedText(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpringFont SpringFontDictionary, SpriteBatch spritebatch, bool DrawWithDropShadow = false, bool Uppercase = false)
	{
		DrawJustifiedText(stringToDraw, scale, Location, clr, Alpha, SpringFontDictionary, spritebatch, DrawWithDropShadow, Uppercase, stringToDraw);
	}

	public static void DrawJustifiedText(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpringFont SpringFontDictionary, SpriteBatch spritebatch, bool DrawWithDropShadow, bool Uppercase, string StringToMeasure)
	{
		DrawJustifiedText(stringToDraw, scale, Location, clr, Alpha, SpringFontDictionary, spritebatch, DrawWithDropShadow, Uppercase, StringToMeasure, drawFullShadow: false);
	}

	public static void DrawJustifiedText(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpringFont SpringFont, SpriteBatch spritebatch, bool DrawWithDropShadow, bool Uppercase, string StringToMeasure, bool drawFullShadow)
	{
		DrawJustifiedText(stringToDraw, scale, Location, clr, Alpha, spritebatch, DrawWithDropShadow, Uppercase, StringToMeasure, drawFullShadow, null, SpringFont);
	}

	private static void DrawJustifiedText(string stringToDraw, float scale, Vector2 Location, Color clr, float Alpha, SpriteBatch spritebatch, bool DrawWithDropShadow, bool Uppercase, string StringToMeasure, bool drawFullShadow, SpriteFont BigFont, SpringFont SpringFontDictionary)
	{
		if (string.IsNullOrEmpty(stringToDraw))
		{
			return;
		}
		Vector2 screenResolution = Game1.ScreenResolution;
		scale = RenderMath.Rescale(scale);
		Location = RenderMath.Reposition(Location);
		if (Uppercase)
		{
			stringToDraw = stringToDraw.ToUpper();
			StringToMeasure = StringToMeasure.ToUpper();
		}
		Vector2 vector = new Vector2(0f, 0f);
		if (StringToMeasure != null)
		{
			if (BigFont != null)
			{
				vector = BigFont.MeasureString(StringToMeasure);
			}
			else if (SpringFontDictionary != null)
			{
				vector = SpringFontUtil.MeasureString(StringToMeasure, SpringFontDictionary);
			}
		}
		if (BigFont != null)
		{
			if (DrawWithDropShadow)
			{
				spritebatch.DrawString(BigFont, stringToDraw, new Vector2(Location.X - vector.X * 0.5f * scale - screenResolution.X / 400f, Location.Y - vector.Y * 0.5f * scale + screenResolution.X / 400f), Color.Black * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
				if (drawFullShadow)
				{
					spritebatch.DrawString(BigFont, stringToDraw, new Vector2(Location.X - vector.X * 0.5f * scale, Location.Y - vector.Y * 0.5f * scale + screenResolution.X / 400f), Color.Black * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
					spritebatch.DrawString(BigFont, stringToDraw, new Vector2(Location.X - vector.X * 0.5f * scale - screenResolution.X / 400f, Location.Y - vector.Y * 0.5f * scale), Color.Black * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
				}
			}
			spritebatch.DrawString(BigFont, stringToDraw, new Vector2(Location.X - vector.X * 0.5f * scale, Location.Y - vector.Y * 0.5f * scale), clr * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
		}
		else
		{
			if (SpringFontDictionary == null)
			{
				return;
			}
			if (DrawWithDropShadow)
			{
				SpringFontUtil.DrawString(spritebatch, SpringFontDictionary, stringToDraw, new Vector2(Location.X - vector.X * 0.5f * scale - screenResolution.X / 400f, Location.Y - vector.Y * 0.5f * scale + screenResolution.X / 400f), Color.Black * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
				if (drawFullShadow)
				{
					SpringFontUtil.DrawString(spritebatch, SpringFontDictionary, stringToDraw, new Vector2(Location.X - vector.X * 0.5f * scale, Location.Y - vector.Y * 0.5f * scale + screenResolution.X / 400f), Color.Black * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
					SpringFontUtil.DrawString(spritebatch, SpringFontDictionary, stringToDraw, new Vector2(Location.X - vector.X * 0.5f * scale - screenResolution.X / 400f, Location.Y - vector.Y * 0.5f * scale), Color.Black * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
				}
			}
			SpringFontUtil.DrawString(spritebatch, SpringFontDictionary, stringToDraw, new Vector2(Location.X - vector.X * 0.5f * scale, Location.Y - vector.Y * 0.5f * scale), clr * Alpha, 0f, new Vector2(0f, 0f), scale, SpriteEffects.None, 0f);
		}
	}
}
