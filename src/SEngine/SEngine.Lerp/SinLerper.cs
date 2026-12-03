namespace SEngine.Lerp;

public class SinLerper
{
	private SinCurveType curvetype;

	private float TimeToLerp;

	private float StartValue;

	public float TargetValue;

	private float Timer;

	public float CurrentValue;

	public bool IsComplete;

	private float Multiplier;

	private float Delay;

	public void SetLerp(SinCurveType _curvetype, float _TimeToLerp, float _StartValue, float _TargetValue, bool MakeTimeCorect = false)
	{
		curvetype = _curvetype;
		TimeToLerp = _TimeToLerp;
		StartValue = _StartValue;
		TargetValue = _TargetValue;
		IsComplete = false;
		if (TimeToLerp == 0f)
		{
			IsComplete = true;
			CurrentValue = TargetValue;
		}
		else
		{
			CurrentValue = StartValue;
			Timer = 0f;
		}
		Multiplier = 0f;
		if (MakeTimeCorect && TimeToLerp < 1f && TimeToLerp > 0f)
		{
			Multiplier = 1f / TimeToLerp;
		}
	}

	public void AutoComplete()
	{
		CurrentValue = TargetValue;
		IsComplete = true;
		IsComplete = true;
	}

	public void SetDelay(float _Delay)
	{
		Delay = _Delay;
	}

	public void UpdateSinLerper(float DeltaTime)
	{
		if (Delay > 0f)
		{
			Delay -= DeltaTime;
		}
		else if (!IsComplete)
		{
			if (Multiplier > 0f)
			{
				Timer += DeltaTime * Multiplier;
			}
			else
			{
				Timer += DeltaTime / TimeToLerp;
			}
			if (Timer < 1f)
			{
				CurrentValue = StartValue + (TargetValue - StartValue) * SinCurves.GetCustomCurve(Timer, curvetype);
				return;
			}
			CurrentValue = TargetValue;
			IsComplete = true;
		}
	}
}
