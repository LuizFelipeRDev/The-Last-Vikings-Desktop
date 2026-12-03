using System;
using Microsoft.Xna.Framework;

namespace SEngine.Lerp;

public class DualPathLerper
{
	private Vector2 StartDirectionalVector;

	private float StartVectorVelocity;

	private float Dampening;

	private Vector2 NewTargetLocation;

	private float FullBlendTimeForNewVector;

	private float CurrentBlendTime_ForNewVector;

	private float BlendState;

	public Vector2 CurrentOffsetFromStart;

	private float TimeToFullyBlendCurves;

	private float Original_TimeToFullyBlendCurves;

	private float OriginalCurvePercent;

	private Vector2 CurrentUnalterredPosition;

	private SinCurveType sincurveforblend;

	public bool LerpIsComplete;

	public DualPathLerper(SinCurveType _sincurveforblend, float _FullBlendTime, float _TimeToFullyBlendCurves, Vector2 _StartPosition, Vector2 _StartDirectionalVector, float _StartVectorVelocityfloat, Vector2 _NewTargetLocation, float DampeningOnOriginalSPeed_GraterThanOne = 1f)
	{
		LerpIsComplete = false;
		FullBlendTimeForNewVector = _FullBlendTime;
		NewTargetLocation = _NewTargetLocation - _StartPosition;
		Dampening = 1f / DampeningOnOriginalSPeed_GraterThanOne;
		StartVectorVelocity = _StartVectorVelocityfloat;
		StartDirectionalVector = _StartDirectionalVector;
		OriginalCurvePercent = 1f;
		Original_TimeToFullyBlendCurves = _TimeToFullyBlendCurves;
		sincurveforblend = _sincurveforblend;
	}

	public void UpdateDualPathLerper(float DeltaTime)
	{
		if (LerpIsComplete)
		{
			return;
		}
		if (CurrentBlendTime_ForNewVector < FullBlendTimeForNewVector)
		{
			if (StartVectorVelocity != 0f && OriginalCurvePercent > 0f)
			{
				CurrentUnalterredPosition += StartDirectionalVector * (StartVectorVelocity * DeltaTime * OriginalCurvePercent);
				StartVectorVelocity *= Dampening;
				if (Math.Abs(StartVectorVelocity) < 0.001f)
				{
					StartVectorVelocity = 0f;
				}
			}
			CurrentBlendTime_ForNewVector += DeltaTime;
			float distanceThroughZeroToOne = CurrentBlendTime_ForNewVector / FullBlendTimeForNewVector;
			distanceThroughZeroToOne = SinCurves.GetCustomCurve(distanceThroughZeroToOne, sincurveforblend);
			CurrentOffsetFromStart = CurrentUnalterredPosition + (NewTargetLocation - CurrentUnalterredPosition) * distanceThroughZeroToOne;
		}
		if (CurrentBlendTime_ForNewVector >= FullBlendTimeForNewVector)
		{
			CurrentOffsetFromStart = NewTargetLocation;
			LerpIsComplete = true;
		}
		if (!LerpIsComplete)
		{
			if (TimeToFullyBlendCurves < Original_TimeToFullyBlendCurves)
			{
				TimeToFullyBlendCurves += DeltaTime;
				OriginalCurvePercent = 1f - TimeToFullyBlendCurves / Original_TimeToFullyBlendCurves;
			}
			else
			{
				OriginalCurvePercent = 0f;
			}
		}
	}
}
