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
	// little, rare cycles pay almost three stamina refills (about 26 on average).
	internal const int HacksilverBonusSmall = 20;

	internal const int HacksilverBonusMedium = 30;

	internal const int HacksilverBonusLarge = 60;

	private static readonly int[] HacksilverBonuses = { HacksilverBonusSmall, HacksilverBonusMedium, HacksilverBonusLarge };

	private static readonly int[] HacksilverBonusWeights = { 70, 20, 10 };

	// Raiding charges the cave instead of fully reopening it: every stamina
	// point spent adds one spin and the cave stores at most two cycles.
	internal const int ChargedSpinsPerStaminaPoint = 1;

	// Two six-spin cycles: the 6th and 12th spins each pay Hacksilver.
	internal const int MaxChargedSpins = SpinsPerHacksilverBonus * 2;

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
	/// The cave only spins while it holds charges. A cycle is six spins and the
	/// last one pays the Hacksilver bonus; the bank holds up to two cycles.
	/// </summary>
	internal static bool IsRecharging(Player player)
	{
		return player != null && player.stats.LootCaveChargedSpins <= 0;
	}

	/// <summary>
	/// Spending stamina fills the cave: one spin per point, capped at two
	/// cycles (12 spins) so charges cannot be stockpiled beyond that.
	/// </summary>
	internal static void RechargeFromStamina(Player player, int staminaSpent)
	{
		if (player == null || staminaSpent <= 0)
		{
			return;
		}
		int charged = player.stats.LootCaveChargedSpins + staminaSpent * ChargedSpinsPerStaminaPoint;
		player.stats.LootCaveChargedSpins = ((charged < MaxChargedSpins) ? charged : MaxChargedSpins);
	}

	/// <summary>The daily reward tops the cave up to the full 12-spin bank.</summary>
	internal static void ChargeToFull(Player player)
	{
		if (player != null)
		{
			player.stats.LootCaveChargedSpins = MaxChargedSpins;
		}
	}

	internal static void ConsumeSpin(Player player)
	{
		if (player != null && player.stats.LootCaveChargedSpins > 0)
		{
			player.stats.LootCaveChargedSpins--;
		}
	}
}
