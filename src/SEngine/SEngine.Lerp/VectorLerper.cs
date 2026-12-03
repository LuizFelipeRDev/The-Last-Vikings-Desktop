using Microsoft.Xna.Framework;

namespace SEngine.Lerp;

public class VectorLerper
{
	private float LerpTimer;

	public float MultiplySpeed;

	public Vector2 Value;

	public Vector2 TargetValue;

	public float EaseOutSpeed;

	public float EaseInSpeed;

	public void SetLerp(bool SetStartingSize, Vector2 StartSize, Vector2 TargetSize, float SpeedMult, bool ForceResetSpeed = false)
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

	public bool UpdateLerpHandler(float DeltaTime)
	{
		bool result = false;
		if (TargetValue != Value)
		{
			LerpMath.LerpVector(DeltaTime * MultiplySpeed, EaseInSpeed, EaseOutSpeed, ref LerpTimer, TargetValue, ref Value);
		}
		else
		{
			result = true;
		}
		return result;
	}
}
