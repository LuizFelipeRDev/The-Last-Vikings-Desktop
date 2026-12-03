using Microsoft.Xna.Framework;
using SEngine.Input;

namespace TinyNiceVikings.Game.Swipe;

internal class DotAnimTrail
{
	public float fElapsed = 0f;

	public int iCurrFlashIndex = 0;

	public bool bCheckInput = true;

	public SwipeDot[] sdDots;

	public int coloredDots = 0;

	private float endingTime = 0f;

	private SwipeBar sbBarRef;

	private int iState = 0;

	public DotAnimTrail(float elapsed, SwipeDot[] dots, bool checkInput, SwipeBar swipeBar)
	{
		fElapsed = elapsed;
		sdDots = dots;
		bCheckInput = checkInput;
		sbBarRef = swipeBar;
		endingTime = dots[dots.Length - 1].fDesiredTime + 0.1f;
	}

	public bool IsFinished()
	{
		return fElapsed >= endingTime;
	}

	public void DoInputCheck(TouchInput input)
	{
		if (input.MultiTouchTouchLocations.Length == 0)
		{
			return;
		}
		Vector2 vector = input.MultiTouchTouchLocations[0];
		coloredDots = 0;
		for (int i = 0; i < sdDots.Length; i++)
		{
			SwipeDot swipeDot = sdDots[i];
			float num = swipeDot.ComputeScore(fElapsed, vector.X, vector.Y);
			if (num > 0f)
			{
				coloredDots++;
				if (i > 0)
				{
					PenaliseSkippedDots(i - 1);
				}
			}
			else if (swipeDot.bGraded)
			{
				coloredDots++;
				if (i > 0)
				{
					PenaliseSkippedDots(i - 1);
				}
			}
		}
	}

	private void PenaliseSkippedDots(int lastIndexToCheck)
	{
		for (int i = 0; i <= lastIndexToCheck; i++)
		{
			SwipeDot swipeDot = sdDots[i];
			if (!swipeDot.bGraded)
			{
				swipeDot.cColor = Color.Red;
				swipeDot.bGraded = true;
				swipeDot.fScore = 0f;
				coloredDots++;
			}
		}
	}

	public float CompileScore()
	{
		float num = 0f;
		float num2 = 0f;
		SwipeDot[] array = sdDots;
		foreach (SwipeDot swipeDot in array)
		{
			num += swipeDot.fScore * swipeDot.fScoreWeightage;
			num2 += 1f * swipeDot.fScoreWeightage;
		}
		float num3 = num / num2;
		if (sbBarRef.SwipeCallback != null)
		{
			sbBarRef.SwipeCallback(num3);
		}
		return num3;
	}

	public void Update(float DeltaTime, TouchInput input)
	{
		fElapsed += DeltaTime;
		if (bCheckInput)
		{
			DoInputCheck(input);
		}
		if (iCurrFlashIndex >= sdDots.Length)
		{
			return;
		}
		if (fElapsed >= sdDots[iCurrFlashIndex].fDesiredTime - 0.01667f)
		{
			sdDots[iCurrFlashIndex].Flash();
			iCurrFlashIndex++;
		}
		if (iState == 0)
		{
			if (fElapsed > sdDots[0].fDesiredTime)
			{
				iState = 1;
				if (sbBarRef.MidSwipeCallback != null)
				{
					sbBarRef.MidSwipeCallback();
				}
			}
		}
		else if (iState == 1)
		{
			iState = 2;
		}
	}
}
