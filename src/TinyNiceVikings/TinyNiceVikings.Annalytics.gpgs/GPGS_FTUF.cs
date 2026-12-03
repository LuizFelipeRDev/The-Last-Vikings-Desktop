using AnalyticsWrapper;

namespace TinyNiceVikings.Annalytics.gpgs;

internal class GPGS_FTUF
{
	internal static void TappedRowButton()
	{
	}

	internal static void ReleasedRowBarOnValidZone()
	{
	}

	internal static void TutorialPhoenixesSpawned()
	{
	}

	internal static void FiredProjectileSeaBattle()
	{
	}

	internal static void ReloadedAmmoSeaBattle()
	{
	}

	internal static void PlayerTappedMiniButtonInRecuitmentScreen()
	{
	}

	internal static void PerformedFirstTimeUserFunnel(FirstTimeUserFunnel firsttimeuserfunneltype, Player player)
	{
		AnalyticsEventLog.TrackAnaylticsEvent("T" + firsttimeuserfunneltype, player.playerbehaviour.GetTotalUniqueDaysAppLaunchedOn(), player.playerbehaviour.GetTimePlayedAsString());
	}
}
