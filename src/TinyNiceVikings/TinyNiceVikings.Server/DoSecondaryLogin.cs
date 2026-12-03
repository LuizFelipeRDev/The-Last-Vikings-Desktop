using Spring.Comms;
using Spring.Comms.Errors;
using Spring.Comms.Request;
using TinyNiceVikings.Network;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow.PixonaSignIn;

namespace TinyNiceVikings.Server;

internal class DoSecondaryLogin
{
	private LeaderBoardEvents.Del_ServerRespondedToSubmitNewHighScore delegateCallback;

	private Player Player;

	private PixonaLogInManager PixLogMgr;

	private string SubAccessToken;

	private SocialType sType;

	private string PIXID = "";

	private static char NameDelimeters = ':';

	public DoSecondaryLogin(PixonaLogInManager inPixLogMgr, Player inPlayer, string inSubAccessToken, SocialType inStype)
	{
		PixLogMgr = inPixLogMgr;
		Player = inPlayer;
		SubAccessToken = inSubAccessToken;
		sType = inStype;
		DoRequest();
	}

	public void DoRequest()
	{
		string subAccessToken = SubAccessToken;
		bool HasThisID = false;
		string pIXID = SocialTypes.PrependReturn(SocialType.Pixona, Player.socialData.GetThisUID(SocialType.Pixona, out HasThisID));
		if (HasThisID)
		{
			PIXID = pIXID;
		}
		string text = "";
		string text2 = SocialTypes.PrependReturn(sType, Player.socialData.GetThisUID(sType, out HasThisID));
		text2 = text2.Replace(':', '_');
		if (Player.socialData.DisplayNameHasBeenSet)
		{
			text = Player.socialData.GetMainDisplayName();
			text2 = text2 + ":" + text;
		}
		if (!HasThisID)
		{
			PixLogMgr.PixonaSigninResponse("", "", ServerRequestErrorType.NoInternet);
		}
		else if (!SpringCommManager.Singleton.LoginWithSubAccount(subAccessToken, sType, CallToDelegate, PIXID, text2))
		{
			PixLogMgr.PixonaSigninResponse("", "", ServerRequestErrorType.NoInternet);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is Sub_LoginResponse { PIXID: var pIXID, ATOK: var text }))
		{
			if (!(inResponse is ErrorDataPacket errorDataPacket))
			{
				PixLogMgr.PixonaSigninResponse("", "", ServerRequestErrorType.ServerTimeOut);
			}
			else if (errorDataPacket.MsgHeadStacks[0] == CommsError.NO_CONNECTION || errorDataPacket.MsgHeadStacks[0] == CommsError.TIMEOUT)
			{
				PixLogMgr.PixonaSigninResponse("", "", ServerRequestErrorType.ServerTimeOut);
			}
			else if (errorDataPacket.MsgHeadStacks[0] == LoginError.FACEBOOK_PIX_ID_CONFLICT)
			{
				PixLogMgr.PixonaSigninResponse("", "", ServerRequestErrorType.Facebook_WrongPixID);
			}
			else if (errorDataPacket.MsgHeadStacks[0] == LoginError.FACEBOOK_PROVIDER_FAIL)
			{
				PixLogMgr.PixonaSigninResponse("", "", ServerRequestErrorType.Facebook_RejectAToken);
			}
			return;
		}
		string pixonaUID;
		if (pIXID.IndexOf(NameDelimeters) > -1)
		{
			string[] array = pIXID.Split(NameDelimeters);
			string[] array2 = text.Split(NameDelimeters);
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = array[i];
				if (SocialTypes.GetSocialTypeFromID(text2) == SocialType.Vikings_UID)
				{
					text2 = SocialTypes.StripPrepend(text2);
					string accessToken = array2[i];
					Player.socialData.AccessToken = accessToken;
					Player.socialData.ReplaceThisUID(SocialType.Vikings_UID, text2);
					Player.SaveThisPlayer();
					break;
				}
			}
			pixonaUID = SocialTypes.StripPrepend(array[0]);
			text = SocialTypes.StripPrepend(array2[0]);
		}
		else
		{
			if (PIXID == "")
			{
			}
			pixonaUID = SocialTypes.StripPrepend(pIXID);
		}
		PixLogMgr.PixonaSigninResponse(pixonaUID, text, ServerRequestErrorType.NoError_EverythingIsGreat);
	}
}
