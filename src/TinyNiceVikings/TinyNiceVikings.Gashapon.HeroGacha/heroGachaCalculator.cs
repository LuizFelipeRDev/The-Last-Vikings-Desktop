using System.Collections.Generic;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Gashapon.HeroGacha;

internal class heroGachaCalculator
{
	private static HeroLocations herolocations;

	private static HSData hsdata;

	internal static List<HEROTYPE> GetAllheroesFromThisTown(TownName townname, int Wave)
	{
		if (herolocations == null)
		{
			herolocations = new HeroLocations();
		}
		return herolocations.getallheroesForThisTown(townname, Wave);
	}

	internal static HEROTYPE GetTypeOfHeroForThisBeach(TownName townname, Player player, int Wave, out bool IsHeroStone, out int HeroStones)
	{
		HeroStones = 0;
		IsHeroStone = false;
		HEROTYPE hEROTYPE = HEROTYPE.None;
		if (!FlagSettings.SkipTutorial)
		{
			if (player.stats.TotalRaidsAttempted < 2)
			{
				return hEROTYPE;
			}
			if (player.stats.TotalRaidsAttempted == 2)
			{
				return hEROTYPE;
			}
		}
		if (herolocations == null)
		{
			herolocations = new HeroLocations();
		}
		bool flag = false;
		if (FlagSettings.IgnoreReplenshmentOfTownForHeroFinding)
		{
		}
		if (Game1.Rnd.Next(0, 2) == 0)
		{
			flag = true;
		}
		if (!Game1.IsPlayingLandBattle || Game1.gamestate != GameState.LandBattle)
		{
			flag = false;
		}
		if (flag)
		{
			int herosForGacha = herolocations.GetHerosForGacha(townname, Wave);
			if (herosForGacha == -1 || herosForGacha > 90)
			{
				hEROTYPE = HEROTYPE.None;
				flag = false;
			}
			else
			{
				flag = true;
				hEROTYPE = (HEROTYPE)herosForGacha;
			}
			if (hEROTYPE != HEROTYPE.None && player.herostatusinfo.herostatuses[(int)hEROTYPE].Getherocollectedstatus() != HeroCollectedState.NeverBeenFound)
			{
				IsHeroStone = true;
				if (hsdata == null)
				{
					hsdata = new HSData();
				}
				HeroStones = hsdata.GetHSDropforHero(hEROTYPE, 0, 0, DropLocation.LandBattle_Default);
			}
		}
		return hEROTYPE;
	}
}
