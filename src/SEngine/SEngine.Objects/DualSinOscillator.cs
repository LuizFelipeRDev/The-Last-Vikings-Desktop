using System;
using Microsoft.Xna.Framework;

namespace SEngine.Objects;

public class DualSinOscillator
{
	private float YScale;

	private float XScale;

	private float XTimer;

	private float YTimer;

	private float XSpeed;

	private float YSpeed;

	public Vector2 CurrentOffset;

	public DualSinOscillator(float _XSpeed, float _YSpeed, float _XScale = 1f, float _YScale = 1f)
	{
		XSpeed = _XSpeed;
		YSpeed = _YSpeed;
		XScale = _XScale;
		YScale = _YScale;
	}

	public DualSinOscillator(float _XSpeedMin, float _XSpeedMax, float _YSpeedMin, float _YSpeedMax, float _XScale, float _YScale)
	{
		XSpeed = MathStuff.getRandomFloat(_XSpeedMin, _XSpeedMax);
		YSpeed = MathStuff.getRandomFloat(_YSpeedMin, _YSpeedMax);
		XScale = _XScale;
		YScale = _YScale;
	}

	public void SetRandomStart(Random Rnd)
	{
		YTimer = MathStuff.getRandomFloat(0f, 6.5f, Rnd);
		XTimer = MathStuff.getRandomFloat(0f, 6.5f, Rnd);
	}

	public void UpdateDualSinOscillator(float DeltaTime)
	{
		CurrentOffset.X = SinOscillator.OscillateWithSin(ref XTimer, XSpeed, DeltaTime) * XScale;
		CurrentOffset.Y = SinOscillator.OscillateWithSin(ref YTimer, YSpeed, DeltaTime) * YScale;
	}
}
