using System;
using Microsoft.Xna.Framework;

namespace SEngine.Lerp;

public class RadialSprialController
{
	private Vector2 OriginForSpin;

	public RadialObject[] RadialObjects;

	private float Radius;

	private float RotationSpeed;

	private float LerpTimerForSpeed;

	private float TargetSpeed;

	private float SpeedTransitionRate;

	private float LerpTimerFor_Radius;

	private float TargetRadius;

	private float DIstanceTransitionRate;

	public void CreateEvenlySpacedRadialController(int NumberOfThings, Vector2 _OriginForSpin, float _FullCircleRotationTime, float _Radius)
	{
		SpeedTransitionRate = 1f;
		DIstanceTransitionRate = 1f;
		OriginForSpin = _OriginForSpin;
		RadialObjects = new RadialObject[NumberOfThings];
		float num = (float)Math.PI * 2f / (float)NumberOfThings;
		float num2 = 0f;
		RotationSpeed = (float)Math.PI * 2f * _FullCircleRotationTime;
		TargetSpeed = RotationSpeed;
		Radius = _Radius;
		TargetRadius = Radius;
		for (int i = 0; i < RadialObjects.Length; i++)
		{
			RadialObjects[i] = new RadialObject();
			RadialObjects[i].SetUpRadialObject(OriginForSpin, num2, Radius);
			num2 += num;
		}
	}

	public float GetRotationSpeed()
	{
		return RotationSpeed;
	}

	public void SetNewRadius(float NewRadius, float TransitionSpeed)
	{
		if (TargetRadius == Radius && NewRadius != TargetRadius)
		{
			LerpTimerFor_Radius = 0f;
		}
		TargetRadius = NewRadius;
		DIstanceTransitionRate = TransitionSpeed;
	}

	public void SetNewSpeed(float NewTimePerRotation, float TrasitionSpeed)
	{
		if (TrasitionSpeed == -1f)
		{
			TargetSpeed = NewTimePerRotation;
			RotationSpeed = NewTimePerRotation;
			return;
		}
		float num = (float)Math.PI * 2f * NewTimePerRotation;
		if (TargetSpeed == RotationSpeed && TargetSpeed != num)
		{
			LerpTimerForSpeed = 0f;
		}
	}

	public bool AreLerpsComplete()
	{
		bool result = false;
		if (TargetSpeed == RotationSpeed && TargetRadius == Radius)
		{
			result = true;
		}
		return result;
	}

	public void UpdateRadialController(float DeltaTime)
	{
		for (int i = 0; i < RadialObjects.Length; i++)
		{
			RadialObjects[i].AngleInRadians += RotationSpeed * DeltaTime;
			RadialObjects[i].Radius = Radius;
			RadialObjects[i].UpdatePosition();
		}
		if (TargetSpeed != RotationSpeed)
		{
			LerpFloat(DeltaTime * SpeedTransitionRate, 0.5f, 0.5f, ref LerpTimerForSpeed, TargetSpeed, ref RotationSpeed);
		}
		if (Radius != TargetRadius)
		{
			LerpFloat(DeltaTime * DIstanceTransitionRate, 0.5f, 0.5f, ref LerpTimerForSpeed, TargetRadius, ref Radius);
		}
	}

	public static void LerpFloat(float DeltaTime, float EaseOutSpeed, float EaseInSpeed, ref float LerpTimer, float TargetValue, ref float Value)
	{
		Vector2 vTargetLocation = new Vector2(TargetValue, 0f);
		Vector2 vLocation = new Vector2(Value, 0f);
		LerpVector(DeltaTime, EaseOutSpeed, EaseInSpeed, ref LerpTimer, vTargetLocation, ref vLocation);
		Value = vLocation.X;
	}

	public static void LerpVector(float DeltaTime, float EaseOutSpeed, float EaseInSpeed, ref float LerpTimer, Vector2 vTargetLocation, ref Vector2 vLocation)
	{
		Vector3 vLocation2 = new Vector3(vLocation.X, vLocation.Y, 0f);
		LerpVector3(DeltaTime, EaseOutSpeed, EaseInSpeed, ref LerpTimer, new Vector3(vTargetLocation.X, vTargetLocation.Y, 0f), ref vLocation2);
		vLocation = new Vector2(vLocation2.X, vLocation2.Y);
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
