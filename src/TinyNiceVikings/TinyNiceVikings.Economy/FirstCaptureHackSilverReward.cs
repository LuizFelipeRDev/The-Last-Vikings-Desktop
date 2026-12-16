namespace TinyNiceVikings.Economy;

/// <summary>
/// Desktop offline reward: the first land-battle victory in a city rolls weighted
/// HackSilver so capturing new cities keeps funding the premium currency.
/// Replaying a land battle already beaten pays a smaller roll so farming the same
/// city cannot outpace the Loot Cave.
/// </summary>
internal static class FirstCaptureHackSilverReward
{
	internal const int SmallReward = 10;

	internal const int MediumReward = 20;

	internal const int LargeReward = 30;

	internal const int SmallRepeatReward = 2;

	internal const int MediumRepeatReward = 4;

	internal const int LargeRepeatReward = 6;

	private static readonly int[] Rewards = { SmallReward, MediumReward, LargeReward };

	private static readonly int[] RepeatRewards = { SmallRepeatReward, MediumRepeatReward, LargeRepeatReward };

	private static readonly int[] Weights = { 60, 30, 10 };

	internal static int Roll()
	{
		return Roll(Rewards);
	}

	internal static int RollForRepeatVictory()
	{
		return Roll(RepeatRewards);
	}

	private static int Roll(int[] rewards)
	{
		int totalWeight = 0;
		for (int i = 0; i < Weights.Length; i++)
		{
			totalWeight += Weights[i];
		}
		int roll = Game1.Rnd.Next(0, totalWeight);
		int accumulated = 0;
		for (int i = 0; i < rewards.Length; i++)
		{
			accumulated += Weights[i];
			if (roll < accumulated)
			{
				return rewards[i];
			}
		}
		return rewards[rewards.Length - 1];
	}
}
