using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Network.Events;

namespace TinyNiceVikings.Events.RewardsScreen;

internal class TokenReward
{
	private List<RewardEntry> tokenrewards;

	public float Middle;

	public float FullHeight;

	public TokenReward(int EventID, Player player, int CurrentPage, EventReward reward)
	{
		Middle = 259f;
		tokenrewards = new List<RewardEntry>();
		for (int i = 0; i < reward.TokenRewards.Count; i++)
		{
			RewardEntry item = new RewardEntry(reward.TokenRewards[i], i, Middle, IsTeirReard: false);
			tokenrewards.Add(item);
		}
		SortListOfRewardEntries(ref tokenrewards, reward.TokenRewards);
		if (tokenrewards.Count > 0)
		{
			FullHeight = tokenrewards[tokenrewards.Count - 1].Position.Y + tokenrewards[tokenrewards.Count - 1].BGScale.Y;
		}
	}

	internal static void SortListOfRewardEntries(ref List<RewardEntry> rewardlist, List<EventReard_GachaContainer> Rankrewards)
	{
		int num = -100;
		int num2 = 0;
		for (int i = 0; i < Rankrewards.Count; i++)
		{
			rewardlist[i].ModifyPos(num2);
			if (num == Rankrewards[i].Rank_Or_TokenCount)
			{
				if (i > 0)
				{
					rewardlist[i - 1].Merge(IsFirst: true);
				}
				rewardlist[i].Merge(IsFirst: false);
				num2++;
			}
			num = Rankrewards[i].Rank_Or_TokenCount;
		}
	}

	public void UpdateTokenReward(float DeltaTime)
	{
		for (int i = 0; i < tokenrewards.Count; i++)
		{
			tokenrewards[i].UpdateRewardEntry(DeltaTime);
		}
	}

	public void DrawTokenReward(SpriteBatch pointspritebach, Vector2 Offset)
	{
		for (int i = 0; i < tokenrewards.Count; i++)
		{
			tokenrewards[i].DrawRewardEntry(pointspritebach, Offset);
		}
	}
}
