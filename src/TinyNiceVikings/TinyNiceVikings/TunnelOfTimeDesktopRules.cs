namespace TinyNiceVikings;

/// <summary>
/// Desktop-only rules for the Loot Cave / Tunnel of Time.
/// The PC build has no advert SDK, so spins are paid with gold instead of
/// being unlocked by watching a video.
/// </summary>
internal static class TunnelOfTimeDesktopRules
{
	internal const int SpinCostInGold = 50;

	// A 20% gold chance would refund the 50 gold spin cost on average
	// (0.20 * 250 = 50), turning the gacha into an infinite gold/HS loop.
	// At 3% the expected return is 7.5 gold per spin, so gold stays a sink.
	internal const int GoldPrizeChancePercent = 3;

	internal const int GoldPrizeAmount = 250;

	// Five paid spins, then the sixth pays the Hacksilver bonus.
	internal const int SpinsPerHacksilverBonus = 6;

	// The bonus is a weighted roll instead of a flat payout: most cycles pay
	// little, rare cycles pay almost a full refill's worth (about 26 on average).
	internal const int HacksilverBonusSmall = 20;

	internal const int HacksilverBonusMedium = 30;

	internal const int HacksilverBonusLarge = 60;

	private static readonly int[] HacksilverBonuses = { HacksilverBonusSmall, HacksilverBonusMedium, HacksilverBonusLarge };

	private static readonly int[] HacksilverBonusWeights = { 70, 20, 10 };

	internal static int RollHacksilverBonus()
	{
		int totalWeight = 0;
		for (int i = 0; i < HacksilverBonusWeights.Length; i++)
		{
			totalWeight += HacksilverBonusWeights[i];
		}
		int roll = Game1.Rnd.Next(0, totalWeight);
		int accumulated = 0;
		for (int i = 0; i < HacksilverBonuses.Length; i++)
		{
			accumulated += HacksilverBonusWeights[i];
			if (roll < accumulated)
			{
				return HacksilverBonuses[i];
			}
		}
		return HacksilverBonuses[HacksilverBonuses.Length - 1];
	}

	/// <summary>
	/// Once the Hacksilver bonus is paid the cave closes until the player spends
	/// stamina on an expedition, so a full cycle is: raid, 6 spins, raid again.
	/// </summary>
	internal static bool IsRecharging(Player player)
	{
		return player != null && player.stats.LootCaveNeedsAdventure;
	}

	internal static void BeginRecharge(Player player)
	{
		player.stats.LootCaveNeedsAdventure = true;
	}

	internal static void OnStaminaSpent(Player player)
	{
		player.stats.LootCaveNeedsAdventure = false;
	}
}
