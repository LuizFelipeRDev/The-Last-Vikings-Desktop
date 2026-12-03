using System.Collections.Generic;
using TinyNiceVikings.HeroInfo.Locations;

namespace TinyNiceVikings.HeroInfo;

internal class HeroesPerTown
{
	public List<HeroInfoForThisEntry> HerosInThisTown;

	public HeroesPerTown()
	{
		HerosInThisTown = new List<HeroInfoForThisEntry>();
	}

	public HEROTYPE GetHero(int Wave)
	{
		HEROTYPE result = HEROTYPE.None;
		if (1 == 0)
		{
			int num = 0;
			List<int> list = new List<int>();
			if (HerosInThisTown.Count > 0)
			{
				for (int i = 0; i < HerosInThisTown.Count; i++)
				{
					if (Wave >= HerosInThisTown[i].StartingWave && (Wave < HerosInThisTown[i].EndingWave || HerosInThisTown[i].EndingWave == -1))
					{
						list.Add(i);
						num += HerosInThisTown[i].WeightIAgainstOtherHeros;
					}
				}
				int num2 = 0;
				if (num > 0)
				{
					int num3 = -1;
					num2 = Game1.Rnd.Next(0, num);
					bool flag = false;
					for (int j = 0; j < list.Count; j++)
					{
						if (flag)
						{
							continue;
						}
						num2 -= HerosInThisTown[list[j]].WeightIAgainstOtherHeros;
						if (num2 <= 0)
						{
							flag = true;
							if (Game1.Rnd.Next(0, 100) < HerosInThisTown[list[j]].Rarity)
							{
								result = (HEROTYPE)HerosInThisTown[list[j]].HeroIndexeFoundInThisTown;
								num3 = list[j];
							}
						}
					}
				}
			}
		}
		else
		{
			List<int> list2 = new List<int>();
			if (HerosInThisTown.Count > 0)
			{
				for (int k = 0; k < HerosInThisTown.Count; k++)
				{
					if (Wave >= HerosInThisTown[k].StartingWave && (Wave < HerosInThisTown[k].EndingWave || HerosInThisTown[k].EndingWave == -1))
					{
						list2.Add(k);
					}
				}
			}
			int index = Game1.Rnd.Next(0, list2.Count);
			index = list2[index];
			if (Game1.Rnd.Next(0, 100) < HerosInThisTown[index].Rarity)
			{
				result = (HEROTYPE)HerosInThisTown[index].HeroIndexeFoundInThisTown;
			}
		}
		return result;
	}
}
