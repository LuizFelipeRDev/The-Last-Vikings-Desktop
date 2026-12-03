using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Rendering;

namespace SEngine.Text;

public class ParagraphTeletext
{
	public TeletextLineMaker linemaker;

	private Vector2 ParagraphTopLeft;

	private float Padding;

	private float TextScale;

	private List<string> Strings;

	public int Numberoflines;

	public TextFrame textframe;

	public bool DrawWithFrame;

	private bool DrawCursorAtEnd;

	private Vector2 Size;

	public float LengthOfStringAsFloatOnConstruct;

	private float ConstructionTextScale;

	public bool ParagraphIsComplete
	{
		get
		{
			return linemaker.ParagraphComplete;
		}
		set
		{
		}
	}

	public ParagraphTeletext(bool DrawWithaFrame)
	{
		DrawWithFrame = DrawWithaFrame;
		DrawCursorAtEnd = false;
	}

	public float GetSubSCrollerOffset()
	{
		return linemaker.GetSubSCrollerOffset();
	}

	public bool HasIncompleteSubScroller()
	{
		return linemaker.HasIncompleteSubScroller();
	}

	public void SetUpperCase(bool UpperCase)
	{
		linemaker.UpperCase = UpperCase;
	}

	public float SetUpParagraphScaleCorrect(SpriteFont GameFont, string ParagraphString, float LengthOfStringAsFloat, float ActualTextScale, float LineHeightModifier = 1f)
	{
		return SetUpParagraphScaleCorrect(GameFont, ParagraphString, LengthOfStringAsFloat, ActualTextScale, null, LineHeightModifier);
	}

	public float SetUpParagraphScaleCorrect(SpringFont springFont, string ParagraphString, float LengthOfStringAsFloat, float ActualTextScale, float LineHeightModifier = 1f)
	{
		return SetUpParagraphScaleCorrect(null, ParagraphString, LengthOfStringAsFloat, ActualTextScale, springFont, LineHeightModifier);
	}

	private float SetUpParagraphScaleCorrect(SpriteFont GameFont, string ParagraphString, float LengthOfStringAsFloat, float ActualTextScale, SpringFont springFont, float LineHeightModifier = 1f)
	{
		ConstructionTextScale = ActualTextScale;
		if (GameFont != null)
		{
			LengthOfStringAsFloat *= 1f / ActualTextScale;
			float result = SetUpParagraph(Vector2.Zero, TextScale, GameFont, 3f, ParagraphString, "x", drawWithFrame: false, FlashingCursorAtEnd: false, 2f, LineHeightModifier, CalculateSize: false, LengthOfStringAsFloat);
			linemaker.scale = ActualTextScale;
			return result;
		}
		if (springFont != null)
		{
			LengthOfStringAsFloat *= 1f / ActualTextScale;
			float result2 = SetUpParagraph(Vector2.Zero, TextScale, springFont, 3f, ParagraphString, "x", drawWithFrame: false, FlashingCursorAtEnd: false, 2f, LineHeightModifier, CalculateSize: true, LengthOfStringAsFloat);
			linemaker.scale = ActualTextScale;
			return result2;
		}
		return -1f;
	}

	public void SetLineLimit_BeforeScroll(int LineMax, bool AutoScroll = false, float _HoldBeforeAutoScroll = -1f)
	{
		linemaker.SetLineLimit_BeforeScroll(LineMax, AutoScroll, _HoldBeforeAutoScroll);
	}

	public void AddLine(string Text, SpringFont GameFont)
	{
		AddLine(Text, GameFont, new Vector3(-1f, -1f, 1f));
	}

	public void AddLine(string Text, SpringFont GameFont, Vector3 Clr)
	{
		ParagraphTeletext paragraphTeletext = new ParagraphTeletext(DrawWithaFrame: false);
		paragraphTeletext.SetUpParagraph(GameFont, Text, LengthOfStringAsFloatOnConstruct, linemaker.scale);
		for (int i = 0; i < paragraphTeletext.Strings.Count; i++)
		{
			Strings.Add(paragraphTeletext.Strings[i]);
		}
		linemaker.AddLines(paragraphTeletext.Strings, Clr);
	}

	public float SetUpParagraph(SpriteFont GameFont, string ParagraphString, float LengthOfStringAsFloat, float TextScale, float LineHeightModifier = 1f)
	{
		float result = SetUpParagraph(Vector2.Zero, TextScale, GameFont, 3f, ParagraphString, "x", drawWithFrame: false, FlashingCursorAtEnd: false, 2f, LineHeightModifier, CalculateSize: false, LengthOfStringAsFloat);
		linemaker.scale = TextScale;
		return result;
	}

	public float SetUpParagraph(Vector2 TopLeft, float PadSize, SpriteFont GameFont, float Textscale, string ParagraphString, string TgtLength, bool drawWithFrame, bool FlashingCursorAtEnd = false, float FrameScale = 2f, float LineHeightModifier = 1f, bool CalculateSize = false, float LengthOfStringAsFloat = -1f)
	{
		return SetUpParagraph(TopLeft, PadSize, Textscale, ParagraphString, TgtLength, drawWithFrame, FlashingCursorAtEnd, FrameScale, LineHeightModifier, CalculateSize, LengthOfStringAsFloat, GameFont);
	}

	public float SetUpParagraph(SpringFont SpringFont, string ParagraphString, float LengthOfStringAsFloat, float TextScale, float LineHeightModifier = 1f)
	{
		float result = SetUpParagraph(Vector2.Zero, TextScale, SpringFont, 3f, ParagraphString, "x", drawWithFrame: false, FlashingCursorAtEnd: false, 2f, LineHeightModifier, CalculateSize: false, LengthOfStringAsFloat);
		linemaker.scale = TextScale;
		return result;
	}

	public float SetUpParagraph(Vector2 TopLeft, float PadSize, SpringFont SpringFont, float Textscale, string ParagraphString, string TgtLength, bool drawWithFrame, bool FlashingCursorAtEnd = false, float FrameScale = 2f, float LineHeightModifier = 1f, bool CalculateSize = false, float LengthOfStringAsFloat = -1f)
	{
		return SetUpParagraph(TopLeft, PadSize, Textscale, ParagraphString, TgtLength, drawWithFrame, FlashingCursorAtEnd, FrameScale, LineHeightModifier, CalculateSize, LengthOfStringAsFloat, null, SpringFont);
	}

	private float SetUpParagraph(Vector2 TopLeft, float PadSize, float Textscale, string ParagraphString, string TgtLength, bool drawWithFrame, bool FlashingCursorAtEnd = false, float FrameScale = 2f, float LineHeightModifier = 1f, bool CalculateSize = false, float LengthOfStringAsFloat = -1f, SpriteFont GameFont = null, SpringFont SpringFontDictionary = null)
	{
		DrawCursorAtEnd = FlashingCursorAtEnd;
		TextScale = Textscale;
		Padding = PadSize;
		ParagraphTopLeft = TopLeft;
		if (GameFont != null)
		{
			BreakInToStrings(ParagraphString, TgtLength, GameFont, FlashingCursorAtEnd, LengthOfStringAsFloat);
			linemaker = new TeletextLineMaker(Strings, GameFont, FlashingCursorAtEnd, _DrawWithDropShadow: false, LineHeightModifier);
		}
		else if (SpringFontDictionary != null)
		{
			BreakInToStrings(ParagraphString, TgtLength, SpringFontDictionary, FlashingCursorAtEnd, LengthOfStringAsFloat);
			linemaker = new TeletextLineMaker(Strings, SpringFontDictionary, FlashingCursorAtEnd, _DrawWithDropShadow: false, LineHeightModifier);
		}
		linemaker.scale = TextScale;
		if (DrawWithFrame || CalculateSize)
		{
			if (GameFont != null)
			{
				Size = GameFont.MeasureString(TgtLength) * TextScale;
			}
			else if (SpringFontDictionary != null)
			{
				Size = SpringFontUtil.MeasureString(TgtLength, SpringFontDictionary) * TextScale;
			}
			if (Orientation.IsLandscape)
			{
				Size.Y *= (float)Numberoflines * LineHeightModifier * TeletextLineMaker.ExtraMultiplier;
			}
			else
			{
				Size.Y *= (float)Numberoflines * Sengine.GreaterAspectRatio * Sengine.DifferenceInXWidthWhenInPortrait_ReductionMultiplierEquivilant * LineHeightModifier * TeletextLineMaker.ExtraMultiplier;
			}
			float num = 0f;
			for (int i = 0; i < Strings.Count; i++)
			{
				Vector2 vector = Vector2.Zero;
				if (GameFont != null)
				{
					vector = GameFont.MeasureString(Strings[i]) * TextScale;
				}
				else if (SpringFontDictionary != null)
				{
					vector = SpringFontUtil.MeasureString(Strings[i], SpringFontDictionary) * TextScale;
				}
				if (vector.X > num)
				{
					num = vector.X;
				}
			}
			Size.X = num;
			if (DrawWithFrame)
			{
				textframe = new TextFrame(TopLeft, Size, TextScale, FrameScale);
			}
		}
		SetPositionsOnRotate();
		if (GameFont != null)
		{
			return (float)Numberoflines * TextScale * GameFont.MeasureString("A").Y;
		}
		return (float)Numberoflines * TextScale * SpringFontUtil.MeasureString("A", SpringFontDictionary).Y;
	}

	public Vector2 GetSize(bool DoThisCorrectly = false)
	{
		if (DoThisCorrectly)
		{
			return Size * (ConstructionTextScale / 3f);
		}
		return Size;
	}

	public void BreakInToStrings(string StringToBeBroken, string TargetStringLength, SpriteFont GameFont, bool FlashingCursorAtEnd, float LengthOfStringAsFloat = -1f, bool AddHyphens = true)
	{
		BreakInToStrings(StringToBeBroken, TargetStringLength, FlashingCursorAtEnd, LengthOfStringAsFloat, AddHyphens, GameFont);
	}

	public void BreakInToStrings(string StringToBeBroken, string TargetStringLength, SpringFont springFont, bool FlashingCursorAtEnd, float LengthOfStringAsFloat = -1f, bool AddHyphens = true)
	{
		BreakInToStrings(StringToBeBroken, TargetStringLength, FlashingCursorAtEnd, LengthOfStringAsFloat, AddHyphens, null, springFont);
	}

	private void BreakInToStrings(string StringToBeBroken, string TargetStringLength, bool FlashingCursorAtEnd, float LengthOfStringAsFloat = -1f, bool AddHyphens = true, SpriteFont GameFont = null, SpringFont springFont = null)
	{
		if (FlashingCursorAtEnd)
		{
			StringToBeBroken += "^";
		}
		Numberoflines = 0;
		bool flag = false;
		Strings = new List<string>();
		int num = 0;
		int length = StringToBeBroken.Length;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		while (!flag)
		{
			StringBuilder stringBuilder = new StringBuilder("");
			bool flag2 = false;
			int num6 = 0;
			string text = "";
			bool flag3 = false;
			while (!flag2)
			{
				bool flag4 = false;
				while (!flag4)
				{
					if (num3 >= StringToBeBroken.Length)
					{
						flag2 = true;
						flag4 = true;
					}
					else if (StringToBeBroken[num3] != '~')
					{
						stringBuilder.Append(StringToBeBroken[num3]);
					}
					else
					{
						stringBuilder.Append(' ');
						flag4 = true;
						flag2 = true;
						num3 += 2;
					}
					if (!flag4)
					{
						if (Convert.ToString(stringBuilder)[num6] == ' ' && !flag4)
						{
							flag4 = true;
							num6++;
							num3++;
						}
						else if (!flag4)
						{
							num6++;
							num3++;
						}
					}
					if (num3 >= length)
					{
						flag4 = true;
					}
				}
				string TextAsString_WithStrippedCharacters = " ";
				Vector2 zero = Vector2.Zero;
				if (GameFont != null)
				{
					zero = Measure_String.MeasuerstringFromBuilder(stringBuilder, GameFont, ref TextAsString_WithStrippedCharacters);
					if (LengthOfStringAsFloat == -1f)
					{
						LengthOfStringAsFloat = GameFont.MeasureString(TargetStringLength).X;
					}
				}
				else
				{
					zero = Measure_String.MeasuerstringFromBuilder(stringBuilder, springFont, ref TextAsString_WithStrippedCharacters);
					if (LengthOfStringAsFloat == -1f)
					{
						LengthOfStringAsFloat = SpringFontUtil.MeasureString(TargetStringLength, springFont).X;
					}
				}
				LengthOfStringAsFloatOnConstruct = LengthOfStringAsFloat;
				if (zero.X > LengthOfStringAsFloat)
				{
					flag2 = true;
				}
				else if (TextAsString_WithStrippedCharacters.Length + num >= StringToBeBroken.Length)
				{
					flag2 = true;
					text = TextAsString_WithStrippedCharacters;
					flag = true;
				}
				else
				{
					text = TextAsString_WithStrippedCharacters;
				}
				if (!flag2)
				{
					continue;
				}
				if (text == "")
				{
					stringBuilder = new StringBuilder();
					bool flag5 = false;
					int num7 = num + 1;
					float num8 = GameFont?.MeasureString("X").X ?? SpringFontUtil.MeasureString("X", springFont).X;
					while (!flag5)
					{
						num4 = 0;
						bool flag6 = false;
						if (num7 >= StringToBeBroken.Length)
						{
							flag6 = true;
						}
						else if ((GameFont != null && GameFont.Characters.Contains(StringToBeBroken[num7 - 1])) || (springFont != null && springFont.SpringFontDictionary.ContainsKey(StringToBeBroken[num7 - 1])))
						{
							stringBuilder.Append(StringToBeBroken[num7 - 1]);
						}
						bool flag7 = false;
						if (GameFont != null)
						{
							float x = GameFont.MeasureString(Convert.ToString(stringBuilder)).X;
							flag7 = GameFont.MeasureString(Convert.ToString(stringBuilder)).X > LengthOfStringAsFloat - num8 || flag6;
						}
						else if (springFont != null)
						{
							float x = SpringFontUtil.MeasureString(Convert.ToString(stringBuilder), springFont).X;
							flag7 = SpringFontUtil.MeasureString(Convert.ToString(stringBuilder), springFont).X > LengthOfStringAsFloat - num8 || flag6;
						}
						string text2 = Convert.ToString(stringBuilder);
						AddHyphens = FlagSettings.AddHyphensToParagraphs;
						if (flag7)
						{
							if (AddHyphens)
							{
								stringBuilder.Append('-');
								num5++;
								num4 = 1;
								flag3 = true;
							}
							flag5 = true;
							text = Convert.ToString(stringBuilder);
							break;
						}
						num7++;
					}
				}
				Numberoflines++;
			}
			Strings.Add(text);
			num += text.Length;
			num -= num4;
			num4 = 0;
			num3 = 0;
			for (int i = 0; i < Strings.Count; i++)
			{
				num3 += Strings[i].Length;
			}
			num3 -= num5;
			if (num3 >= length)
			{
				flag = true;
			}
			else
			{
				num2++;
			}
		}
		for (int j = 0; j < Strings.Count; j++)
		{
			int length2 = Strings[j].Length;
			length2--;
			if (length2 > 1 && Strings[j][length2] == ' ')
			{
				StringBuilder stringBuilder2 = new StringBuilder("");
				for (int k = 0; k < length2; k++)
				{
					stringBuilder2.Append(Strings[j][k]);
				}
				Strings[j] = Convert.ToString(stringBuilder2);
			}
		}
	}

	public void AutoCompleteParagraph()
	{
		linemaker.AutoCompleteLineMaker();
	}

	public float GetHeightOfParagraph()
	{
		return linemaker.calculatTotalHeight();
	}

	public float GetHeightOfLines(int NumberOfLines)
	{
		return linemaker.calculateLineHeight(NumberOfLines);
	}

	public void UpdateParagraphTeleText(float DeltaTime)
	{
		linemaker.UpdateLineMaker(DeltaTime);
	}

	public void DrawParagraphTeletext(SpriteFont GameFont, SpriteBatch pointspritebatch, Texture2D HUDSheet, float VerticalScaleForFrame, Vector2 Offset, bool disableText, bool CenterJustify = false)
	{
		if (DrawWithFrame)
		{
			textframe.DrawFF_Frame(pointspritebatch, HUDSheet, VerticalScaleForFrame, Offset);
		}
		if (disableText)
		{
			DrawParagraphTeletext(GameFont, pointspritebatch, Offset, CenterJustify);
		}
	}

	public void DrawParagraphTeletext(SpringFont SpringFontDictionary, SpriteBatch pointspritebatch, Texture2D HUDSheet, float VerticalScaleForFrame, Vector2 Offset, bool disableText, bool CenterJustify = false)
	{
		if (DrawWithFrame)
		{
			textframe.DrawFF_Frame(pointspritebatch, HUDSheet, VerticalScaleForFrame, Offset);
		}
		if (disableText)
		{
			DrawParagraphTeletext(SpringFontDictionary, pointspritebatch, Offset, CenterJustify);
		}
	}

	private void DrawParagraphTeletext(SpriteBatch pointspritebatch, Texture2D HUDSheet, float VerticalScaleForFrame, Vector2 Offset, bool disableText, bool CenterJustify = false, SpriteFont GameFont = null, SpringFont SpringFontDictionary = null)
	{
		if (DrawWithFrame)
		{
			textframe.DrawFF_Frame(pointspritebatch, HUDSheet, VerticalScaleForFrame, Offset);
		}
		if (disableText)
		{
			if (GameFont != null)
			{
				DrawParagraphTeletext(GameFont, pointspritebatch, Offset, CenterJustify);
			}
			else if (SpringFontDictionary != null)
			{
				DrawParagraphTeletext(SpringFontDictionary, pointspritebatch, Offset, CenterJustify);
			}
		}
	}

	public void DrawParagraphTeletext(SpriteFont GameFont, SpriteBatch pointspritebatch, Vector2 Offset, bool CenterJustify = false)
	{
		linemaker.DrawLineMaker(ParagraphTopLeft, GameFont, pointspritebatch, Offset, CenterJustify);
	}

	public void DrawParagraphTeletext(SpringFont SpringFontDictionary, SpriteBatch pointspritebatch, Vector2 Offset, bool CenterJustify = false)
	{
		linemaker.DrawLineMaker(ParagraphTopLeft, SpringFontDictionary, pointspritebatch, Offset, CenterJustify);
	}

	public void SetPositionsOnRotate()
	{
		if (textframe != null)
		{
			if (Orientation.IsLandscape)
			{
				ParagraphTopLeft += textframe.Pad;
			}
			if (!Orientation.IsLandscape)
			{
				ParagraphTopLeft += textframe.Pad_Base;
				ParagraphTopLeft.Y = OrientationMath.GetFloatToMatchLowerRotation(ParagraphTopLeft.Y, IncludeRatioCalculations: true);
			}
		}
	}
}
