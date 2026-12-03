using System;

namespace SEngine.Objects;

public class SinSocillator
{
	private float XScale;

	private float XTimer;

	private float XSpeed;

	public float CurrentOffset;

	public SinSocillator(float _XSpeed, float _XScale = 1f)
	{
		XSpeed = _XSpeed;
		XScale = _XScale;
	}

	public void SetRandomStart(Random Rnd)
	{
		XTimer = MathStuff.getRandomFloat(0f, 6.5f, Rnd);
	}

	public void UpdateSinOscillator(float DeltaTime)
	{
		CurrentOffset = SinOscillator.OscillateWithSin(ref XTimer, XSpeed, DeltaTime) * XScale;
	}
}
