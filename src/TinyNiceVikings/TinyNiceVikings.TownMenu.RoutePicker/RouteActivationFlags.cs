namespace TinyNiceVikings.TownMenu.RoutePicker;

internal class RouteActivationFlags
{
	internal static bool PVPEnabled = false;

	internal static bool EVENT_Enabled = false;

	internal static bool ROUTE1Enabled = false;

	internal static bool Route2Enabled = false;

	internal static bool Route3Enabled = false;

	internal static bool BlackHandEnabled = false;

	internal static void SetFlags(Player player)
	{
		PVPEnabled = true;
		ROUTE1Enabled = true;
		Route2Enabled = true;
		Route3Enabled = true;
		BlackHandEnabled = true;
		EVENT_Enabled = true;
		if (player.stats.TotalRaidsAttempted < 3)
		{
			BlackHandEnabled = false;
			Route3Enabled = false;
			Route2Enabled = false;
			EVENT_Enabled = false;
		}
		if (!GhostMerchantDesktopRules.IsAvailable(player))
		{
			BlackHandEnabled = false;
		}
	}
}
