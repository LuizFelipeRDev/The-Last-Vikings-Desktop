using AnalyticsWrapper;

namespace TinyNiceVikings.Annalytics.gpgs;

internal class Gpgs_Battle
{
	internal static void StartedASeaBattle(Player localplayer)
	{
		AnalyticsEventLog.TrackAnaylticsEvent("StartedASeaBattle", localplayer.Tracking.GetSeaBattlesStarted(), localplayer.playerbehaviour.GetTotalUniqueDaysAppLaunchedOn(), localplayer.playerbehaviour.GetTimePlayedAsString());
	}

	internal static void WonASeaBattle(Player localplayer)
	{
		AnalyticsEventLog.TrackAnaylticsEvent("WonASeaBattle", localplayer.Tracking.GetSeaBattlesCompleted(), localplayer.Tracking.GetSeaBattlesLost(Increment: false), localplayer.playerbehaviour.GetTotalUniqueDaysAppLaunchedOn(), localplayer.playerbehaviour.GetTimePlayedAsString());
	}

	internal static void LostASeaBattle(Player localplayer)
	{
		AnalyticsEventLog.TrackAnaylticsEvent("LostASeaBattle", localplayer.Tracking.GetSeaBattlesLost(), localplayer.Tracking.GetSeaBattlesCompleted(), localplayer.playerbehaviour.GetTotalUniqueDaysAppLaunchedOn(), localplayer.playerbehaviour.GetTimePlayedAsString());
	}

	internal static void StartedALandBattle(Player localplayer)
	{
		AnalyticsEventLog.TrackAnaylticsEvent("StartedALandBattle", localplayer.Tracking.GetLandBattlesStarted(), localplayer.playerbehaviour.GetTotalUniqueDaysAppLaunchedOn(), localplayer.playerbehaviour.GetTimePlayedAsString());
	}

	internal static void WonALandBattle(Player localplayer)
	{
		AnalyticsEventLog.TrackAnaylticsEvent("WonALandBattle", localplayer.Tracking.GetLandBattlesCompleted(), localplayer.Tracking.GetLandBattlesLost(Increment: false), localplayer.playerbehaviour.GetTotalUniqueDaysAppLaunchedOn(), localplayer.playerbehaviour.GetTimePlayedAsString());
	}

	internal static void LostALandBattle(Player localplayer)
	{
		AnalyticsEventLog.TrackAnaylticsEvent("LostALandBattle", localplayer.Tracking.GetLandBattlesCompleted(), localplayer.Tracking.GetLandBattlesLost(), localplayer.playerbehaviour.GetTotalUniqueDaysAppLaunchedOn(), localplayer.playerbehaviour.GetTimePlayedAsString());
	}

	internal static void StartedAPVPBattle(bool WasFriend, Player localplayer)
	{
		AnalyticsEventLog.TrackAnaylticsEvent("PVP_BattleStarted", localplayer.Tracking.GetPVPBattlesStarted(), localplayer.Tracking.GetSeaBattlesCompleted(Increment: false), localplayer.Tracking.GetLandBattlesCompleted(Increment: false), localplayer.playerbehaviour.GetTotalUniqueDaysAppLaunchedOn(), localplayer.playerbehaviour.GetTimePlayedAsString());
		if (WasFriend)
		{
			AnalyticsEventLog.TrackAnaylticsEvent("PVP_FriendBattleStarted", localplayer.Tracking.GetPVPBattlesStarted(), localplayer.Tracking.GetPVPFriendBattlesStarted(Increment: false), localplayer.playerbehaviour.GetTotalUniqueDaysAppLaunchedOn(), localplayer.playerbehaviour.GetTimePlayedAsString());
		}
	}

	internal static void WonAPVPBattle(Player localplayer)
	{
		AnalyticsEventLog.TrackAnaylticsEvent("FinishedPVPBattle", localplayer.Tracking.GetPVPBattlesFinished());
		AnalyticsEventLog.TrackAnaylticsEvent("WonAPVPBattle", localplayer.Tracking.GetPVPBattlesWon(), localplayer.Tracking.GetPVPBattleDraws(Increment: false), localplayer.playerbehaviour.GetTotalUniqueDaysAppLaunchedOn(), localplayer.playerbehaviour.GetTimePlayedAsString());
	}

	internal static void DrewAPVPBattle(Player localplayer)
	{
		AnalyticsEventLog.TrackAnaylticsEvent("FinishedPVPBattle", localplayer.Tracking.GetPVPBattlesFinished());
		AnalyticsEventLog.TrackAnaylticsEvent("DrewAPVPBattle", localplayer.Tracking.GetPVPBattleDraws(), localplayer.playerbehaviour.GetTotalUniqueDaysAppLaunchedOn(), localplayer.playerbehaviour.GetTimePlayedAsString());
	}

	internal static void LostAPVPBattle(Player localplayer)
	{
		AnalyticsEventLog.TrackAnaylticsEvent("FinishedPVPBattle", localplayer.Tracking.GetPVPBattlesFinished());
		AnalyticsEventLog.TrackAnaylticsEvent("LostAPVPBattle", localplayer.Tracking.GetLandBattlesLost(), localplayer.playerbehaviour.GetTotalUniqueDaysAppLaunchedOn(), localplayer.playerbehaviour.GetTimePlayedAsString());
	}

	internal static void WasDefeatedAsNemesis()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ7gI", 1);
	}

	internal static void HasUsedNemesisFeature(Player localplayer)
	{
		AnalyticsEventLog.TrackAnaylticsEvent("UsedNemesisFeature", localplayer.playerbehaviour.GetTotalUniqueDaysAppLaunchedOn(), localplayer.playerbehaviour.GetTimePlayedAsString());
	}

	internal static void PVPRace_BeatAnotherPlayer()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ6gI", 1);
	}

	internal static void PVPRace_ShowedMercyToOtherPlayer()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ6wI", 1);
	}

	internal static void PVPRace_LostRelicToOtherPlayer()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ7AI", 1);
	}

	internal static void WasRaidedByAnotherPlayer(bool Win, bool Draw, Player localplayer)
	{
		if (Draw)
		{
			AnalyticsEventLog.TrackAnaylticsEvent("RaidedByAnotherPlayer_DRAW", localplayer.Tracking.GetTotalRaidsFromOtherPlayers(), localplayer.Tracking.GetTotalDrawsFromOtherPlayers(), localplayer.playerbehaviour.GetTotalUniqueDaysAppLaunchedOn(), localplayer.playerbehaviour.GetTimePlayedAsString());
		}
		else if (Win)
		{
			AnalyticsEventLog.TrackAnaylticsEvent("RaidedByAnotherPlayer_WIN", localplayer.Tracking.GetTotalRaidsFromOtherPlayers(), localplayer.Tracking.GetTotalWinsFromOtherPlayers(), localplayer.playerbehaviour.GetTotalUniqueDaysAppLaunchedOn(), localplayer.playerbehaviour.GetTimePlayedAsString());
		}
		AnalyticsEventLog.TrackAnaylticsEvent("RaidedByAnotherPlayer", localplayer.Tracking.GetTotalRaidsFromOtherPlayers(), localplayer.Tracking.GetTotalWinsFromOtherPlayers(Increment: false), localplayer.playerbehaviour.GetTotalUniqueDaysAppLaunchedOn(), localplayer.playerbehaviour.GetTimePlayedAsString());
	}
}
