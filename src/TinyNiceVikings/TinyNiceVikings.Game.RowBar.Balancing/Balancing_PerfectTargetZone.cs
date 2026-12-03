using TinyNiceVikings.Boats;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Game.RowBar.Balancing;

internal class Balancing_PerfectTargetZone
{
	internal static bool WillThisHavePerfect(ref float PerfectWidth, BoatType boattype, BarGameplayProgressRecord progressrecord)
	{
		bool result = true;
		if (progressrecord.BlockPrfectsForThisLong > 0 || progressrecord.TotalStrokes < 5)
		{
			result = false;
			PerfectWidth = 0f;
		}
		else
		{
			PerfectWidth = RowBarData.FullBarLength * RowBarData.BaseValueForPerfect;
			if (progressrecord.ConsecutivePerfects > 3)
			{
				PerfectWidth *= 0.3f;
			}
			else if (progressrecord.ConsecutivePerfects > 2)
			{
				PerfectWidth *= 0.5f;
			}
			else if (progressrecord.ConsecutivePerfects > 1)
			{
				PerfectWidth *= 0.75f;
			}
			else if (progressrecord.ConsecutivePerfects > 0)
			{
				PerfectWidth *= 0.85f;
			}
			else if (HeroActiveSpecialsData.BiggerBoostZone_PercentBigger > 0f)
			{
				PerfectWidth += PerfectWidth * (HeroActiveSpecialsData.BiggerBoostZone_PercentBigger * 0.01f);
			}
		}
		return result;
	}
}
