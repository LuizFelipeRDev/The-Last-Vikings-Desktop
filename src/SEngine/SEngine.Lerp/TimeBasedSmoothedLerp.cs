namespace SEngine.Lerp;

internal class TimeBasedSmoothedLerp
{
	private float PercentThrough;

	private float TimeForLerp;

	private CurveTypeForSinLerp curvetype;

	private float StartValue;

	public float TargetValue;

	private float Speed;

	public float Value;

	public void SetValues(float ValueToHardSet)
	{
		StartValue = ValueToHardSet;
		TargetValue = ValueToHardSet;
	}

	public void SetTimeBasedSmoothedLerp(float _TimeForLerp, CurveTypeForSinLerp _curvetype, float _StartValue, float _TargetValue)
	{
		PercentThrough = 0f;
		TimeForLerp = _TimeForLerp;
		curvetype = _curvetype;
		StartValue = _StartValue;
		TargetValue = _TargetValue;
		if (TimeForLerp > 0f)
		{
			Speed = 1f / TimeForLerp;
		}
		else
		{
			Speed = 1E+09f;
		}
		Value = StartValue;
	}

	public void UpdateTimeBasedSmoothedLerp(float DeltaTime)
	{
		if (!(PercentThrough < 1f))
		{
			return;
		}
		PercentThrough += DeltaTime * Speed;
		if (PercentThrough < 1f)
		{
			switch (curvetype)
			{
			case CurveTypeForSinLerp.EaseIn:
				Value = StartValue + SinCurves.GetEaseinCurveValue(PercentThrough) * (TargetValue - StartValue);
				break;
			case CurveTypeForSinLerp.EaseOut:
				Value = StartValue + SinCurves.GetEaseOutCurveValue(PercentThrough) * (TargetValue - StartValue);
				break;
			case CurveTypeForSinLerp.EaseInAndOut_Smooth:
				Value = StartValue + SinCurves.GetEaseinAndOutCurveValue(PercentThrough) * (TargetValue - StartValue);
				break;
			}
		}
		if (PercentThrough >= 1f)
		{
			Value = TargetValue;
		}
	}
}
