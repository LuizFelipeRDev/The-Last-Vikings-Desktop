namespace SEngine;

public class CrashLerper
{
	public float CurrentValue;

	public float TargetValue;

	private float Speed;

	private float Acceleration;

	public bool Active;

	public void SetCrashLerper(bool SetStartingPosition = true, float _Acceleration = 50f, float _StartValue = 0f, float _TargValue = 1f, float StartingSpeed = 0f)
	{
		Acceleration = _Acceleration;
		Speed = StartingSpeed;
		TargetValue = _TargValue;
		Speed = StartingSpeed;
		if (SetStartingPosition)
		{
			CurrentValue = _StartValue;
		}
		if (CurrentValue > TargetValue)
		{
			Acceleration = 0f - Acceleration;
		}
		Active = true;
	}

	public bool UpdateCrashLerper(float DeltaTime)
	{
		bool result = false;
		if (Active)
		{
			Speed += Acceleration * DeltaTime;
			CurrentValue += Speed * DeltaTime;
			if ((CurrentValue >= TargetValue && Speed > 0f) || (CurrentValue <= TargetValue && Speed < 0f))
			{
				Active = false;
				CurrentValue = TargetValue;
				result = true;
			}
		}
		return result;
	}
}
