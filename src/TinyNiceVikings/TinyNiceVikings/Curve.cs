using System.Collections.Generic;

namespace TinyNiceVikings;

internal class Curve
{
	public int CurveValue;

	private decimal baseMultiplier;

	private List<CurveEntry> curveentries;

	public Curve(int _CurveValue)
	{
		CurveValue = _CurveValue;
		curveentries = new List<CurveEntry>();
		double num = (float)CurveValue * 0.01f;
		double num2 = 1.0;
		for (int i = 0; i < CurveContainer.MaxBuildingsInCurve; i++)
		{
			CurveEntry item = new CurveEntry
			{
				ThisCurveValue = num2,
				ThisCurveRoundedValue = (ulong)num2
			};
			num2 *= num;
			curveentries.Add(item);
		}
	}

	public double GetValue(int CurveIndex, out bool GetAsuLong)
	{
		GetAsuLong = false;
		double thisCurveValue = curveentries[CurveIndex].ThisCurveValue;
		ulong thisCurveRoundedValue = curveentries[CurveIndex].ThisCurveRoundedValue;
		if (thisCurveRoundedValue > 1000)
		{
			GetAsuLong = true;
		}
		return thisCurveValue;
	}

	public ulong GetValueAsuLong(int CurveIndex)
	{
		return curveentries[CurveIndex].ThisCurveRoundedValue;
	}
}
