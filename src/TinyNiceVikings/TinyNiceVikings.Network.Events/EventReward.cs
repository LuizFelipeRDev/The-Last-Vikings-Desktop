using System;
using System.Collections.Generic;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.Network.Events;

internal class EventReward
{
	public List<EventReard_GachaContainer> Rankrewards;

	public List<EventReard_GachaContainer> TokenRewards;

	private static HSData hsdata;

	public EventReward(string RewardString, Player player)
	{
		if (hsdata == null)
		{
			hsdata = new HSData();
		}
		Rankrewards = new List<EventReard_GachaContainer>();
		TokenRewards = new List<EventReard_GachaContainer>();
		DeserializeRewardString(RewardString, player, hsdata);
	}

	private void DeserializeRewardString(string Rewardstring, Player player, HSData hsdata)
	{
		for (int i = 0; i < Rewardstring.Length; i++)
		{
			if (Rewardstring[i] == ' ')
			{
				continue;
			}
			if (Rewardstring[i] == '#')
			{
				i++;
				if (i < Rewardstring.Length)
				{
					EventReard_GachaContainer eventReard_GachaContainer = new EventReard_GachaContainer(DesierializeGachaPair(ref i, Rewardstring, player, hsdata));
					eventReard_GachaContainer.rewardtype = RewardClass.ParticipationReward;
					i++;
					eventReard_GachaContainer.Rank_Or_TokenCount = GetNextNumberFromString(ref i, Rewardstring);
					TokenRewards.Add(eventReard_GachaContainer);
				}
			}
			else if (Rewardstring[i] == '!')
			{
				i++;
				if (i < Rewardstring.Length)
				{
					EventReard_GachaContainer eventReard_GachaContainer2 = new EventReard_GachaContainer(DesierializeGachaPair(ref i, Rewardstring, player, hsdata));
					eventReard_GachaContainer2.rewardtype = RewardClass.RankingReward;
					i++;
					eventReard_GachaContainer2.Rank_Or_TokenCount = GetNextNumberFromString(ref i, Rewardstring);
					Rankrewards.Add(eventReard_GachaContainer2);
				}
			}
		}
	}

	private int GetNextNumberFromString(ref int CurrentIndex, string FullString)
	{
		string text = "";
		int num = CurrentIndex;
		bool flag = false;
		int result = 0;
		for (int i = num; i < FullString.Length; i++)
		{
			if (FullString[i] == ',')
			{
				if (!flag)
				{
					flag = true;
					result = Convert.ToInt32(text);
					CurrentIndex = i;
					i++;
				}
			}
			else if (!flag)
			{
				text += FullString[i];
			}
		}
		return result;
	}

	private GachaPair DesierializeGachaPair(ref int CurrentIndex, string FullString, Player player, HSData hsdata)
	{
		GachaPair gachaPair = new GachaPair();
		string text = "";
		int num = 0;
		int num2 = CurrentIndex;
		bool flag = false;
		for (int i = num2; i < FullString.Length; i++)
		{
			if (flag)
			{
				continue;
			}
			if (FullString[i] == ',')
			{
				switch (num)
				{
				case 0:
					gachaPair.Weapon_Or_Hero_Or_Pet_Level = Convert.ToInt32(text);
					break;
				case 1:
					gachaPair.CountOrIndex = Convert.ToInt32(text);
					break;
				case 2:
					gachaPair.Evolution_OrPetTokenCount = Convert.ToInt32(text);
					break;
				case 3:
					gachaPair.loottype = (LootType)Convert.ToInt32(text);
					break;
				case 4:
					gachaPair.HSo = Convert.ToInt32(text);
					break;
				case 5:
					gachaPair.rarity_droptype = (RarityDropType)Convert.ToInt32(text);
					CurrentIndex = i;
					break;
				case 6:
				{
					GACHATYPE gACHATYPE = (GACHATYPE)Convert.ToInt32(text);
					if (gACHATYPE == GACHATYPE.Hero)
					{
						gachaPair.SetHeroType(player, hsdata, DropLocation.EventReward);
					}
					gachaPair.SetGachaType((GACHATYPE)Convert.ToInt32(text));
					flag = true;
					break;
				}
				}
				num++;
				CurrentIndex = i;
				text = "";
				if (flag)
				{
					i = FullString.Length;
					break;
				}
			}
			else
			{
				text += FullString[i];
			}
		}
		return gachaPair;
	}
}
