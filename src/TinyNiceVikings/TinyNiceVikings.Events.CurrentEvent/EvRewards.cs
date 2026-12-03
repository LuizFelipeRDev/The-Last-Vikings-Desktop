using System;
using System.Collections.Generic;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.Events.CurrentEvent;

internal class EvRewards
{
	public int Tokens;

	public LootType ParticipationReward;

	public int RewardCountParticipation;

	private List<TieredEventReward> tieredrewards;

	public EvRewards(string RewardsString)
	{
		tieredrewards = new List<TieredEventReward>();
		bool flag = true;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		string text = "";
		bool flag5 = false;
		TieredEventReward tieredEventReward = new TieredEventReward();
		for (int i = 0; i < RewardsString.Length; i++)
		{
			if (RewardsString[i] == ' ')
			{
				continue;
			}
			if (flag)
			{
				if (RewardsString[i] == ',')
				{
					Tokens = Convert.ToInt32(text);
					text = "";
					flag = false;
					flag2 = true;
				}
				else
				{
					text += RewardsString[i];
				}
			}
			else if (flag2)
			{
				if (RewardsString[i] == ',')
				{
					ParticipationReward = (LootType)Convert.ToInt32(text);
					text = "";
					flag2 = false;
					flag3 = true;
				}
				else
				{
					text += RewardsString[i];
				}
			}
			else if (flag3)
			{
				if (RewardsString[i] == '!')
				{
					RewardCountParticipation = Convert.ToInt32(text);
					text = "";
					flag3 = false;
					flag4 = true;
				}
				else
				{
					text += RewardsString[i];
				}
			}
			else
			{
				if (!flag4 || RewardsString[i] == '!')
				{
					continue;
				}
				if (RewardsString[i] == ',')
				{
					tieredEventReward.RankTarget = Convert.ToInt32(text);
					text = "";
				}
				else if (RewardsString[i] == '=')
				{
					tieredEventReward.loottype = (LootType)Convert.ToInt32(text);
					text = "";
				}
				else if (RewardsString[i] == '+')
				{
					tieredEventReward.IndexOrCount = Convert.ToInt32(text);
					text = "";
				}
				else if (RewardsString[i] == '|')
				{
					if (text != "")
					{
						tieredEventReward.ExtraInt_EvoLevelEtc = Convert.ToInt32(text);
					}
					text = "";
					tieredrewards.Add(tieredEventReward);
					tieredEventReward = new TieredEventReward();
				}
				else
				{
					text += RewardsString[i];
				}
			}
		}
	}
}
