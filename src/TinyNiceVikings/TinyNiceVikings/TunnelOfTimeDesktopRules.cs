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
	// At 5% the expected return is ~10 gold per spin and the sixth spin always
	// pays HS, so gold is a sink.
	internal const int GoldPrizeChancePercent = 5;

	internal const int GoldPrizeAmount = 250;

	// Five paid spins, then the sixth pays the Hacksilver bonus.
	internal const int SpinsPerHacksilverBonus = 6;

	internal const int HacksilverBonus = 50;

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
