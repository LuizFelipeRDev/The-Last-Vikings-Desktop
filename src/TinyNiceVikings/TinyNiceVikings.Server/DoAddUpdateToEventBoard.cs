using System;
using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Leaderboard;

namespace TinyNiceVikings.Server;

internal class DoAddUpdateToEventBoard
{
	private LeaderBoardEvents.Del_ServerRespondedToSubmitNewHighScore delegateCallback;

	private Player Player;

	private UpdateEventFromServer DataPacket;

	public DoAddUpdateToEventBoard(LeaderBoardEvents.Del_ServerRespondedToSubmitNewHighScore inDelegate, SubmitToLeaderBoardRequest inRequest, Player inPlayer)
	{
		delegateCallback = inDelegate;
		Player = inPlayer;
		DoRequest(inRequest);
	}

	public void DoRequest(SubmitToLeaderBoardRequest inRequest)
	{
		bool HasThisID = false;
		string text = SocialTypes.PrependReturn(SocialType.Vikings_UID, Player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID));
		if (!HasThisID)
		{
			SubmitToLeaderBoardResponse response = new SubmitToLeaderBoardResponse(ServerRequestErrorType.NoInternet, DataPacket.SC);
			delegateCallback(response, Player);
			return;
		}
		string nAME = "";
		if (Player.socialData.DisplayNameHasBeenSet)
		{
			nAME = Player.socialData.GetMainDisplayName();
		}
		DataPacket = new UpdateEventFromServer
		{
			SC = inRequest.LeaderBoardScore,
			CS = inRequest.CS,
			NAME = nAME,
			EID = inRequest.LeaderboardID.ToString()
		};
		if (!SpringCommManager.Singleton.DoRequest<UpdateEventFromServerResponse>(DataPacket, CallToDelegate))
		{
			SubmitToLeaderBoardResponse response2 = new SubmitToLeaderBoardResponse(ServerRequestErrorType.NoInternet, DataPacket.SC);
			delegateCallback(response2, Player);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is UpdateEventFromServerResponse updateEventFromServerResponse))
		{
			ErrorDataPacket errorDataPacket = inResponse as ErrorDataPacket;
			SubmitToLeaderBoardResponse submitToLeaderBoardResponse = new SubmitToLeaderBoardResponse(ServerRequestErrorType.NoInternet, 0);
			if (errorDataPacket != null)
			{
				if (errorDataPacket.MsgHeadStacks[0] == "ATTEMPTS DONE")
				{
					Console.WriteLine("NO MORE ATTEMPTS");
					submitToLeaderBoardResponse.errortype = ServerRequestErrorType.EventNoMoreAttempts;
				}
				if (errorDataPacket.MsgHeadStacks[0] == "NO EVENT TO GET!!")
				{
					Console.WriteLine("NO EVENT");
					submitToLeaderBoardResponse.errortype = ServerRequestErrorType.NoEventWasFound;
				}
				if (errorDataPacket.MsgHeadStacks[0] == "EVENT NOT RUNNING!!")
				{
					Console.WriteLine("EVENT NOT RUNNING");
					submitToLeaderBoardResponse.errortype = ServerRequestErrorType.EventWasNoLongerRunningWhenScoreWasSubmitted;
				}
			}
			delegateCallback(submitToLeaderBoardResponse, Player);
		}
		else
		{
			SubmitToLeaderBoardResponse response = new SubmitToLeaderBoardResponse(ServerRequestErrorType.NoError_EverythingIsGreat, updateEventFromServerResponse.FULL_SCORE);
			delegateCallback(response, Player);
		}
	}
}
