namespace SEngine.Lerp;

public class SpringLerp
{
	private float StartValue;

	private float OriginalSTartValue;

	private float TargetValue;

	private float TimeToFirstZero;

	private float DampeningTime;

	private float DampTimer;

	public float Value;

	private float Timer;

	private float PeakHeigh_MustBeNegative;

	private bool IsDampening;

	public bool ISAtive;

	private float DampenerTester;

	private float Bounces;

	private float Delay;

	private float BounceTimer;

	public SpringLerp(float _StartValue = -1f, float _TargetValue = 0f, float _TimeToFirstZero = 0.15f, float _DampeningTime = 0.7f, float _Bounces = 5f, float _PeakHeigh_MustBeNegative = -0.3f)
	{
		ISAtive = true;
		StartValue = _StartValue;
		Value = _StartValue;
		TimeToFirstZero = _TimeToFirstZero;
		TargetValue = _TargetValue;
		TimeToFirstZero = 1f / (_TimeToFirstZero * 4f);
		DampeningTime = 1f / _DampeningTime;
		IsDampening = false;
		DampTimer = 1f;
		Bounces = _Bounces;
		PeakHeigh_MustBeNegative = _PeakHeigh_MustBeNegative;
		OriginalSTartValue = _StartValue;
	}

	public void SetDelay(float _Delay)
	{
		Delay = _Delay;
	}

	public void SetComplete()
	{
		ISAtive = false;
		Value = TargetValue;
	}

	public bool IsComplete()
	{
		return !ISAtive;
	}

	public void UpdateSpringLerp(float DeltaTime)
	{
		if (!ISAtive)
		{
			return;
		}
		if (Delay > 0f)
		{
			Delay -= DeltaTime;
			return;
		}
		DampenerTester += DeltaTime;
		float num = 1f;
		if (IsDampening)
		{
			DampTimer -= DeltaTime * DampeningTime;
			if (DampTimer <= 0f)
			{
				ISAtive = false;
				Value = TargetValue;
				return;
			}
			num = SinCurves.GetEaseinCurveValue(DampTimer);
		}
		bool flag = Timer < 0.5f;
		float num2 = DeltaTime * TimeToFirstZero * (1f / DampTimer);
		Timer += num2;
		BounceTimer += num2;
		if (Timer >= 0.25f)
		{
			IsDampening = true;
		}
		bool flag2 = false;
		if (Timer > 1f)
		{
			flag2 = true;
			Timer -= 1f;
		}
		if (BounceTimer > 0.5f)
		{
			BounceTimer -= 0.5f;
			Bounces -= 1f;
		}
		if (Bounces <= 0f && !flag2 && ((flag && Timer >= 0.5f) || (!flag && Timer <= 0.5f)))
		{
			ISAtive = false;
			Value = TargetValue;
			return;
		}
		float customCurve_Zero_One_Zero = SinCurves.GetCustomCurve_Zero_One_Zero(Timer, SinCurveType.SmoothCurve);
		Value = StartValue + (TargetValue - StartValue) * customCurve_Zero_One_Zero * 2f;
		if (!IsDampening)
		{
			return;
		}
		float num3 = Value - TargetValue;
		num3 *= num;
		Value = TargetValue + num3;
		if (!(StartValue < PeakHeigh_MustBeNegative))
		{
			return;
		}
		if (flag2 || Timer > 0.5f)
		{
			StartValue = PeakHeigh_MustBeNegative;
			return;
		}
		float num4 = (Timer - 0.25f) * 4f;
		float num5 = (PeakHeigh_MustBeNegative - OriginalSTartValue) * 1f - num4;
		StartValue = PeakHeigh_MustBeNegative + num5;
		if (StartValue > PeakHeigh_MustBeNegative)
		{
			StartValue = PeakHeigh_MustBeNegative;
		}
	}
}
