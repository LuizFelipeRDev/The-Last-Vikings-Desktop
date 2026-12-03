using System.Collections.Generic;
using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Leaderboard;
using TinyNiceVikings.Network.Social;

namespace TinyNiceVikings.Server;

internal class DoGetPVPBoardFromSpecificID
{
	private LeaderBoardEvents.Del_ServerRespondedToSpecificScoreRequest delegateCallback;

	private Player Player;

	private LEADERBOARDTYPE LBType;

	public DoGetPVPBoardFromSpecificID(GetSpecificScoreByUID_Request request, Player inPlayer, LeaderBoardEvents.Del_ServerRespondedToSpecificScoreRequest inDelegate, LEADERBOARDTYPE inLeaderBoardtype)
	{
		delegateCallback = inDelegate;
		Player = inPlayer;
		LBType = inLeaderBoardtype;
		DoRequest(request);
	}

	public void DoRequest(GetSpecificScoreByUID_Request request)
	{
		bool HasThisID = false;
		string iD = SocialTypes.PrependReturn(SocialType.Vikings_UID, Player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID));
		if (!HasThisID)
		{
			GetSpecificScoreByUID_Response response = new GetSpecificScoreByUID_Response(ServerRequestErrorType.NoInternet);
			delegateCallback(response, Player, LBType);
			return;
		}
		GetPVPBoard getPVPBoard = new GetPVPBoard();
		getPVPBoard.ID = iD;
		getPVPBoard.IDSTOGET = new List<string>();
		getPVPBoard.IDSTOGET.Add(SocialTypes.PrependReturn(SocialType.Vikings_UID, request.socialUIDPair.Social_UID));
		getPVPBoard.NOENT = 0;
		getPVPBoard.START = 0;
		getPVPBoard.LTYPE = LEADERBOARDTYPE.Friends;
		if (!SpringCommManager.Singleton.DoRequest<GetPVPBoard_Response>(getPVPBoard, CallToDelegate))
		{
			GetSpecificScoreByUID_Response response2 = new GetSpecificScoreByUID_Response(ServerRequestErrorType.NoInternet);
			delegateCallback(response2, Player, LBType);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is GetPVPBoard_Response getPVPBoard_Response))
		{
			GetSpecificScoreByUID_Response response = new GetSpecificScoreByUID_Response(ServerRequestErrorType.NoInternet);
			delegateCallback(response, Player, LBType);
		}
		else if (getPVPBoard_Response.LBES.Count <= 0)
		{
			bool HasThisID = false;
			string thisUID = Player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
			GetSpecificScoreByUID_Response response2 = new GetSpecificScoreByUID_Response(new Social_ID_Pair(SocialType.Vikings_UID, thisUID), "WHAT IS CS?", 0);
			delegateCallback(response2, Player, LBType);
		}
		else
		{
			LBE_Packet lBE_Packet = getPVPBoard_Response.LBES[0];
			lBE_Packet.ID = SocialTypes.StripPrepend(lBE_Packet.ID);
			GetSpecificScoreByUID_Response response3 = new GetSpecificScoreByUID_Response(new Social_ID_Pair(SocialType.Vikings_UID, lBE_Packet.ID), "WHAT IS CS?", lBE_Packet.Score);
			delegateCallback(response3, Player, LBType);
		}
	}
}
