using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Leaderboard;

namespace TinyNiceVikings.Server;

internal class DoAddUpdateToLeaderBoard
{
	private LeaderBoardEvents.Del_ServerRespondedToSubmitNewHighScore delegateCallback;

	private Player Player;

	private AddUpdateToLeaderBoard DataPacket;

	public DoAddUpdateToLeaderBoard(LeaderBoardEvents.Del_ServerRespondedToSubmitNewHighScore inDelegate, SubmitToLeaderBoardRequest inRequest, Player inPlayer)
	{
		delegateCallback = inDelegate;
		Player = inPlayer;
		DoRequest(inRequest);
	}

	public void DoRequest(SubmitToLeaderBoardRequest inRequest)
	{
		bool HasThisID = false;
		string iD = SocialTypes.PrependReturn(SocialType.Vikings_UID, Player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID));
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
		DataPacket = new AddUpdateToLeaderBoard
		{
			ID = iD,
			SCORE = inRequest.LeaderBoardScore,
			NAME = nAME,
			CS = inRequest.CS
		};
		if (!SpringCommManager.Singleton.DoRequest<AddUpdateToLeaderBoardResponse>(DataPacket, CallToDelegate))
		{
			SubmitToLeaderBoardResponse response2 = new SubmitToLeaderBoardResponse(ServerRequestErrorType.NoInternet, DataPacket.SCORE);
			delegateCallback(response2, Player);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is AddUpdateToLeaderBoardResponse))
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
