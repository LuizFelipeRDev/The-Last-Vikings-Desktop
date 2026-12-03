using TinyNiceVikings.Boats;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Game.RowBar.Balancing;

internal class Balancing_HeroSpecialsZone
{
	internal static bool WillThisBarHaveAHeroSpecial(ref float SpecialWidth, BoatType boattype, BarGameplayProgressRecord progressrecord, out TargetZone targetzone)
	{
		bool result = false;
		targetzone = TargetZone.None;
		if (HeroActiveSpecialsData.TeleportToNextCity_ChanceOf > 0 && Game1.Rnd.Next(0, 100) < HeroActiveSpecialsData.TeleportToNextCity_ChanceOf)
		{
			targetzone = TargetZone.HeroSpecial_TeleportToNextCity;
			result = true;
		}
		if (HeroActiveSpecialsData.heroSpecial_MerchantSUpport_Barry__SWEEP > 0 && Game1.Rnd.Next(0, 100) < HeroActiveSpecialsData.heroSpecial_MerchantSUpport_Barry__SWEEP)
		{
			targetzone = TargetZone.HeroSpecial_TeleportToNextCity;
			result = true;
		}
		if (HeroActiveSpecialsData.heroSpecialThorLigthning > 0 && Game1.Rnd.Next(0, 100) < HeroActiveSpecialsData.heroSpecialThorLigthning)
		{
			targetzone = TargetZone.HeroSpecial_TeleportToNextCity;
			result = true;
		}
		if (targetzone != TargetZone.None && SpecialWidth == 0f)
		{
			SpecialWidth = RowBarData.FullBarLength * 0.05f;
		}
		return result;
	}
}
