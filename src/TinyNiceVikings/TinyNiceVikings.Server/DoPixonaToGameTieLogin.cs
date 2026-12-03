using Spring.Comms;
using Spring.Comms.Errors;
using Spring.Comms.Request;
using TinyNiceVikings.Network;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow.PixonaSignIn;

namespace TinyNiceVikings.Server;

internal class DoPixonaToGameTieLogin
{
	private LeaderBoardEvents.Del_ServerRespondedToSubmitNewHighScore delegateCallback;

	private Player Player;

	private PixonaLogInManager PixLogMgr;

	private string PixonaID;

	public DoPixonaToGameTieLogin(PixonaLogInManager inPixLogMgr, Player inPlayer, string inPixonaID)
	{
		PixLogMgr = inPixLogMgr;
		Player = inPlayer;
		PixonaID = inPixonaID;
		DoRequest();
	}

	public void DoRequest()
	{
		string accessToken = Player.socialData.AccessToken;
		string pixonaID = PixonaID;
		bool HasThisID = false;
		string inSubAccID = SocialTypes.PrependReturn(SocialType.Vikings_UID, Player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID));
		if (!HasThisID)
		{
			PixLogMgr.PixonaSigninResponse("", "", ServerRequestErrorType.NoInternet);
		}
		else if (!SpringCommManager.Singleton.LoginWithSubAccount(accessToken, SocialType.Pixona, CallToDelegate, pixonaID, inSubAccID))
		{
			PixLogMgr.PixonaSigninResponse("", "", ServerRequestErrorType.NoInternet);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is Sub_LoginResponse sub_LoginResponse))
		{
			if (!(inResponse is ErrorDataPacket errorDataPacket))
			{
				PixLogMgr.PixonaSigninResponse("", "", ServerRequestErrorType.ServerTimeOut);
			}
			else if (errorDataPacket.MsgHeadStacks[0] == CommsError.NO_CONNECTION || errorDataPacket.MsgHeadStacks[0] == CommsError.TIMEOUT)
			{
				PixLogMgr.PixonaSigninResponse("", "", ServerRequestErrorType.ServerTimeOut);
			}
			else if (errorDataPacket.MsgHeadStacks[0] == LoginError.GAME_PIX_ID_CONFLICT)
			{
				PixLogMgr.PixonaSigninResponse("", "", ServerRequestErrorType.Facebook_WrongPixID);
			}
			else if (errorDataPacket.MsgHeadStacks[0] == LoginError.GAME_PROVIDER_FAIL)
			{
				PixLogMgr.PixonaSigninResponse("", "", ServerRequestErrorType.Facebook_RejectAToken);
			}
		}
		else if (sub_LoginResponse.PIXID == "")
		{
			PixLogMgr.PixonaSigninResponse("", "", ServerRequestErrorType.Facebook_WrongPixID);
		}
		else
		{
			PixLogMgr.PixonaSigninResponse(SocialTypes.StripPrepend(sub_LoginResponse.PIXID), sub_LoginResponse.ATOK, ServerRequestErrorType.NoError_EverythingIsGreat);
		}
	}
}
