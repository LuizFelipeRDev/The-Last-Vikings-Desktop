using System.Text;

namespace SEngine.Text;

public class TeleText
{
	public StringBuilder builder;

	public StringBuilder builderNoCursor;

	public string TargetString;

	private float NextLetterTimer;

	private float TimeBetweenLetters;

	public float HoldTime;

	public bool IsComplete;

	public bool ShowCursorAtEnd;

	private int LetterCounter;

	public bool LineComplete_ExcludimgHoldTime;

	private float CursorTimer;

	internal static bool DisplayingCursorNow;

	public static bool JustAddedLetter;

	public TeleText(string StringYouPlanToWrite, float TextRate, float HoldTimeAtEnd, bool DrawCursor)
	{
		string text = "                                                                                                      ";
		while (text.Length < StringYouPlanToWrite.Length)
		{
			text += "  ";
		}
		builder = new StringBuilder(text);
		builderNoCursor = new StringBuilder(text);
		TargetString = StringYouPlanToWrite;
		LetterCounter = 0;
		TimeBetweenLetters = TextRate;
		HoldTime = HoldTimeAtEnd;
		IsComplete = false;
		LineComplete_ExcludimgHoldTime = false;
		ShowCursorAtEnd = DrawCursor;
	}

	public void SetLineComplete()
	{
		while (LetterCounter < TargetString.Length)
		{
			if (TargetString[LetterCounter] != '^')
			{
				builderNoCursor[LetterCounter] = TargetString[LetterCounter];
			}
			LetterCounter++;
		}
		IsComplete = true;
	}

	public bool UpdateTeleText(float DeltaTime)
	{
		bool result = false;
		JustAddedLetter = false;
		NextLetterTimer += DeltaTime;
		bool flag = false;
		while (NextLetterTimer > TimeBetweenLetters && !flag && !IsComplete)
		{
			if (LetterCounter < TargetString.Length)
			{
				NextLetterTimer -= TimeBetweenLetters;
				builder[LetterCounter] = TargetString[LetterCounter];
				if (TargetString[LetterCounter] != '^')
				{
					builderNoCursor[LetterCounter] = TargetString[LetterCounter];
				}
				if (TargetString[LetterCounter] != ' ')
				{
					JustAddedLetter = true;
				}
				LetterCounter++;
				continue;
			}
			LineComplete_ExcludimgHoldTime = true;
			if (!IsComplete)
			{
				if (NextLetterTimer > HoldTime && HoldTime != -1f)
				{
					flag = true;
					NextLetterTimer = 0f;
					IsComplete = true;
					result = true;
				}
				else
				{
					flag = true;
				}
			}
		}
		return result;
	}

	public void UpdateFlashingCursor(float DeltaTime)
	{
		CursorTimer -= DeltaTime;
		if (CursorTimer < 0f)
		{
			CursorTimer = 0.2f;
			DisplayingCursorNow = !DisplayingCursorNow;
		}
	}
}
