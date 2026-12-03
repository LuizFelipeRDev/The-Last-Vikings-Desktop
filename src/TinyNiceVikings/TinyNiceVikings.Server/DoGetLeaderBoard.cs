using System.Collections.Generic;
using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Leaderboard;

namespace TinyNiceVikings.Server;

internal class DoGetLeaderBoard
{
	private LeaderBoardEvents.Del_ServerRespondedToLeaderBoardRequest delegateCallback;

	private Player Player;

	private LEADERBOARDTYPE LBType;

	public DoGetLeaderBoard(GetLeaderBoardRequest request, Player inPlayer, LeaderBoardEvents.Del_ServerRespondedToLeaderBoardRequest inDelegate, LEADERBOARDTYPE inLeaderBoardtype)
	{
		delegateCallback = inDelegate;
		Player = inPlayer;
		LBType = inLeaderBoardtype;
		DoRequest(request);
	}

	public void DoRequest(GetLeaderBoardRequest request)
	{
		bool HasThisID = false;
		string iD = SocialTypes.PrependReturn(SocialType.Vikings_UID, Player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID));
		if (!HasThisID)
		{
			GetLeaderBoardResponse leaderboardresponse = new GetLeaderBoardResponse(ServerRequestErrorType.NoInternet, LBType);
			delegateCallback(leaderboardresponse, Player);
			return;
		}
		GetLeaderBoard getLeaderBoard = new GetLeaderBoard();
		getLeaderBoard.ID = iD;
		getLeaderBoard.IDSTOGET = new List<string>();
		if (request.FriendVikingIDs != null)
		{
			foreach (string friendVikingID in request.FriendVikingIDs)
			{
				getLeaderBoard.IDSTOGET.Add(SocialTypes.PrependReturn(SocialType.Vikings_UID, friendVikingID));
			}
		}
		getLeaderBoard.NOENT = request.NumberOfEntriesToGet;
		getLeaderBoard.START = request.StartPointRelativeToMe;
		getLeaderBoard.LTYPE = request.leaderbaordtypeToGet;
		if (!SpringCommManager.Singleton.DoRequest<GetLeaderBoard_Response>(getLeaderBoard, CallToDelegate))
		{
			GetLeaderBoardResponse leaderboardresponse2 = new GetLeaderBoardResponse(ServerRequestErrorType.NoInternet, LBType);
			delegateCallback(leaderboardresponse2, Player);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is GetLeaderBoard_Response getLeaderBoard_Response))
		{
			GetLeaderBoardResponse leaderboardresponse = new GetLeaderBoardResponse(ServerRequestErrorType.NoInternet, LBType);
			delegateCallback(leaderboardresponse, Player);
			return;
		}
		List<LeaderBoardEntry> list = new List<LeaderBoardEntry>();
		if (getLeaderBoard_Response.LBES != null)
		{
			string text = "";
			foreach (LBE_Packet lBE in getLeaderBoard_Response.LBES)
			{
				lBE.ID = SocialTypes.StripPrepend(lBE.ID);
				text = "";
				if (lBE.Name != null)
				{
					text = lBE.Name;
				}
				list.Add(new LeaderBoardEntry(lBE.Score, text, lBE.ID, SocialType.Vikings_UID)
				{
					GlobalPosition = lBE.Rank + 1
				});
			}
		}
		GetLeaderBoardResponse getLeaderBoardResponse = new GetLeaderBoardResponse(list);
		getLeaderBoardResponse.leaderboardtype = LBType;
		delegateCallback(getLeaderBoardResponse, Player);
	}
}
