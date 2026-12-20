namespace TinyNiceVikings;

/// <summary>
/// Desktop-only rules for the ghost merchant (Barry's ship). The merchant is
/// only available while the player holds an appearance charge: claiming the
/// daily reward adds one, and every 10 main stamina points spent adds one.
/// Entering the merchant consumes one charge.
/// </summary>
internal static class GhostMerchantDesktopRules
{
	internal const int StaminaPerAppearance = 10;

	internal static bool IsAvailable(Player player)
	{
		return player != null && player.GhostMerchantAppearances > 0;
	}

	internal static void GrantAppearance(Player player)
	{
		if (player != null)
		{
			player.GhostMerchantAppearances++;
		}
	}

	/// <summary>
	/// The first-visit tutorial needs a charge even on saves that have not
	/// earned one yet, but it should not stack extra charges on reload.
	/// </summary>
	internal static void EnsureTutorialAppearance(Player player)
	{
		if (player != null && player.GhostMerchantAppearances <= 0)
		{
			player.GhostMerchantAppearances = 1;
		}
	}

	internal static void ConsumeAppearance(Player player)
	{
		if (player != null && player.GhostMerchantAppearances > 0)
		{
			player.GhostMerchantAppearances--;
		}
	}

	/// <summary>
	/// Credits stamina spent on sea or land battles toward the next ghost
	/// merchant appearance. The remainder carries over between battles.
	/// Returns true when at least one appearance was granted.
	/// </summary>
	internal static bool CreditStaminaSpent(Player player, int staminaSpent)
	{
		if (player == null || staminaSpent <= 0)
		{
			return false;
		}
		player.GhostMerchantStaminaProgress += staminaSpent;
		int granted = player.GhostMerchantStaminaProgress / StaminaPerAppearance;
		if (granted <= 0)
		{
			return false;
		}
		player.GhostMerchantStaminaProgress -= granted * StaminaPerAppearance;
		player.GhostMerchantAppearances += granted;
		return true;
	}
}
