using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Leaderboard;

namespace TinyNiceVikings.Server;

internal class DoAddUpdateToPVPBoard
{
	private LeaderBoardEvents.Del_ServerRespondedToSubmitNewHighScore delegateCallback;

	private Player Player;

	private AddUpdateToPVPBoard DataPacket;

	public DoAddUpdateToPVPBoard(LeaderBoardEvents.Del_ServerRespondedToSubmitNewHighScore inDelegate, SubmitToLeaderBoardRequest inRequest, Player inPlayer)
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
			SubmitToLeaderBoardResponse response = new SubmitToLeaderBoardResponse(ServerRequestErrorType.NoInternet, DataPacket.SCORE);
			delegateCallback(response, Player);
			return;
		}
		string nAME = "";
		if (Player.socialData.DisplayNameHasBeenSet)
		{
			nAME = Player.socialData.GetMainDisplayName();
		}
		DataPacket = new AddUpdateToPVPBoard
		{
			SCORE = inRequest.LeaderBoardScore,
			CS = inRequest.CS,
			NAME = nAME
		};
		if (!SpringCommManager.Singleton.DoRequest<AddUpdateToPVPBoardResponse>(DataPacket, CallToDelegate))
		{
			SubmitToLeaderBoardResponse response2 = new SubmitToLeaderBoardResponse(ServerRequestErrorType.NoInternet, DataPacket.SCORE);
			delegateCallback(response2, Player);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is AddUpdateToPVPBoardResponse))
		{
			SubmitToLeaderBoardResponse response = new SubmitToLeaderBoardResponse(ServerRequestErrorType.NoInternet, DataPacket.SCORE);
			delegateCallback(response, Player);
		}
		else
		{
			SubmitToLeaderBoardResponse response2 = new SubmitToLeaderBoardResponse(ServerRequestErrorType.NoError_EverythingIsGreat, DataPacket.SCORE);
			delegateCallback(response2, Player);
		}
	}
}
