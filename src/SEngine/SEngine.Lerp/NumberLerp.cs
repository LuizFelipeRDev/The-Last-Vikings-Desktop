using System;

namespace SEngine.Lerp;

public class NumberLerp
{
	public int CurrentTargetValue_DoNotDraw;

	private float CountDownSpeedForValue;

	public float CurrentTransitioningValue;

	private float ValueAtLastSet;

	private float TimeForTransition;

	private float LerpDelay;

	public void SetBasicNumberAndTarget(int BaseValue, float TransitionTime)
	{
		CurrentTargetValue_DoNotDraw = BaseValue;
		ValueAtLastSet = BaseValue;
		CurrentTransitioningValue = BaseValue;
		TimeForTransition = TransitionTime;
	}

	public void AddOrRemoveValue(int NumberToAddOrRemove_NegativeToRemove)
	{
		CurrentTargetValue_DoNotDraw += NumberToAddOrRemove_NegativeToRemove;
		SetLerpSpeed();
	}

	public void SetDelay(float Delay)
	{
		LerpDelay = Delay;
	}

	public void SetNewValue(int NewTargetValue)
	{
		CurrentTargetValue_DoNotDraw = NewTargetValue;
		SetLerpSpeed();
	}

	private void SetLerpSpeed()
	{
		float num = CurrentTransitioningValue - (float)CurrentTargetValue_DoNotDraw;
		ValueAtLastSet = CurrentTransitioningValue;
		CountDownSpeedForValue = 0f - num / TimeForTransition;
	}

	public float GetPercentThroughTRansition()
	{
		if (LerpDelay <= 0f)
		{
			float num = CurrentTransitioningValue - ValueAtLastSet;
			float num2 = (float)CurrentTargetValue_DoNotDraw - ValueAtLastSet;
			num /= num2;
			return Math.Abs(num);
		}
		return 0f;
	}

	public bool UpdateNumberLerp(float DeltaTime)
	{
		bool result = false;
		if (LerpDelay > 0f)
		{
			LerpDelay -= DeltaTime;
		}
		else if (CurrentTransitioningValue != (float)CurrentTargetValue_DoNotDraw)
		{
			bool flag = true;
			int num = (int)CurrentTransitioningValue;
			if (CurrentTransitioningValue < (float)CurrentTargetValue_DoNotDraw)
			{
				flag = false;
			}
			CurrentTransitioningValue += CountDownSpeedForValue * DeltaTime;
			if (flag && CurrentTransitioningValue < (float)CurrentTargetValue_DoNotDraw)
			{
				CurrentTransitioningValue = CurrentTargetValue_DoNotDraw;
			}
			else if (!flag && CurrentTransitioningValue > (float)CurrentTargetValue_DoNotDraw)
			{
				CurrentTransitioningValue = CurrentTargetValue_DoNotDraw;
			}
			if (num != (int)CurrentTransitioningValue)
			{
				result = true;
			}
		}
		return result;
	}

	public bool LerpComplete()
	{
		bool result = false;
		if ((float)CurrentTargetValue_DoNotDraw == CurrentTransitioningValue)
		{
			result = true;
		}
		return result;
	}
}
