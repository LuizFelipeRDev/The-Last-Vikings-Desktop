namespace SEngine.Lerp;

public class TimeBasedLiniarLerp_UsedinCLR
{
	public float TargetValue;

	public float Value;

	private float BlendTime;

	public void SetValues(bool SetTargetObly, float _BlendTime, float StartValue, float EndValue)
	{
		TargetValue = EndValue;
		if (!SetTargetObly)
		{
			Value = StartValue;
		}
		BlendTime = _BlendTime;
	}

	public void SetValues(float _Value)
	{
		TargetValue = _Value;
		Value = _Value;
	}

	public void UpdateTimeBasedLinearLerp(float DeltaTime)
	{
		if (Value != TargetValue)
		{
			Value += (TargetValue - Value) / BlendTime * DeltaTime;
			BlendTime -= DeltaTime;
			if (BlendTime < 0f)
			{
				BlendTime = 0f;
				Value = TargetValue;
			}
		}
	}
}
