namespace SEngine.Input;

internal class RumbleCurve
{
	public bool Active;

	private float Timer;

	private float StartTime;

	private float StartRightMotor;

	private float StarteRightMotor;

	public float LeftHandMult;

	public float RightHandMult;

	public void BeginRumble(float IntensityL, float IntensityR, float TimeForRumble, float _LeftHandMult = 1f, float _RightHandMult = 1f)
	{
		Timer = TimeForRumble;
		StartTime = TimeForRumble;
		Active = true;
		StartRightMotor = IntensityR;
		StarteRightMotor = IntensityR;
		LeftHandMult = _LeftHandMult;
		RightHandMult = _RightHandMult;
	}

	public void UpdateRumbleCurve(ref float IntensityL, ref float IntensityR, float DeltaTime)
	{
		if (!Active || !(Timer > 0f))
		{
			return;
		}
		Timer -= DeltaTime;
		if (Timer <= 0f)
		{
			Active = false;
			return;
		}
		float num = Timer / StartTime;
		IntensityL += StartRightMotor * num;
		IntensityR += StarteRightMotor * num;
		if (IntensityL > 1f)
		{
			IntensityL = 1f;
		}
		if (IntensityR > 1f)
		{
			IntensityR = 1f;
		}
	}
}
