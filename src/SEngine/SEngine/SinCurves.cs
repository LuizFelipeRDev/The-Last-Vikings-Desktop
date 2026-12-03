using System;

namespace SEngine;

public class SinCurves
{
	public static float GetCustomCurve(float DistanceThroughZeroToOne, SinCurveType curveType)
	{
		float num = 0f;
		return curveType switch
		{
			SinCurveType.EaseIn => GetEaseinCurveValue(DistanceThroughZeroToOne), 
			SinCurveType.EaseInAndOut => GetEaseinAndOutCurveValue(DistanceThroughZeroToOne), 
			SinCurveType.EaseOut => GetEaseOutCurveValue(DistanceThroughZeroToOne), 
			SinCurveType.Special_ZeroOneZero => GetEaseOutCurveValue(DistanceThroughZeroToOne), 
			SinCurveType.Linear_NoCurve => DistanceThroughZeroToOne, 
			SinCurveType.Linear_WithEaseOutQuarter => GetLinear_WithEaseOutQuarter(DistanceThroughZeroToOne), 
			_ => num, 
		};
	}

	public static float GetWave_Zero_One_Zero(float DistanceThroughZeroToOne, WaveShape waveshape)
	{
		float num = DistanceThroughZeroToOne;
		switch (waveshape)
		{
		case WaveShape.Sin_AllSmooth:
			num = (float)Math.Sin((double)(num * 2f) * Math.PI + 4.71238898038469);
			num += 1f;
			num *= 0.5f;
			break;
		case WaveShape.Sin_PeakSmoothOnly:
			num = (float)Math.Sin((double)num * Math.PI);
			break;
		case WaveShape.Triangle:
			num *= 2f;
			if (num > 1f)
			{
				num = 2f - num;
			}
			break;
		case WaveShape.Triangle_WthEaseInandOut:
			throw new Exception("DIDNT CODE BECAUSE LAZY");
		}
		return num;
	}

	public static float GetCustomCurve_Zero_One_Zero(float DistanceThroughZeroToOne, SinCurveType curveType)
	{
		float num = 0f;
		if (DistanceThroughZeroToOne > 0.5f)
		{
			DistanceThroughZeroToOne -= 0.5f;
			DistanceThroughZeroToOne -= 0.5f;
		}
		return curveType switch
		{
			SinCurveType.EaseIn => GetEaseinCurveValue(DistanceThroughZeroToOne), 
			SinCurveType.EaseInAndOut => GetEaseinAndOutCurveValue(DistanceThroughZeroToOne), 
			SinCurveType.SmoothCurve => GetSmoothCurve(DistanceThroughZeroToOne), 
			SinCurveType.EaseOut => GetEaseOutCurveValue(DistanceThroughZeroToOne), 
			SinCurveType.Special_ZeroOneZero => GetEaseOutCurveValue(DistanceThroughZeroToOne), 
			SinCurveType.Linear_NoCurve => DistanceThroughZeroToOne, 
			SinCurveType.Linear_WithEaseOutQuarter => GetLinear_WithEaseOutQuarter(DistanceThroughZeroToOne), 
			_ => num, 
		};
	}

	public static float GetEaseOutCurveValue(float DistanceThroughZeroToOne)
	{
		return (float)Math.Sin(Math.PI * (double)DistanceThroughZeroToOne * 0.5);
	}

	public static float GetEaseinCurveValue(float DistanceThroughZeroToOne)
	{
		return 1f - (float)Math.Sin(Math.PI * (double)(0.5f - DistanceThroughZeroToOne * 0.5f));
	}

	internal static float GetLinear_WithEaseOutQuarter(float PercentThrough)
	{
		return LinearThenEaseOut(PercentThrough, 0.75f);
	}

	private static float GetRange(float LinearPercent)
	{
		return (float)(Math.PI / 2.0 * (double)LinearPercent);
	}

	private static float EaseInThenLinear(float ZeroToOne, float LinearPercent)
	{
		float num = 1f - LinearPercent;
		float range = GetRange(LinearPercent);
		float num2 = num + range;
		float num3 = 0f;
		num3 = ((!(ZeroToOne < num) && LinearPercent != 0f) ? ((ZeroToOne - num) / LinearPercent * range + num) : (GetEaseinCurveValue(ZeroToOne / num) * num));
		if (num3 < 0f)
		{
			num3 = 0f;
		}
		if (num3 > num2)
		{
			num3 = num2;
		}
		return num3 / num2;
	}

	private static float LinearThenEaseOut(float ZeroToOne, float LinearPercent)
	{
		float num = 1f - LinearPercent;
		float range = GetRange(LinearPercent);
		float num2 = num + range;
		float num3 = 0f;
		num3 = ((!(ZeroToOne <= LinearPercent) || LinearPercent == 0f) ? (GetEaseOutCurveValue((ZeroToOne - LinearPercent) / num) * num + range) : (ZeroToOne / LinearPercent * range));
		if (num3 < 0f)
		{
			num3 = 0f;
		}
		if (num3 > num2)
		{
			num3 = num2;
		}
		return num3 / num2;
	}

	public static float TranslateeroToOne_To0_1_0Smooth(float DistanceThroughZeroToOne)
	{
		if (DistanceThroughZeroToOne <= 0.5f)
		{
			DistanceThroughZeroToOne *= 2f;
		}
		else
		{
			DistanceThroughZeroToOne -= 0.5f;
			DistanceThroughZeroToOne = 1f - DistanceThroughZeroToOne * 2f;
		}
		return GetEaseinAndOutCurveValue(DistanceThroughZeroToOne);
	}

	public static float GetSmoothCurve(float DistanceThroughZeroToOne)
	{
		DistanceThroughZeroToOne *= 2f;
		DistanceThroughZeroToOne += 1f;
		float num = (float)Math.Cos(Math.PI * (double)DistanceThroughZeroToOne);
		num += 1f;
		return num * 0.5f;
	}

	public static float GetEaseinAndOutCurveValue(float DistanceThroughZeroToOne)
	{
		if (DistanceThroughZeroToOne < 0.5f)
		{
			float distanceThroughZeroToOne = DistanceThroughZeroToOne * 2f;
			return GetEaseinCurveValue(distanceThroughZeroToOne) * 0.5f;
		}
		float distanceThroughZeroToOne2 = DistanceThroughZeroToOne * 2f - 1f;
		float easeOutCurveValue = GetEaseOutCurveValue(distanceThroughZeroToOne2);
		easeOutCurveValue *= 0.5f;
		return easeOutCurveValue + 0.5f;
	}
}
