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
	// At 5% the expected return is ~11 gold per spin (the 11th spin is always
	// HS), so gold is a sink.
	internal const int GoldPrizeChancePercent = 5;

	internal const int GoldPrizeAmount = 250;

	internal const int SpinsPerHacksilverBonus = 11;

	internal const int HacksilverBonus = 100;
}
