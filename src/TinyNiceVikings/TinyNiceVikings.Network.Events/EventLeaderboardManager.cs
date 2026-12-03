using System;
using TinyNiceVikings.Events.PreBattleDisplay;
using TinyNiceVikings.Events.RewardsScreen.RewardVerify;
using TinyNiceVikings.Network.Leaderboard;

namespace TinyNiceVikings.Network.Events;

internal class EventLeaderboardManager
{
	internal static bool RequestLeaderBoardNow = false;

	internal static bool GettingEventLeaderBoard = false;

	internal static string IDToGet;

	internal static int CurrentEventLeaderboardPosition;

	internal static int CurrentEventScore;

	internal static bool LeaderboardHasBeenSet;

	internal static bool NewPositionSet = false;

	internal static int CurrentLeaderBoardID;

	private static int getThisLeaderboard;

	public void UpdateEventLeaderboardManager()
	{
	}

	internal static void GetEventLeaderboardPosition(int LeaderboardID, Player player)
	{
		if (!RequestLeaderBoardNow && !GettingEventLeaderBoard)
		{
			int num = 0;
			if (player.stats.GetEventScoreFullScoreLocal(LeaderboardID, player) > 0 || player.worldbossstatus.GetPartySize_ExcludingSelf(LeaderboardID) > 1 || FlagSettings.ForceCO_OPLeaderboardPoll)
			{
				RequestLeaderBoardNow = true;
				getThisLeaderboard = LeaderboardID;
				IDToGet = Convert.ToString(LeaderboardID);
				CurrentEventLeaderboardPosition = -2;
			}
			else
			{
				RequestLeaderBoardNow = false;
			}
		}
	}

	internal static void SetEventLeaderboardFromServerResponse(GetLeaderBoardResponse leaderboardresponse, Player player)
	{
		RequestLeaderBoardNow = false;
		GettingEventLeaderBoard = false;
		VerifyRewardScreen.errorresponse = leaderboardresponse.errortype;
		if (leaderboardresponse.leaderboardentries.Count == 0)
		{
			VerifyRewardScreen.Rankz = -1;
			CurrentEventLeaderboardPosition = -1;
			VerifyRewardScreen.LeaderboardEntries_WereZero_PlayerIsNotRankedOnThisBoard = true;
			CurrentEventScore = 0;
		}
		else if (leaderboardresponse.errortype == ServerRequestErrorType.NoError_EverythingIsGreat)
		{
			VerifyRewardScreen.LeaderboardEntries_WereZero_PlayerIsNotRankedOnThisBoard = false;
			if (VerifyRewardScreen.WaitingForLeaderboard)
			{
				VerifyRewardScreen.WaitingForLeaderboard = false;
				VerifyRewardScreen.Rankz = leaderboardresponse.leaderboardentries[0].GlobalPosition;
			}
			CurrentEventLeaderboardPosition = leaderboardresponse.leaderboardentries[0].GlobalPosition;
			player.livestats.CurrentEvLB = leaderboardresponse.leaderboardentries[0].GlobalPosition;
			player.livestats.ELBID = getThisLeaderboard;
			LeaderboardHasBeenSet = true;
			NewPositionSet = true;
			CurrentLeaderBoardID = getThisLeaderboard;
			CurrentEventScore = leaderboardresponse.leaderboardentries[0].Score;
			ScoreManager.RankWasReturned(CurrentLeaderBoardID, CurrentEventLeaderboardPosition);
		}
		else if (VerifyRewardScreen.WaitingForLeaderboard)
		{
			VerifyRewardScreen.WaitingForLeaderboard = false;
			VerifyRewardScreen.Rankz = -1;
			VerifyRewardScreen.LeaderboardEntries_WereZero_PlayerIsNotRankedOnThisBoard = false;
			CurrentEventScore = -1;
		}
	}
}
