using System.Collections.Generic;

namespace TinyNiceVikings;

internal class CurveContainer
{
	internal static int MaxBuildingsInCurve = 99999;

	private List<Curve> curves;

	public CurveContainer()
	{
		curves = new List<Curve>();
	}

	private void TryToAddCurve(int CurveValue, ref int ArrayIndex)
	{
		bool flag = false;
		for (int i = 0; i < curves.Count; i++)
		{
			if (curves[i].CurveValue == CurveValue && !flag)
			{
				flag = true;
				ArrayIndex = i;
			}
		}
		if (!flag)
		{
			Curve item = new Curve(CurveValue);
			curves.Add(item);
			ArrayIndex = curves.Count - 1;
		}
	}

	public ulong GetCost(int BuldingsPurcahsedSoFar, int CurveValue, ulong BaseCost)
	{
		int ArrayIndex = 0;
		TryToAddCurve(CurveValue, ref ArrayIndex);
		try
		{
			if (BuldingsPurcahsedSoFar < MaxBuildingsInCurve)
			{
				bool GetAsuLong;
				double value = curves[ArrayIndex].GetValue(BuldingsPurcahsedSoFar, out GetAsuLong);
				if (!GetAsuLong)
				{
					double num = (double)BaseCost * value;
					return (ulong)num;
				}
				return BaseCost * curves[ArrayIndex].GetValueAsuLong(BuldingsPurcahsedSoFar);
			}
			bool GetAsuLong2;
			ulong num2 = (ulong)((double)BaseCost * curves[ArrayIndex].GetValue(MaxBuildingsInCurve - 1, out GetAsuLong2));
			if (GetAsuLong2)
			{
				return BaseCost * curves[ArrayIndex].GetValueAsuLong(MaxBuildingsInCurve - 1);
			}
			if (num2 == 0)
			{
				num2 = 18446744073709551615uL;
			}
			return num2;
		}
		catch
		{
			return 18446744073709551615uL;
		}
	}
}
