using System;

namespace SEngine.Objects;

public class RandomizeRepeatLimiter
{
	private int max;

	public int[] Age;

	private int MinBeforeRepeat;

	private int TimesPolled;

	public int NumberOfTotalCycles;

	public bool ResetSequenceOnCycle_DefaultTrueIfMinEqualsMax;

	public RandomizeRepeatLimiter(int _NumberOfEntries, int _MinBeforeRepeat)
	{
		max = _NumberOfEntries;
		SetUp();
		MinBeforeRepeat = _MinBeforeRepeat;
		if (MinBeforeRepeat == _NumberOfEntries)
		{
			ResetSequenceOnCycle_DefaultTrueIfMinEqualsMax = true;
		}
		else
		{
			ResetSequenceOnCycle_DefaultTrueIfMinEqualsMax = false;
		}
	}

	private void SetUp()
	{
		Age = new int[max];
		for (int i = 0; i < Age.Length; i++)
		{
			Age[i] = max + 1;
		}
	}

	public int GetNextIndex(Random rnd)
	{
		bool flag = false;
		int num = 0;
		while (!flag)
		{
			num = rnd.Next(0, max);
			if (Age[num] >= MinBeforeRepeat)
			{
				flag = true;
				Age[num] = 0;
			}
		}
		for (int i = 0; i < Age.Length; i++)
		{
			Age[i]++;
		}
		TimesPolled++;
		if (TimesPolled > Age.Length)
		{
			TimesPolled = 0;
			NumberOfTotalCycles++;
			if (ResetSequenceOnCycle_DefaultTrueIfMinEqualsMax)
			{
				SetUp();
			}
		}
		return num;
	}
}
