namespace TinyNiceVikings.Economy;

/// <summary>
/// Desktop offline reward: the first land-battle victory in a city rolls weighted
/// HackSilver so capturing new cities keeps funding the premium currency.
/// </summary>
internal static class FirstCaptureHackSilverReward
{
	internal const int SmallReward = 10;

	internal const int MediumReward = 20;

	internal const int LargeReward = 30;

	private static readonly int[] Rewards = { SmallReward, MediumReward, LargeReward };

	private static readonly int[] Weights = { 60, 30, 10 };

	internal static int Roll()
	{
		int totalWeight = 0;
		for (int i = 0; i < Weights.Length; i++)
		{
			totalWeight += Weights[i];
		}
		int roll = Game1.Rnd.Next(0, totalWeight);
		int accumulated = 0;
		for (int i = 0; i < Rewards.Length; i++)
		{
			accumulated += Weights[i];
			if (roll < accumulated)
			{
				return Rewards[i];
			}
		}
		return Rewards[Rewards.Length - 1];
	}
}
