using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Rendering;

namespace SEngine.Text;

public class TeletextLineMaker : GameObject
{
	public int VerticalJustifier;

	public bool DrawWithDropShadow;

	private float LineSpace;

	public List<TeleText> teletext;

	private int ActiveLine;

	private static float TextRate = 0.02f;

	private static float PauseTimeAtEndOfLastLine = 0.01f;

	public bool ParagraphComplete;

	private float LineHeightModifier;

	public static float ExtraMultiplier = 1f;

	public bool UpperCase = true;

	private float SpeedMult = 1f;

	public TeletextMicroScroller microScroller;

	public float LocalLineHeightMult = 1f;

	public List<Vector3> ColoursByString;

	public bool DrawShadow;

	private Vector2 SubOffset = Vector2.Zero;

	public TeletextLineMaker(List<string> strings, SpriteFont GameFont, bool DrawCursorAtEnd, bool _DrawWithDropShadow = true, float _LineHeightModifier = 1f, float Scale = 4f)
	{
		SetUpTeletextLineMaker(strings, DrawCursorAtEnd, _DrawWithDropShadow, _LineHeightModifier, Scale, GameFont);
	}

	public void OverwriteLineSpace(float NewLineSpace)
	{
		LineSpace = NewLineSpace;
		LineSpace *= Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void AddLines(List<string> newlines, Vector3 OverrideColour)
	{
		if (ColoursByString == null)
		{
			ColoursByString = new List<Vector3>();
		}
		while (ColoursByString.Count < teletext.Count)
		{
			ColoursByString.Add(new Vector3(-1f, -1f, -1f));
		}
		AddLines(newlines);
		while (ColoursByString.Count < teletext.Count)
		{
			ColoursByString.Add(OverrideColour);
		}
	}

	public void AddLines(List<string> newlines)
	{
		for (int i = 0; i < newlines.Count; i++)
		{
			teletext.Add(new TeleText(newlines[i], TextRate, teletext[0].HoldTime, teletext[0].ShowCursorAtEnd));
		}
		if (microScroller != null)
		{
			microScroller.AddLines(newlines.Count);
		}
		ParagraphComplete = false;
	}

	public float GetLineSpace()
	{
		return LineSpace;
	}

	public TeletextLineMaker(List<string> strings, SpringFont springFont, bool DrawCursorAtEnd, bool _DrawWithDropShadow = true, float _LineHeightModifier = 1f, float Scale = 4f)
	{
		SetUpTeletextLineMaker(strings, DrawCursorAtEnd, _DrawWithDropShadow, _LineHeightModifier, Scale, null, springFont);
	}

	public void SetTeletypeSpeed(float _SpeedMult)
	{
		SpeedMult = _SpeedMult;
	}

	private void SetUpTeletextLineMaker(List<string> strings, bool DrawCursorAtEnd, bool _DrawWithDropShadow = true, float _LineHeightModifier = 1f, float Scale = 4f, SpriteFont GameFont = null, SpringFont springFont = null)
	{
		LineHeightModifier = _LineHeightModifier;
		teletext = new List<TeleText>();
		ParagraphComplete = false;
		for (int i = 0; i < strings.Count; i++)
		{
			teletext.Add(new TeleText(strings[i], TextRate, PauseTimeAtEndOfLastLine, DrawCursor: false));
			if (i == strings.Count)
			{
				teletext[i].ShowCursorAtEnd = DrawCursorAtEnd;
			}
		}
		ActiveLine = 0;
		scale = Scale;
		if (GameFont != null)
		{
			LineSpace = GameFont.MeasureString("X").Y;
		}
		else if (springFont != null)
		{
			LineSpace = SpringFontUtil.MeasureString("X", springFont).Y;
		}
		if (!Orientation.IsLandscape)
		{
			LineSpace = OrientationMath.GetFloatToMatchLowerRotation(LineSpace, IncludeRatioCalculations: true);
		}
		else if (Flags.UseTextRatioMultiplier)
		{
			LineSpace *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		LineSpace *= LineHeightModifier;
	}

	public bool TryToAutoCompleteThisPage()
	{
		if (microScroller != null)
		{
			if (ParagraphComplete)
			{
				return true;
			}
			microScroller.TryToAutoCompleteThisPage(teletext, ref ActiveLine, ref ParagraphComplete);
			return false;
		}
		if (ParagraphComplete)
		{
			return true;
		}
		if (!ParagraphComplete)
		{
			for (int i = 0; i < teletext.Count; i++)
			{
				teletext[i].SetLineComplete();
				ActiveLine = teletext.Count - 1;
			}
		}
		return false;
	}

	public void AutoCompleteLineMaker()
	{
		int count = teletext.Count;
		if (microScroller != null)
		{
			if (!ParagraphComplete)
			{
				microScroller.TryToAutoCompleteThisPage(teletext, ref ActiveLine, ref ParagraphComplete);
			}
			return;
		}
		for (int i = 0; i < teletext.Count; i++)
		{
			teletext[i].SetLineComplete();
			ActiveLine = teletext.Count - 1;
		}
		ParagraphComplete = true;
	}

	public void UpdateLineMaker(float DeltaTime)
	{
		int Max = teletext.Count;
		if (microScroller != null)
		{
			microScroller.UpdateTeletextMicroScroller(DeltaTime, ref Max, teletext, ref ActiveLine, ref ParagraphComplete);
		}
		for (int i = 0; i < Max; i++)
		{
			if (i == 0)
			{
				teletext[0].UpdateFlashingCursor(DeltaTime);
			}
			if (i == ActiveLine && teletext[i].UpdateTeleText(DeltaTime * SpeedMult))
			{
				ActiveLine++;
				if (ActiveLine >= teletext.Count)
				{
					ParagraphComplete = true;
				}
			}
		}
	}

	public string getFirstString()
	{
		string result = " ";
		if (teletext.Count > 0)
		{
			result = Convert.ToString(teletext[0].builder);
		}
		return result;
	}

	public float calculateLineHeight(int TotalNumberOfLines = 1)
	{
		if (Orientation.IsLandscape)
		{
			return LineSpace * scale * ExtraMultiplier * (float)TotalNumberOfLines;
		}
		return LineSpace * scale * ExtraMultiplier * (float)TotalNumberOfLines * Sengine.LesserAspectRatio * Sengine.DifferenceInXWidthWhenInPortrait_UpwardsMultiplierEquivilant;
	}

	public float GetSubSCrollerOffset()
	{
		return microScroller.GetOffset(LineSpace * 1f * ExtraMultiplier * scale).Y;
	}

	public bool HasIncompleteSubScroller()
	{
		if (microScroller != null)
		{
			if (microScroller.IsOnFinalLine())
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public void SetLineLimit_BeforeScroll(int LinesPerPage, bool AutoScroll = false, float _HoldBeforeAutoScroll = -1f)
	{
		microScroller = new TeletextMicroScroller(LinesPerPage, teletext.Count, AutoScroll, _HoldBeforeAutoScroll);
	}

	public void IncreaseLineMax(int AddThisMany)
	{
		microScroller.IncreaseLinesPerPage(AddThisMany);
	}

	public int GetNumberOfLines()
	{
		return teletext.Count;
	}

	public float calculatTotalHeight()
	{
		if (microScroller != null)
		{
			return calculateLineHeight(Math.Min(teletext.Count, microScroller.LinesPerPage));
		}
		return calculateLineHeight(teletext.Count);
	}

	public static void SetAdditionalMultiplierForLineHelght(float ExtraMultiplierValue)
	{
		ExtraMultiplier = ExtraMultiplierValue;
	}

	public void DrawLineMaker(Vector2 TopLeft, SpriteFont GameFont, SpriteBatch pointspritebatch, Vector2 Offset, bool CenterJustify = false)
	{
		DrawLineMaker(TopLeft, pointspritebatch, Offset, CenterJustify, GameFont);
	}

	public void DrawLineMaker(Vector2 TopLeft, SpringFont SpringFontDictionary, SpriteBatch pointspritebatch, Vector2 Offset, bool CenterJustify = false)
	{
		DrawLineMaker(TopLeft, pointspritebatch, Offset, CenterJustify, null, SpringFontDictionary);
	}

	private void DrawLineMaker(Vector2 TopLeft, SpriteBatch pointspritebatch, Vector2 Offset, bool CenterJustify = false, SpriteFont GameFont = null, SpringFont SpringFontDictionary = null)
	{
		float num = 1f;
		if (!Orientation.IsLandscape)
		{
			num = Sengine.LesserAspectRatio * Sengine.DifferenceInXWidthWhenInPortrait_UpwardsMultiplierEquivilant;
		}
		int count = teletext.Count;
		int num2 = 0;
		float num3 = 1f;
		for (int i = num2; i < count; i++)
		{
			if (i > ActiveLine)
			{
				continue;
			}
			if (microScroller != null)
			{
				num3 = microScroller.GetThisLineAlpha(i);
				SubOffset = microScroller.GetOffset(LineSpace * num * ExtraMultiplier * scale);
			}
			if (CenterJustify)
			{
				if (GameFont != null)
				{
					TextFunctions.DrawJustifiedText(Convert.ToString(teletext[i].builderNoCursor), scale, SubOffset + Offset + new Vector2(TopLeft.X, TopLeft.Y + LineSpace * (float)(i - num2) * num * ExtraMultiplier * LocalLineHeightMult * scale), GetColour(), fAlpha * num3, GameFont, pointspritebatch, DrawWithDropShadow, Uppercase: false, teletext[i].TargetString, DrawShadow);
				}
				else
				{
					if (SpringFontDictionary == null)
					{
						continue;
					}
					if (ColoursByString != null)
					{
						if (ColoursByString[i].X < 0f)
						{
							TextFunctions.DrawJustifiedText(Convert.ToString(teletext[i].builderNoCursor), scale, SubOffset + Offset + new Vector2(TopLeft.X, TopLeft.Y + LineSpace * (float)(i - num2) * num * ExtraMultiplier * LocalLineHeightMult * scale), GetColour(), fAlpha * num3, SpringFontDictionary, pointspritebatch, DrawWithDropShadow, UpperCase, teletext[i].TargetString, DrawShadow);
						}
						else
						{
							TextFunctions.DrawJustifiedText(Convert.ToString(teletext[i].builderNoCursor), scale, SubOffset + Offset + new Vector2(TopLeft.X, TopLeft.Y + LineSpace * (float)(i - num2) * num * ExtraMultiplier * LocalLineHeightMult * scale), new Color(ColoursByString[i]), fAlpha * num3, SpringFontDictionary, pointspritebatch, DrawWithDropShadow, UpperCase, teletext[i].TargetString, DrawShadow);
						}
					}
					else
					{
						TextFunctions.DrawJustifiedText(Convert.ToString(teletext[i].builderNoCursor), scale, SubOffset + Offset + new Vector2(TopLeft.X, TopLeft.Y + LineSpace * (float)(i - num2) * num * ExtraMultiplier * LocalLineHeightMult * scale), GetColour(), fAlpha * num3, SpringFontDictionary, pointspritebatch, DrawWithDropShadow, UpperCase, teletext[i].TargetString, DrawShadow);
					}
				}
			}
			else if (GameFont != null)
			{
				TextFunctions.DrawTextWithDropShadow(Convert.ToString(teletext[i].builderNoCursor), scale, SubOffset + Offset + new Vector2(TopLeft.X, TopLeft.Y + LineSpace * (float)(i - num2) * num * ExtraMultiplier * LocalLineHeightMult * scale), GetColour(), fAlpha * num3, GameFont, pointspritebatch, DrawWithDropShadow, RightJustified: false, UpperCase, 1f, VerticalJustifier);
			}
			else
			{
				if (SpringFontDictionary == null)
				{
					continue;
				}
				if (ColoursByString != null)
				{
					if (ColoursByString[i].X < 0f)
					{
						TextFunctions.DrawTextWithDropShadow(Convert.ToString(teletext[i].builderNoCursor), scale, SubOffset + Offset + new Vector2(TopLeft.X, TopLeft.Y + LineSpace * (float)(i - num2) * num * ExtraMultiplier * LocalLineHeightMult * scale), GetColour(), fAlpha * num3, SpringFontDictionary, pointspritebatch, DrawWithDropShadow, RightJustified: false, UpperCase, 1f, VerticalJustifier);
					}
					else
					{
						TextFunctions.DrawTextWithDropShadow(Convert.ToString(teletext[i].builderNoCursor), scale, SubOffset + Offset + new Vector2(TopLeft.X, TopLeft.Y + LineSpace * (float)(i - num2) * num * ExtraMultiplier * LocalLineHeightMult * scale), new Color(ColoursByString[i]), fAlpha * num3, SpringFontDictionary, pointspritebatch, DrawWithDropShadow, RightJustified: false, UpperCase, 1f, VerticalJustifier);
					}
				}
				else
				{
					TextFunctions.DrawTextWithDropShadow(Convert.ToString(teletext[i].builderNoCursor), scale, SubOffset + Offset + new Vector2(TopLeft.X, TopLeft.Y + LineSpace * (float)(i - num2) * num * ExtraMultiplier * LocalLineHeightMult * scale), GetColour(), fAlpha * num3, SpringFontDictionary, pointspritebatch, DrawWithDropShadow, RightJustified: false, UpperCase, 1f, VerticalJustifier);
				}
			}
		}
	}
}
