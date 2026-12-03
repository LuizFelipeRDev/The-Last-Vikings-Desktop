using System;
using Microsoft.Xna.Framework;

namespace SEngine.Objects;

public class SimpleSinJumpController_V2
{
	private Vector2 FinalLocation;

	private float TimerForSin;

	private float JumpHeight;

	private float Speed;

	public Vector2 JumpOffset;

	public void SetUpSimpleJumpWithNormalizedSpeed_AndMultipliedJumpArc(Vector2 TargetLocation, Vector2 StartPoint_UsedForMathNotFactoredIn, float Height, float _Speed, bool MultiplyHeightBySpeedForCoolerCurves = true)
	{
		JumpHeight = Height;
		TimerForSin = 0f;
		JumpOffset = Vector2.Zero;
		FinalLocation = TargetLocation - StartPoint_UsedForMathNotFactoredIn;
		Speed = _Speed / Math.Abs(FinalLocation.Length());
		if (MultiplyHeightBySpeedForCoolerCurves)
		{
			JumpHeight *= Math.Abs(FinalLocation.Length()) / _Speed * 30f;
		}
	}

	public void SetNewTargetLocation(Vector2 NewTargetLocation, float InterpolationMultiplierPerFrame)
	{
		_ = 0f;
		FinalLocation = NewTargetLocation;
	}

	public bool UpdateSimpleSinJumpController(float DeltaTime)
	{
		bool result = false;
		if ((double)TimerForSin < Math.PI)
		{
			TimerForSin += DeltaTime * Speed;
			float num = (float)Math.Sin(TimerForSin);
			JumpOffset = FinalLocation * (TimerForSin / 3.1415f);
			JumpOffset.Y += num * JumpHeight;
		}
		if ((double)TimerForSin > Math.PI)
		{
			JumpOffset = FinalLocation;
			result = true;
		}
		return result;
	}
}
