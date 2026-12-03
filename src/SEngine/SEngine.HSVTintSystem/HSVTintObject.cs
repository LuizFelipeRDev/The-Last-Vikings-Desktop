using System;
using Microsoft.Xna.Framework;

namespace SEngine.HSVTintSystem;

public class HSVTintObject
{
	public Vector2 MinMaxHue = Vector2.Zero;

	public Vector3 HSVValue = Vector3.Zero;

	public int HSVIndex;

	public Color HSVMinMaxIndexColor;

	public void FinalizeMinMaxIndex()
	{
		float num = MinMaxHue.X * 100f;
		float num2 = (num - (float)Math.Truncate(num)) * 100f;
		num2 = (float)Math.Truncate(num2);
		HSVMinMaxIndexColor = new Color(new Vector3((float)HSVIndex / 255f, num / 255f, num2 / 255f));
	}

	public void EmbedAlphaIntoColor(float inAlpha)
	{
		HSVMinMaxIndexColor.A = (byte)(inAlpha * 255f);
	}

	public void SetMinAndMaxColorRange(Vector3 inStartColor, Vector3 inEndColor)
	{
		MinMaxHue.X = GetHue(inStartColor);
		MinMaxHue.Y = GetHue(inEndColor);
	}

	public void SetFullRange()
	{
		MinMaxHue.X = 0f;
		MinMaxHue.Y = 1f;
	}

	public void SetMinAndMaxColorRange(int startX, int startY, int startZ, int endX, int endY, int endZ)
	{
		MinMaxHue.X = GetHue(startX, startY, startZ);
		MinMaxHue.Y = GetHue(endX, endY, endZ);
	}

	public static float GetHue(Vector3 inRGBClr)
	{
		float num = Math.Min(Math.Min(inRGBClr.X, inRGBClr.Y), inRGBClr.Z);
		float num2 = Math.Max(Math.Max(inRGBClr.X, inRGBClr.Y), inRGBClr.Z);
		float num3 = num2 - num;
		if (num == num2)
		{
			return 0f;
		}
		float num4 = 0f;
		num4 = ((num2 == inRGBClr.X) ? ((inRGBClr.Y - inRGBClr.Z) / num3) : ((num2 != inRGBClr.Y) ? (4f + (inRGBClr.X - inRGBClr.Y) / num3) : (2f + (inRGBClr.Z - inRGBClr.X) / num3)));
		num4 *= 60f;
		if (num4 < 0f)
		{
			num4 += 360f;
		}
		return num4 / 360f;
	}

	public static float GetHue(int red, int green, int blue)
	{
		float num = Math.Min(Math.Min(red, green), blue);
		float num2 = Math.Max(Math.Max(red, green), blue);
		if (num == num2)
		{
			return 0f;
		}
		float num3 = 0f;
		num3 = ((num2 == (float)red) ? ((float)(green - blue) / (num2 - num)) : ((num2 != (float)green) ? (4f + (float)(red - green) / (num2 - num)) : (2f + (float)(blue - red) / (num2 - num))));
		num3 *= 60f;
		if (num3 < 0f)
		{
			num3 += 360f;
		}
		return num3 / 360f;
	}
}
