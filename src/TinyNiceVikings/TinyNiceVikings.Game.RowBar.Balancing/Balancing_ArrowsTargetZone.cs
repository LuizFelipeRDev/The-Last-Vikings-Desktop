using TinyNiceVikings.Boats;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Game.RowBar.Balancing;

internal class Balancing_ArrowsTargetZone
{
	internal static bool WillThisHaveArrows(ref float ArrowWidth, BoatType boattype, BarGameplayProgressRecord progressrecord)
	{
		bool result = true;
		progressrecord.LastBigArrowDrop++;
		ArrowWidth = RowBarData.FullBarLength * RowBarData.BaseValueForArrows;
		if (progressrecord.LastBigArrowDrop > Game1.Rnd.Next(3, 6))
		{
			progressrecord.LastBigArrowDrop = 0;
			ArrowWidth = RowBarData.FullBarLength * RowBarData.BaseValueForBigArrows;
		}
		else if (HeroActiveSpecialsData.BiggerAmmoZone_PercentBigger > 0f)
		{
			ArrowWidth += ArrowWidth * (HeroActiveSpecialsData.BiggerAmmoZone_PercentBigger * 0.01f);
		}
		return result;
	}
}
