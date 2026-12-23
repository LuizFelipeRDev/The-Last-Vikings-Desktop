namespace TinyNiceVikings.Economy;

/// <summary>
/// Desktop offline reward: the raid that breaks a city's barricade for the first
/// time pays triple gold on the battle reward panel. Barricade health never
/// regenerates, so a barricade that was still standing when the raid started and
/// is gone at the reward screen can only have been broken by that raid.
/// </summary>
internal static class FirstBarricadeBreakGoldReward
{
	internal const int GoldMultiplier = 3;
}
