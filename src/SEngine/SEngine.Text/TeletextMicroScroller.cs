using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace SEngine.Text;

public class TeletextMicroScroller
{
	public int LinesPerPage;

	private int TotalLinesInThisParagraph;

	private int BaseFirstLine;

	private int UpdateToThisLine;

	private LerpHandler_Float Lerper;

	private bool AutoScroll;

	private float HoldBeforeAutoScroll;

	private float HoldBeforeAutoScrollTimer;

	private bool ALphaTrimDisabled;

	public TeletextMicroScroller(int _LinesPerPage, int _TotalLinesInThisParagraph, bool _AutoScroll = false, float _HoldBeforeAutoScroll = -1f)
	{
		AutoScroll = _AutoScroll;
		LinesPerPage = _LinesPerPage;
		TotalLinesInThisParagraph = _TotalLinesInThisParagraph;
		UpdateToThisLine = Math.Min(LinesPerPage, TotalLinesInThisParagraph);
		BaseFirstLine = 0;
		Lerper = new LerpHandler_Float();
		HoldBeforeAutoScroll = _HoldBeforeAutoScroll;
	}

	public void AddLines(int NumberOfLines)
	{
		TotalLinesInThisParagraph += NumberOfLines;
		UpdateToThisLine = Math.Min(LinesPerPage, TotalLinesInThisParagraph);
	}

	public bool IsOnFinalLine()
	{
		return UpdateToThisLine >= TotalLinesInThisParagraph;
	}

	public void IncreaseLinesPerPage(int NewMax)
	{
		LinesPerPage = NewMax;
		throw new Exception("NOT DONE");
	}

	public void TryToAutoCompleteThisPage(List<TeleText> teletext, ref int ActiveLine, ref bool ParagraphComplete)
	{
		bool flag = true;
		for (int i = 0; i < UpdateToThisLine; i++)
		{
			if (!teletext[i].IsComplete)
			{
				flag = false;
			}
		}
		if (flag)
		{
			int num = BaseFirstLine + LinesPerPage;
			if (num > TotalLinesInThisParagraph - LinesPerPage)
			{
				num = TotalLinesInThisParagraph - LinesPerPage;
			}
			BaseFirstLine = num;
			UpdateToThisLine = num + LinesPerPage;
			if (UpdateToThisLine > TotalLinesInThisParagraph)
			{
				UpdateToThisLine = TotalLinesInThisParagraph;
			}
			Lerper.SetLerp(SetStartingSize: false, 0f, num, 3f, ForceResetSpeed: true);
			ActiveLine = BaseFirstLine;
		}
		else
		{
			int Max = UpdateToThisLine;
			if (Lerper.Value != Lerper.TargetValue)
			{
				GetMax(ref Max);
			}
			for (int j = 0; j < Max; j++)
			{
				teletext[j].SetLineComplete();
			}
			ActiveLine = UpdateToThisLine - 1;
		}
		bool flag2 = true;
		for (int k = 0; k < teletext.Count; k++)
		{
			if (!teletext[k].IsComplete)
			{
				flag2 = false;
				ActiveLine = k;
				break;
			}
		}
		if (flag2)
		{
			ParagraphComplete = true;
		}
	}

	public void UpdateTeletextMicroScroller(float DeltaTime, ref int Max, List<TeleText> teletext, ref int ActiveLine, ref bool ParagraphComplete)
	{
		Lerper.UpdateLerpHandler(DeltaTime);
		Max = UpdateToThisLine;
		if (Lerper.Value != Lerper.TargetValue)
		{
			GetMax(ref Max);
		}
		if (!AutoScroll)
		{
			return;
		}
		int num = BaseFirstLine + LinesPerPage;
		if (num > TotalLinesInThisParagraph - LinesPerPage)
		{
			num = TotalLinesInThisParagraph - LinesPerPage;
		}
		if (ActiveLine <= 0 || num - 1 < 0)
		{
			return;
		}
		if (teletext[num - 1].IsComplete && UpdateToThisLine < teletext.Count)
		{
			HoldBeforeAutoScrollTimer += DeltaTime;
			if (HoldBeforeAutoScrollTimer >= HoldBeforeAutoScroll)
			{
				HoldBeforeAutoScrollTimer = 0f;
				TryToAutoCompleteThisPage(teletext, ref ActiveLine, ref ParagraphComplete);
			}
		}
		else if (!teletext[num - 1].IsComplete && Max < teletext.Count)
		{
			Max = teletext.Count;
		}
	}

	private void GetMax(ref int Max)
	{
		Max -= (int)Math.Ceiling(Lerper.TargetValue - Lerper.Value);
	}

	public void DisableAlphaTrim(bool _ALphaTrimDisabled)
	{
		ALphaTrimDisabled = _ALphaTrimDisabled;
	}

	public float GetThisLineAlpha(int LineIndex)
	{
		if ((float)LineIndex < Lerper.Value && !ALphaTrimDisabled)
		{
			return 0f;
		}
		return 1f;
	}

	public Vector2 GetOffset(float LineHeight)
	{
		return new Vector2(0f, Lerper.Value * (0f - LineHeight));
	}
}
