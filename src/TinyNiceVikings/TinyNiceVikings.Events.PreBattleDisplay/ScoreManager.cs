using System;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Network.Events;

namespace TinyNiceVikings.Events.PreBattleDisplay;

internal class ScoreManager
{
	private static DateTime TimeLastCurrentLeaderBoardPolled = default(DateTime);

	private static DateTime TimeLastOldLeaderBoardPolled = default(DateTime);

	internal static int CurrentLeaderboardIDPolled = -1;

	internal static int PreviousLeaderboardIDPolled = -1;

	internal static int RankForOldBoard;

	internal static int RankForCurrentBoard;

	internal static bool NewScoreRecorded;

	internal static int CurrentBoardScore = 0;

	internal static bool MainRankustUpdated;

	internal static bool OldRankJustUpdated;

	internal static int OldBoardScore;

	private static bool tryToSetFinalRankOnOldLeaderBoard;

	private static bool TryingToGetOldBoard;

	public ScoreManager()
	{
		NewScoreRecorded = true;
		OldBoardScore = -1;
		TryingToGetOldBoard = false;
	}

	internal static void RankWasReturned(int LeaderboardID, int Rank)
	{
		if (LeaderboardID == PreviousLeaderboardIDPolled)
		{
			tryToSetFinalRankOnOldLeaderBoard = true;
			if (RankForOldBoard != Rank)
			{
				RankForOldBoard = Rank;
				OldRankJustUpdated = true;
			}
			TryingToGetOldBoard = false;
		}
		else if (LeaderboardID == CurrentLeaderboardIDPolled)
		{
			RankForCurrentBoard = Rank;
			MainRankustUpdated = true;
		}
	}

	public void UpdateScoreManager(Player player, int CurrentPage)
	{
		if (tryToSetFinalRankOnOldLeaderBoard)
		{
			tryToSetFinalRankOnOldLeaderBoard = false;
			if (CurrentEventStaticHolder.HasEventInThePast && CurrentEventStaticHolder.QuickGetEventFrom_PAST_CheckFirst(QuickGet: false).Event_ID == PreviousLeaderboardIDPolled && CurrentEventStaticHolder.HasEventInThePast && CurrentEventStaticHolder.IsServerTime)
			{
				player.worldbossstatus.SetRank(PreviousLeaderboardIDPolled, RankForOldBoard, ForceFinal: true);
			}
		}
		if (CurrentPage == 0)
		{
			bool flag = false;
			if (CurrentLeaderboardIDPolled < 0)
			{
				if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
				{
					CurrentLeaderboardIDPolled = CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).Event_ID;
					flag = true;
				}
			}
			else if (CurrentEventStaticHolder.HasCurrentlyActiveEvent)
			{
				int event_ID = CurrentEventStaticHolder.QuickGet_CURRENTLYACTIVE_CheckFirst(QuickGet: true).Event_ID;
				if (CurrentLeaderboardIDPolled != event_ID)
				{
					CurrentLeaderboardIDPolled = event_ID;
					MainRankustUpdated = true;
					flag = true;
					RankForCurrentBoard = -1;
				}
				if (Game1.timemanager.GetDateTimeNow(out var _) > TimeLastCurrentLeaderBoardPolled.AddMinutes(1.0))
				{
					flag = true;
				}
				if (NewScoreRecorded)
				{
					NewScoreRecorded = false;
					flag = true;
				}
			}
			if (flag)
			{
				CurrentBoardScore = player.worldbossstatus.getScore(CurrentLeaderboardIDPolled);
				TimeLastCurrentLeaderBoardPolled = Game1.timemanager.GetDateTimeNow(out var _);
				if (CurrentBoardScore > 0)
				{
					EventLeaderboardManager.GetEventLeaderboardPosition(CurrentLeaderboardIDPolled, player);
				}
				else
				{
					MainRankustUpdated = true;
				}
			}
		}
		if (CurrentPage != -1 || !CurrentEventStaticHolder.HasEventInThePast)
		{
			return;
		}
		int event_ID2 = CurrentEventStaticHolder.QuickGetEventFrom_PAST_CheckFirst(QuickGet: true).Event_ID;
		bool flag2 = false;
		if (event_ID2 != PreviousLeaderboardIDPolled)
		{
			PreviousLeaderboardIDPolled = event_ID2;
			OldBoardScore = player.worldbossstatus.getScore(event_ID2);
			if (OldBoardScore == 0)
			{
				OldRankJustUpdated = true;
			}
			else
			{
				bool IsFinal;
				int finalRank = player.worldbossstatus.GetFinalRank(event_ID2, out IsFinal);
				if (IsFinal)
				{
					OldRankJustUpdated = true;
					RankForOldBoard = finalRank;
				}
				else
				{
					TryingToGetOldBoard = true;
				}
			}
		}
		if (TryingToGetOldBoard && Game1.timemanager.GetDateTimeNow(out var WasServerTime3) > TimeLastOldLeaderBoardPolled.AddMinutes(1.0))
		{
			TimeLastOldLeaderBoardPolled = Game1.timemanager.GetDateTimeNow(out WasServerTime3);
			EventLeaderboardManager.GetEventLeaderboardPosition(PreviousLeaderboardIDPolled, player);
		}
	}
}
