using Microsoft.Xna.Framework;

namespace SEngine.Lerp;

public class LerpHandler_Vector3
{
	private float LerpTimer;

	public float MultiplySpeed;

	public Vector3 Value;

	public Vector3 TargetValue;

	private Vector3 PerviousCheckValue;

	public float EaseOutSpeed;

	public float EaseInSpeed;

	public void SetLerp(bool SetStartingSize, Vector3 StartSize, Vector3 TargetSize, float SpeedMult, bool ForceResetSpeed = false)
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
		PerviousCheckValue = Value;
	}

	public bool UpdateLerpHandler(float DeltaTime)
	{
		bool result = false;
		if (TargetValue != Value)
		{
			LerpMath.LerpVector3(DeltaTime * MultiplySpeed, EaseInSpeed, EaseOutSpeed, ref LerpTimer, TargetValue, ref Value);
			if (PerviousCheckValue == Value)
			{
				if (DeltaTime > 0f && (TargetValue - Value).Length() < 1f)
				{
					Value = TargetValue;
				}
			}
			else
			{
				PerviousCheckValue = Value;
			}
		}
		else
		{
			result = true;
		}
		return result;
	}
}
