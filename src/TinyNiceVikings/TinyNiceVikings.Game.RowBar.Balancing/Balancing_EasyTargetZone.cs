using TinyNiceVikings.Boats;

namespace TinyNiceVikings.Game.RowBar.Balancing;

internal class Balancing_EasyTargetZone
{
	internal static bool WillThisHaveAnEasy(ref float PerfectWidth, BoatType boattype, BarGameplayProgressRecord progressrecord)
	{
		bool result = false;
		if (progressrecord.TotalStrokes > 100)
		{
			if (Game1.Rnd.Next(0, 25) == 0)
			{
				result = true;
			}
		}
		else if (progressrecord.TotalStrokes > 80)
		{
			if (progressrecord.TotalStrokes % 6 == 0)
			{
				result = true;
			}
		}
		else if (progressrecord.TotalStrokes > 50)
		{
			if (progressrecord.TotalStrokes % 4 == 0)
			{
				result = true;
			}
		}
		else if (progressrecord.TotalStrokes > 20)
		{
			if (progressrecord.TotalStrokes % 3 == 0)
			{
				result = true;
			}
		}
		else if (progressrecord.TotalStrokes % 2 == 0)
		{
			result = true;
		}
		PerfectWidth = RowBarData.FullBarLength * RowBarData.BaseValueForEasy;
		return result;
	}
}
