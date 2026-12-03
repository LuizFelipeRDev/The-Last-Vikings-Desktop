using System;
using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Game;

internal class SpecialMathHelpers
{
	public static Vector2 UNIT_VEC = new Vector2(1f, 0f);

	public static float LerpInSpecialFrame(float t, float r, float s, float src, float dest)
	{
		float num = s - r;
		return (s - t) / num * src + (t - r) / num * dest;
	}

	public static float ClampBetweenValues(float min, float max, float value)
	{
		return Math.Max(Math.Min(value, max), min);
	}

	public static void RotateVector(ref Vector2 vec, float angleInRad)
	{
		float num = (float)Math.Cos(angleInRad);
		float num2 = (float)Math.Sin(angleInRad);
		float x = vec.X;
		float y = vec.Y;
		vec.X = x * num - y * num2;
		vec.Y = x * num2 + y * num;
	}

	public static float GetRadianFromDirectionalVector(Vector2 vec)
	{
		return (float)Math.Atan2(vec.Y, vec.X);
	}
}
