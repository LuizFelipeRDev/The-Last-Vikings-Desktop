using System;

namespace SEngine;

public class SinOscillator
{
	public static float OscillateWithSin(ref float time, float speed, float DeltaTime)
	{
		float num = 0f;
		num = (float)Math.Sin(time * 2f * 3.14159f * speed);
		time += DeltaTime;
		return num;
	}
}
