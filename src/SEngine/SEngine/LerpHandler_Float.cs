namespace SEngine;

public class LerpHandler_Float
{
	private float LerpTimer;

	public float MultiplySpeed;

	public float Value;

	public float TargetValue;

	public float EaseOutSpeed;

	public float EaseInSpeed;

	public float Delay;

	public void SetLerp(bool SetStartingSize, float StartSize, float TargetSize, float SpeedMult, bool ForceResetSpeed = false)
	{
		if (TargetSize != TargetValue || ForceResetSpeed)
		{
			LerpTimer = 0f;
		}
		MultiplySpeed = SpeedMult;
		TargetValue = TargetSize;
		if (SetStartingSize)
		{
			Value = StartSize;
		}
		EaseOutSpeed = 0.5f;
		EaseInSpeed = 0.5f;
	}

	public void SetDelay(float _Delay)
	{
		Delay = _Delay;
	}

	public bool IsComplete()
	{
		return TargetValue == Value;
	}

	public bool UpdateLerpHandler(float DeltaTime)
	{
		bool result = false;
		if (Delay > 0f)
		{
			Delay -= DeltaTime;
		}
		else if (TargetValue != Value)
		{
			LerpMath.LerpFloat(DeltaTime * MultiplySpeed, EaseInSpeed, EaseOutSpeed, ref LerpTimer, TargetValue, ref Value);
		}
		else
		{
			result = true;
		}
		return result;
	}
}
