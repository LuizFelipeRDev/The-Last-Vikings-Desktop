using System;
using SEngine.Lerp;

namespace SEngine.Objects;

public class RanomizedNoise
{
	private float MinTimeBeforeCycle;

	private float MaxTimeBeforeCycle;

	private float TargetValueMin;

	private float TargetValueMax;

	private float MinBlendTime;

	private float MaxBlendTime;

	private float LightningPeaxMin;

	private float LightningPeakMax;

	private bool UsingLightningMode;

	private float TimeToEvent;

	private TimeBasedLiniarLerp_UsedinCLR linearlerper;

	private bool DoNotMoveUntilReachingTarget;

	private TimeBasedSmoothedLerp timebasedSmoother;

	private bool UseLinearLerpNotSmoothed;

	public RanomizedNoise(float _MinTimeBeforeCycle, float _MaxTimeBeforeCycle, float _TargetValueMin, float _TargetValueMax, float _MinBlendTime, float _MaxBlendTime, Random Rnd, bool _DoNotMoveUntilReachingTarget = false, bool _UseLinearLerpNotSmoothed = true)
	{
		UseLinearLerpNotSmoothed = _UseLinearLerpNotSmoothed;
		MinTimeBeforeCycle = _MinTimeBeforeCycle;
		MaxTimeBeforeCycle = _MaxTimeBeforeCycle;
		TargetValueMin = _TargetValueMin;
		TargetValueMax = _TargetValueMax;
		MinBlendTime = _MinBlendTime;
		MaxBlendTime = _MaxBlendTime;
		UsingLightningMode = false;
		linearlerper = new TimeBasedLiniarLerp_UsedinCLR();
		linearlerper.SetValues(MathStuff.getRandomFloat(TargetValueMin, TargetValueMax, Rnd));
		DoNotMoveUntilReachingTarget = _DoNotMoveUntilReachingTarget;
		timebasedSmoother = new TimeBasedSmoothedLerp();
		timebasedSmoother.SetValues(MathStuff.getRandomFloat(TargetValueMin, TargetValueMax, Rnd));
	}

	public void SetLightningMode(float _LightnongPeakMin, float _LightnongPeakMax)
	{
		UsingLightningMode = true;
		LightningPeaxMin = _LightnongPeakMin;
		LightningPeakMax = _LightnongPeakMax;
	}

	private void SetUpNewBehacior(Random Rnd)
	{
		if (MaxTimeBeforeCycle > MinTimeBeforeCycle)
		{
			TimeToEvent = MathStuff.getRandomFloat(MinTimeBeforeCycle, MaxTimeBeforeCycle, Rnd);
		}
		else
		{
			TimeToEvent = MinTimeBeforeCycle;
		}
	}

	private void SetNewFadeTarget(Random Rnd)
	{
		if (UsingLightningMode)
		{
			linearlerper.SetValues(MathStuff.getRandomFloat(LightningPeaxMin, LightningPeakMax, Rnd));
		}
		linearlerper.SetValues(SetTargetObly: true, MathStuff.getRandomFloat(MinBlendTime, MaxBlendTime, Rnd), 0f, MathStuff.getRandomFloat(TargetValueMin, TargetValueMax, Rnd));
		if (!UseLinearLerpNotSmoothed)
		{
			timebasedSmoother.SetTimeBasedSmoothedLerp(MathStuff.getRandomFloat(MinBlendTime, MaxBlendTime, Rnd), CurveTypeForSinLerp.EaseInAndOut_Smooth, timebasedSmoother.Value, MathStuff.getRandomFloat(TargetValueMin, TargetValueMax, Rnd));
		}
	}

	public float UpdateRanomizedNoise(float DeltaTime, Random Rnd)
	{
		if (!UseLinearLerpNotSmoothed)
		{
			timebasedSmoother.UpdateTimeBasedSmoothedLerp(DeltaTime);
		}
		else
		{
			linearlerper.UpdateTimeBasedLinearLerp(DeltaTime);
		}
		if (DoNotMoveUntilReachingTarget)
		{
			bool flag = false;
			if (!UseLinearLerpNotSmoothed)
			{
				if (timebasedSmoother.Value == timebasedSmoother.TargetValue)
				{
					flag = true;
				}
			}
			else if (linearlerper.TargetValue == linearlerper.Value)
			{
				flag = true;
			}
			if (flag)
			{
				TimeToEvent -= DeltaTime;
				if (TimeToEvent <= 0f)
				{
					SetNewFadeTarget(Rnd);
					SetUpNewBehacior(Rnd);
				}
			}
		}
		else
		{
			TimeToEvent -= DeltaTime;
			if (TimeToEvent <= 0f)
			{
				SetNewFadeTarget(Rnd);
				SetUpNewBehacior(Rnd);
			}
		}
		if (!UseLinearLerpNotSmoothed)
		{
			return timebasedSmoother.Value;
		}
		return linearlerper.Value;
	}
}
