using System;
using Microsoft.Xna.Framework;

namespace SEngine;

public class LerpMath
{
	private static Vector2 vTargetValue;

	private static Vector2 vThisValue;

	public static void LerpFloat(float DeltaTime, float EaseOutSpeed, float EaseInSpeed, ref float LerpTimer, float TargetValue, ref float Value)
	{
		vTargetValue.X = TargetValue;
		vTargetValue.Y = 0f;
		vThisValue.X = Value;
		vThisValue.Y = 0f;
		LerpVector(DeltaTime, EaseOutSpeed, EaseInSpeed, ref LerpTimer, vTargetValue, ref vThisValue);
		Value = vThisValue.X;
	}

	public static void LerpVector(float DeltaTime, float EaseOutSpeed, float EaseInSpeed, ref float LerpTimer, Vector2 vTargetLocation, ref Vector2 vLocation)
	{
		Vector3 vLocation2 = new Vector3(vLocation.X, vLocation.Y, 0f);
		LerpVector3(DeltaTime, EaseOutSpeed, EaseInSpeed, ref LerpTimer, new Vector3(vTargetLocation.X, vTargetLocation.Y, 0f), ref vLocation2);
		vLocation = new Vector2(vLocation2.X, vLocation2.Y);
	}

	public static void LinearLerpVector(float DeltaTime, ref float LerpTimer, float TimeLerpShouldTake, ref Vector2 location, Vector2 TargetLocation)
	{
		float num = TimeLerpShouldTake - LerpTimer;
		num = DeltaTime / num;
		num = Math.Min(num, 1f);
		location += (TargetLocation - location) * num;
		LerpTimer += DeltaTime;
		if (TargetLocation == location)
		{
			LerpTimer = 0f;
		}
	}

	public static void LerpVector3_smoothed(float DeltaTime, float TotalLerpTime, Vector3 TotalDistance, ref float LerpTimer, ref float LerpModifierValue_startatzero, Vector3 vTargetLocation, ref Vector3 vLocation)
	{
		LerpTimer += DeltaTime / TotalLerpTime;
		float num = LerpTimer;
		if (LerpTimer > 0.5f)
		{
			num = LerpTimer - 0.5f;
		}
	}

	public static void LerpVector3(float DeltaTime, float EaseOutSpeed, float EaseInSpeed, ref float LerpTimer, Vector3 vTargetLocation, ref Vector3 vLocation)
	{
		float num = 0.001f;
		if (EaseInSpeed == 0f)
		{
			LerpTimer = 1f;
		}
		else
		{
			LerpTimer += DeltaTime / EaseInSpeed;
			LerpTimer = MathHelper.Clamp(LerpTimer, 0.05f, 1f);
		}
		if (vLocation != vTargetLocation)
		{
			vLocation += (vTargetLocation - vLocation) * Math.Min(EaseOutSpeed * DeltaTime * 30f * LerpTimer, 1f);
			if (Math.Abs(vLocation.X - vTargetLocation.X) < num)
			{
				vLocation.X = vTargetLocation.X;
			}
			if (Math.Abs(vLocation.Y - vTargetLocation.Y) < num)
			{
				vLocation.Y = vTargetLocation.Y;
			}
			if (Math.Abs(vLocation.Z - vTargetLocation.Z) < num)
			{
				vLocation.Z = vTargetLocation.Z;
			}
		}
	}
}
