using System.Collections.Generic;

namespace TinyNiceVikings.Annalytics.Flurry;

internal class Common
{
	internal static void DoCommon(Player player)
	{
		DoSocial(player);
		SinglePlayerProgress(player);
		Inventory(player);
		Heroes(player);
		PremiumCurrency(player);
	}

	private static void DoSocial(Player player)
	{
	}

	private static void SinglePlayerProgress(Player player)
	{
	}

	private static void Relics(Player player)
	{
	}

	private static void Inventory(Player player)
	{
	}

	private static void Heroes(Player player)
	{
	}

	private static void PremiumCurrency(Player player)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
	}
}
