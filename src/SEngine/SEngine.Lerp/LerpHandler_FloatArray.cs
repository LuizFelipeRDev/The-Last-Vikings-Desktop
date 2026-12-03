namespace SEngine.Lerp;

public class LerpHandler_FloatArray
{
	public LerpHandler_Float[] arrayoflerpers;

	private float[] Delays;

	public LerpHandler_FloatArray(int NumberOfLerpers, float DelayBetweemStarts, float Start, float End, float Speed = 3f)
	{
		arrayoflerpers = new LerpHandler_Float[NumberOfLerpers];
		Delays = new float[NumberOfLerpers];
		for (int i = 0; i < NumberOfLerpers; i++)
		{
			Delays[i] = DelayBetweemStarts * (float)i;
			arrayoflerpers[i] = new LerpHandler_Float();
			arrayoflerpers[i].SetLerp(SetStartingSize: true, Start, End, Speed);
		}
	}

	public void ForceComplete()
	{
		for (int i = 0; i < arrayoflerpers.Length; i++)
		{
			arrayoflerpers[i].SetLerp(SetStartingSize: true, arrayoflerpers[i].TargetValue, arrayoflerpers[i].TargetValue, 3f);
		}
	}

	public void LerpOff(float DelayBetweenEach, int HoldThisButton = -1, float HoldThisForThisLong = -1f, float Target = 1f, float SpeedOff = 3.5f)
	{
		int num = 0;
		for (int i = 0; i < arrayoflerpers.Length; i++)
		{
			arrayoflerpers[i].SetLerp(SetStartingSize: false, 0f, Target, SpeedOff, ForceResetSpeed: true);
			if (HoldThisButton != i)
			{
				arrayoflerpers[i].Delay = (float)num * DelayBetweenEach;
				num++;
			}
			else
			{
				arrayoflerpers[i].Delay = HoldThisForThisLong;
			}
		}
	}

	public bool IsComplete()
	{
		bool result = true;
		for (int i = 0; i < arrayoflerpers.Length; i++)
		{
			if (arrayoflerpers[i].TargetValue != arrayoflerpers[i].Value)
			{
				result = false;
			}
		}
		return result;
	}

	public void UpdateArrayLerpers(float DeltaTime)
	{
		for (int i = 0; i < arrayoflerpers.Length; i++)
		{
			if (Delays[i] <= 0f)
			{
				arrayoflerpers[i].UpdateLerpHandler(DeltaTime);
			}
			else
			{
				Delays[i] -= DeltaTime;
			}
		}
	}
}
