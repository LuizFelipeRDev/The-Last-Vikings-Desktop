using System;
using System.Collections.Generic;
using TinyNiceVikings.BeachBattle.BattleSimulator;

namespace TinyNiceVikings.HeroInfo;

internal class HeroInfoPack
{
	public List<HeroSkillAndStats> heroskills;

	public GenericAttackUnit HeroAttackStatsMin;

	public GenericAttackUnit HeroAttackStatsMax;

	public int Rarity;

	public int DiscoveryTeir_WillNotAppearUntilMostOfTheHeroesInLowerTiers_HaveBeenDiscovered;

	public HeroInfoPack(int _Rarity, int _DiscoveryTeir_WillNotAppearUntilMostOfTheHeroesInLowerTiers_HaveBeenDiscovered, int EvaMin, int AtkMin, int CritMin, int EvaMax, int AtkMax, int CritMax)
	{
		DiscoveryTeir_WillNotAppearUntilMostOfTheHeroesInLowerTiers_HaveBeenDiscovered = _DiscoveryTeir_WillNotAppearUntilMostOfTheHeroesInLowerTiers_HaveBeenDiscovered;
		Rarity = _Rarity;
		heroskills = new List<HeroSkillAndStats>();
		HeroAttackStatsMin = new GenericAttackUnit();
		HeroAttackStatsMax = new GenericAttackUnit();
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			HeroAttackStatsMin.SetUp((float)Math.Ceiling((float)EvaMin * 10f), (float)Math.Ceiling((float)AtkMin * 10f), (float)Math.Ceiling((float)CritMin * 10f));
			HeroAttackStatsMax.SetUp((float)Math.Ceiling((float)EvaMax * 10f), (float)Math.Ceiling((float)AtkMax * 10f), (float)Math.Ceiling((float)CritMax * 10f));
		}
		else
		{
			HeroAttackStatsMin.SetUp(EvaMin, AtkMin, CritMin);
			HeroAttackStatsMax.SetUp(EvaMax, AtkMax, CritMax);
		}
	}

	public bool DoesHeroHaveThisSkill(HEROSKILL _heroskill, out float SkillValue)
	{
		SkillValue = 0f;
		bool result = false;
		for (int i = 0; i < heroskills.Count; i++)
		{
			if (heroskills[i].heroskill == _heroskill)
			{
				SkillValue = heroskills[i].SkillValue;
				result = true;
			}
		}
		return result;
	}
}
