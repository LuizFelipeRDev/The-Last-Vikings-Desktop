using System;
using System.Collections.Generic;
using System.Text;
using Spring.Comms;
using TinyNiceVikings.MessageDisplaySystem;
using TinyNiceVikings.Network.Events;
using TinyNiceVikings.Network.Leaderboard;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.Network.Social;
using TinyNiceVikings.Processors;
using TinyNiceVikings.Server;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Network;

internal class LeaderBoardEvents
{
	public delegate void Del_ServerRespondedToSpecificScoreRequest(GetSpecificScoreByUID_Response response, Player player, LEADERBOARDTYPE leaderboadtype);

	public delegate void Del_ServerRespondedToSubmitNewHighScore(SubmitToLeaderBoardResponse response, Player player);

	public delegate void Del_ServerRespondedToLeaderBoardRequest(GetLeaderBoardResponse leaderboardresponse, Player player);

	internal static bool ResetAllTimes_InternetWasDisconnected;

	private DateTime BlockRequestUntilThisTime;

	private bool IsWaitingForServer;

	private int CurrentLeaderBoardPollID;

	private int CurrentEventScorePolled;

	internal static int WaitingForEventScoreFromThisLeaderboard = -1;

	public LeaderBoardEvents()
	{
		ResetAllTimes_InternetWasDisconnected = false;
		IsWaitingForServer = false;
		BlockRequestUntilThisTime = DateTime.UtcNow;
	}

	public void UpdateLeaderBoardEvents(Player player)
	{
		if (IsWaitingForServer)
		{
			return;
		}
		if (player.livestats.getLocalPlayersScoreFromleaderboard && player.socialData.HasPixonaID)
		{
			IsWaitingForServer = true;
			bool HasThisID = false;
			string thisUID = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
			Social_ID_Pair social_ID_Pair = new Social_ID_Pair();
			social_ID_Pair.Social_UID = thisUID;
			social_ID_Pair.socialsignintype = SocialType.Vikings_UID;
			if (HasThisID)
			{
				GetSpecificScoreByUID_Request request = new GetSpecificScoreByUID_Request(social_ID_Pair);
				DoGetLeaderBoardFromSpecificID doGetLeaderBoardFromSpecificID = new DoGetLeaderBoardFromSpecificID(request, player, ServerRespondedToSpecificScoreRequest, LEADERBOARDTYPE.None);
			}
		}
		else if (!player.stats.BestScoreHasBeenSubmittedToLEaderboard && player.socialData.HasPixonaID && player.stats.GetBestDistance_DisplayInt() > 0 && !player.stats.GetScoreFromServerAndOverwriteLocalOne && SpringCommManager.Singleton.ConnectedToServer)
		{
			if (player.stats.CheckDistanceStatParrity())
			{
				IsWaitingForServer = true;
				Social_ID_Pair bestSocialID = player.socialData.GetBestSocialID();
				SubmitToLeaderBoardRequest inRequest = new SubmitToLeaderBoardRequest(bestSocialID.Social_UID, bestSocialID.socialsignintype, player.stats.GetBestDistance_DisplayInt(), player.stats.GetCS(), -1);
				DoAddUpdateToLeaderBoard doAddUpdateToLeaderBoard = new DoAddUpdateToLeaderBoard(ServerRespondedToSubmitNewHighScore, inRequest, player);
			}
			else
			{
				player.stats.BestScoreHasBeenSubmittedToLEaderboard = true;
				player.stats.GetScoreFromServerAndOverwriteLocalOne = true;
			}
		}
		else if (!player.stats.NewEventScoreHasBeenSubmitted && player.socialData.HasPixonaID && SpringCommManager.Singleton.ConnectedToServer)
		{
			Social_ID_Pair bestSocialID2 = player.socialData.GetBestSocialID();
			int Score = 0;
			int EventID = -1;
			string eventCS_ForSubmittingToLeaderboard = player.stats.GetEventCS_ForSubmittingToLeaderboard(ref Score, ref EventID, player);
			if (EventID <= 0)
			{
				player.stats.NewEventScoreHasBeenSubmitted = true;
				return;
			}
			CurrentLeaderBoardPollID = EventID;
			CurrentEventScorePolled = Score;
			IsWaitingForServer = true;
			SubmitToLeaderBoardRequest inRequest2 = new SubmitToLeaderBoardRequest(bestSocialID2.Social_UID, bestSocialID2.socialsignintype, Score, eventCS_ForSubmittingToLeaderboard, EventID);
			DoAddUpdateToEventBoard doAddUpdateToEventBoard = new DoAddUpdateToEventBoard(ServerRespondedToSubmitNewHighScore, inRequest2, player);
		}
		else if (player.stats.GetScoreFromServerAndOverwriteLocalOne && player.socialData.HasPixonaID)
		{
			player.livestats.IsDownloadingLongestDistanceScore_ToOverwriteLocal = true;
			player.stats.GetScoreFromServerAndOverwriteLocalOne = false;
			IsWaitingForServer = true;
			bool HasThisID2 = false;
			string thisUID2 = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID2);
			Social_ID_Pair social_ID_Pair2 = new Social_ID_Pair();
			social_ID_Pair2.Social_UID = thisUID2;
			social_ID_Pair2.socialsignintype = SocialType.Vikings_UID;
			if (HasThisID2)
			{
				GetSpecificScoreByUID_Request request2 = new GetSpecificScoreByUID_Request(social_ID_Pair2);
				DoGetLeaderBoardFromSpecificID doGetLeaderBoardFromSpecificID2 = new DoGetLeaderBoardFromSpecificID(request2, player, ServerRespondedToSpecificScoreRequest, LEADERBOARDTYPE.None);
			}
		}
		else if (player.livestats.WaitingForFriendsLeaderBoards && player.socialData.HasPixonaID && (DateTime.UtcNow > player.livestats.NextAllowedLeaderBoardRequestForFriends || menuStateManager.menustate == MenuState.Options))
		{
			player.livestats.WaitingForFriendsLeaderBoards = false;
			List<string> allFreindsVikingUIDS = player.friendslist.GetAllFreindsVikingUIDS();
			if (allFreindsVikingUIDS.Count > 0)
			{
				IsWaitingForServer = true;
				GetLeaderBoardRequest request3 = new GetLeaderBoardRequest(player.socialData.GetBestSocialID(), allFreindsVikingUIDS);
				player.livestats.NextAllowedLeaderBoardRequestForFriends = DateTime.UtcNow;
				player.livestats.NextAllowedLeaderBoardRequestForFriends = player.livestats.NextAllowedLeaderBoardRequestForFriends.AddMinutes(5.0);
				DoGetLeaderBoard doGetLeaderBoard = new DoGetLeaderBoard(request3, player, ServerRespondedToLeaderBoardRequest, LEADERBOARDTYPE.Friends);
			}
			else
			{
				IsWaitingForServer = true;
				List<LeaderBoardEntry> leaderboardentries = new List<LeaderBoardEntry>();
				GetLeaderBoardResponse leaderboardresponse = new GetLeaderBoardResponse(leaderboardentries);
				ServerRespondedToLeaderBoardRequest(leaderboardresponse, player);
			}
		}
		else if (player.livestats.WaitingForGlobalLeaderBoards && (DateTime.UtcNow > player.livestats.NextAllowedLeaderBoardRequestForGlobal || menuStateManager.menustate == MenuState.Options))
		{
			IsWaitingForServer = true;
			GetLeaderBoardRequest request4 = new GetLeaderBoardRequest(10, LEADERBOARDTYPE.AllPlayers, player.socialData.GetBestSocialID(), 5);
			player.livestats.NextAllowedLeaderBoardRequestForGlobal = DateTime.UtcNow;
			player.livestats.NextAllowedLeaderBoardRequestForGlobal = player.livestats.NextAllowedLeaderBoardRequestForGlobal.AddMinutes(10.0);
			DoGetLeaderBoard doGetLeaderBoard2 = new DoGetLeaderBoard(request4, player, ServerRespondedToLeaderBoardRequest, LEADERBOARDTYPE.AllPlayers);
			player.livestats.WaitingForGlobalLeaderBoards = false;
		}
		else if (player.livestats.WaitingForWorldBestLeaderBoards && (DateTime.UtcNow > player.livestats.NextAllowedWorldBest || menuStateManager.menustate == MenuState.Options))
		{
			IsWaitingForServer = true;
			GetLeaderBoardRequest request5 = new GetLeaderBoardRequest(10, LEADERBOARDTYPE.WorldBest, player.socialData.GetBestSocialID(), 5);
			player.livestats.NextAllowedWorldBest = DateTime.UtcNow;
			player.livestats.NextAllowedWorldBest = player.livestats.NextAllowedWorldBest.AddMinutes(10.0);
			DoGetLeaderBoard doGetLeaderBoard3 = new DoGetLeaderBoard(request5, player, ServerRespondedToLeaderBoardRequest, LEADERBOARDTYPE.WorldBest);
			player.livestats.WaitingForWorldBestLeaderBoards = false;
		}
		else if (EventLeaderboardManager.RequestLeaderBoardNow && DateTime.UtcNow > player.livestats.NextAllowedEventLEaderBoardRequest && !EventLeaderboardManager.GettingEventLeaderBoard && !FlagSettings.BlockEvents)
		{
			WaitingForEventScoreFromThisLeaderboard = Convert.ToInt32(EventLeaderboardManager.IDToGet);
			IsWaitingForServer = true;
			EventLeaderboardManager.GettingEventLeaderBoard = true;
			GetLeaderBoardRequest request6 = new GetLeaderBoardRequest(1, LEADERBOARDTYPE.Event, player.socialData.GetBestSocialID(), 0, EventLeaderboardManager.IDToGet);
			player.livestats.NextAllowedEventLEaderBoardRequest = DateTime.UtcNow;
			player.livestats.NextAllowedEventLEaderBoardRequest = player.livestats.NextAllowedEventLEaderBoardRequest.AddSeconds(30.0);
			DoGetEventBoard doGetEventBoard = new DoGetEventBoard(request6, player, ServerRespondedToLeaderBoardRequest, LEADERBOARDTYPE.Event);
		}
	}

	public void EGGONE_MOVEME_SubmitRequestToServerForSpecificPlayer(GetSpecificScoreByUID_Request request, Player player, Del_ServerRespondedToSpecificScoreRequest indelegate, LEADERBOARDTYPE leaderboadtype)
	{
	}

	public void ServerRespondedToSpecificScoreRequest(GetSpecificScoreByUID_Response response, Player player, LEADERBOARDTYPE leaderboadtype)
	{
		BlockRequestUntilThisTime = DateTime.UtcNow;
		if (response.errortype == ServerRequestErrorType.NoError_EverythingIsGreat)
		{
			if (player.livestats.getLocalPlayersScoreFromleaderboard)
			{
				player.livestats.getLocalPlayersScoreFromleaderboard = false;
				player.livestats.PreviousUploadedBestScore_Unmultiplied = response.Score;
				if (player.stats.GetBestDistance_DisplayInt() > response.Score)
				{
					player.stats.BestScoreHasBeenSubmittedToLEaderboard = false;
				}
				player.livestats.HasGotScoreFromServer = true;
			}
			else if (player.livestats.IsDownloadingLongestDistanceScore_ToOverwriteLocal)
			{
				player.livestats.IsDownloadingLongestDistanceScore_ToOverwriteLocal = false;
				player.stats.SetBestRunFromDL(response.Score, player);
				player.SaveThisPlayer();
				if (player.stats.GetScoreFromServerAndOverwriteLocalOne)
				{
					player.stats.GetScoreFromServerAndOverwriteLocalOne = false;
				}
			}
		}
		else
		{
			if (player.livestats.getLocalPlayersScoreFromleaderboard)
			{
				player.livestats.getLocalPlayersScoreFromleaderboard = false;
			}
			ProcessError(response.errortype);
		}
		IsWaitingForServer = false;
	}

	private void ProcessError(ServerRequestErrorType errortype)
	{
		switch (errortype)
		{
		case ServerRequestErrorType.NoInternet:
			BlockRequestUntilThisTime = BlockRequestUntilThisTime.AddMinutes(1.0);
			ResetAllTimes_InternetWasDisconnected = true;
			break;
		case ServerRequestErrorType.ServerTimeOut:
			BlockRequestUntilThisTime = BlockRequestUntilThisTime.AddMinutes(NetworkDataVariables.MinutesToWaitIfServerTimedOut);
			break;
		}
	}

	public void EGGONE_MOVEME_SubmittedNewScoreToServerRequest(Del_ServerRespondedToSubmitNewHighScore indelegate, SubmitToLeaderBoardRequest leaderboardrequest, Player player)
	{
	}

	public void ServerRespondedToSubmitNewHighScore(SubmitToLeaderBoardResponse response, Player player)
	{
		if (response.errortype == ServerRequestErrorType.NoError_EverythingIsGreat)
		{
			if (CurrentLeaderBoardPollID > 0)
			{
				player.stats.EventScoreSubmitted(CurrentLeaderBoardPollID, CurrentEventScorePolled, player);
				CurrentLeaderBoardPollID = -1;
				player.worldbossstatus.SetCoOpScore(CurrentLeaderBoardPollID, response.Score);
			}
			else if (player.stats.GetBestDistance_DisplayInt() == response.Score)
			{
				player.stats.BestScoreHasBeenSubmittedToLEaderboard = true;
			}
		}
		else if (response.errortype == ServerRequestErrorType.EventWasNoLongerRunningWhenScoreWasSubmitted)
		{
			if (CurrentLeaderBoardPollID > 0)
			{
				player.stats.RetireEventScoreSubmitted(CurrentLeaderBoardPollID, player);
				CurrentLeaderBoardPollID = -1;
			}
		}
		else if (response.errortype == ServerRequestErrorType.EventNoMoreAttempts)
		{
			if (CurrentLeaderBoardPollID > 0)
			{
				player.stats.RetireEventScoreSubmitted(CurrentLeaderBoardPollID, player);
				CurrentLeaderBoardPollID = -1;
				List<string> list = new List<string>();
				list.Add("EVENT SCORE NOT ADDED");
				list.Add("THE MAXIMUM ATTEMPTS ON THE EVENT HAS BEEN REACHED. PLEASE WAIT UNTIL THE NEXT EVENT STARTS. THE SCOR LOGGED ON THE SERVER WILL OVERRID YOUR LOCAL ONE");
				Message_Error_General messageToAdd = new Message_Error_General(list, "MAXIMUM EVENT ENTRIES REACHED", "LAST EVENT SCORE NOT ADDED");
				PendingMessages.AddNewmessage(messageToAdd, player);
			}
		}
		else
		{
			ProcessError(response.errortype);
		}
		player.stats.NewEventScoreHasBeenSubmitted = true;
		IsWaitingForServer = false;
	}

	public void EGGONE_MOVEME_RequestLeaderboard(GetLeaderBoardRequest leaderboardrequest, Player player, Del_ServerRespondedToLeaderBoardRequest indelegate, LEADERBOARDTYPE leaderboardtype)
	{
		List<LeaderBoardEntry> leaderboardentries = new List<LeaderBoardEntry>();
		GetLeaderBoardResponse leaderboardresponse = new GetLeaderBoardResponse(leaderboardentries);
		indelegate(leaderboardresponse, player);
	}

	public void ServerRespondedToLeaderBoardRequest(GetLeaderBoardResponse leaderboardresponse, Player player)
	{
		if (leaderboardresponse.errortype == ServerRequestErrorType.NoError_EverythingIsGreat)
		{
			if (leaderboardresponse.leaderboardtype == LEADERBOARDTYPE.Event)
			{
				EventLeaderboardManager.SetEventLeaderboardFromServerResponse(leaderboardresponse, player);
			}
			else
			{
				player.livestats.AssignLeaderBoard(leaderboardresponse.leaderboardentries, leaderboardresponse.leaderboardtype);
				LeaderBoardSorter.SortLeaderboardEntriesToFindPlayer_ServerFresh(player, player.livestats.Friendleaderboardentries, LEADERBOARDTYPE.Friends);
			}
		}
		else
		{
			if (leaderboardresponse.leaderboardtype == LEADERBOARDTYPE.Event)
			{
				EventLeaderboardManager.RequestLeaderBoardNow = false;
				EventLeaderboardManager.GettingEventLeaderBoard = false;
			}
			ProcessError(leaderboardresponse.errortype);
		}
		IsWaitingForServer = false;
	}

	public string GetCS(int Score)
	{
		string text = ((Score * 3 - 10) * 2 - 206).ToString();
		if (text.Length > 1)
		{
			char value = text[0];
			char value2 = text[text.Length - 1];
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < text.Length; i++)
			{
				if (i == 0)
				{
					stringBuilder.Append(value2);
				}
				else if (i == text.Length - 1)
				{
					stringBuilder.Append(value);
				}
				else
				{
					stringBuilder.Append(text[i]);
				}
			}
			text = stringBuilder.ToString();
		}
		return text;
	}
}
