using System;
using TinyNiceVikings.Boats;

namespace TinyNiceVikings.Game.RowBar.Balancing;

internal class Balancing_NormalTargetZone
{
	internal static float GetWidthForNormalTargtZone(BoatType boattype, BarGameplayProgressRecord progressrecord)
	{
		float num = RowBarData.FullBarLength * RowBarData.BaseValueForNormal;
		if (progressrecord.ConsecutiveMisses > 1)
		{
			num += RowBarData.FullBarLength * RowBarData.BaseValueForNormal * Math.Min(1f, ((float)progressrecord.ConsecutiveMisses - 1f) * 0.1f);
		}
		return num;
	}
}
