using Spring.Comms;
using Spring.Comms.Errors;
using Spring.Comms.Request;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.SignInContainer;

namespace TinyNiceVikings.Server;

internal class DoSecondaryAccountLogin
{
	private SocialRequestManager.DEL_ServerRespondedRegisterAccountRequest delegateCallback;

	private Player Player;

	private string SubAccessToken;

	private string SubAccUID;

	private string PixonaID;

	private SocialType sType;

	private static char NameDelimeters = ':';

	public DoSecondaryAccountLogin(RegisterAccountRequest inReq, SocialRequestManager.DEL_ServerRespondedRegisterAccountRequest inCallback, Player inPlayer)
	{
		Player = inPlayer;
		SubAccessToken = inReq.AccessToken;
		sType = inReq.socialtypeToAdd;
		SubAccUID = inReq.SubAccountUID;
		delegateCallback = inCallback;
		PixonaID = inReq.ExistingPixonaID;
		DoRequest(inReq);
	}

	public void DoRequest(RegisterAccountRequest request)
	{
		string subAccessToken = SubAccessToken;
		string inPixonaID = "";
		bool HasThisID = false;
		string text = SocialTypes.PrependReturn(SocialType.Pixona, Player.socialData.GetThisUID(SocialType.Pixona, out HasThisID));
		if (HasThisID)
		{
			inPixonaID = text;
		}
		string text2 = "";
		string text3 = SocialTypes.PrependReturn(sType, SubAccUID);
		text3 = text3.Replace(':', '_');
		if (Player.socialData.DisplayNameHasBeenSet)
		{
			text2 = Player.socialData.GetMainDisplayName();
			text3 = text3 + ":" + text2;
		}
		if (!HasThisID)
		{
			delegateCallback(new RegisterAccountResponse
			{
				errortype = ServerRequestErrorType.NoInternet
			}, Player, sType);
		}
		else if (!SpringCommManager.Singleton.LoginWithSubAccount(subAccessToken, sType, CallToDelegate, inPixonaID, text3))
		{
			delegateCallback(new RegisterAccountResponse
			{
				errortype = ServerRequestErrorType.NoInternet
			}, Player, sType);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is Sub_LoginResponse { PIXID: var pIXID, ATOK: var aTOK }))
		{
			if (!(inResponse is ErrorDataPacket errorDataPacket))
			{
				delegateCallback(new RegisterAccountResponse
				{
					errortype = ServerRequestErrorType.ServerTimeOut
				}, Player, sType);
			}
			else if (errorDataPacket.MsgHeadStacks[0] == CommsError.NO_CONNECTION || errorDataPacket.MsgHeadStacks[0] == CommsError.TIMEOUT)
			{
				delegateCallback(new RegisterAccountResponse
				{
					errortype = ServerRequestErrorType.ServerTimeOut
				}, Player, sType);
			}
			else if (errorDataPacket.MsgHeadStacks[0] == LoginError.FACEBOOK_PIX_ID_CONFLICT)
			{
				delegateCallback(new RegisterAccountResponse
				{
					errortype = ServerRequestErrorType.Facebook_WrongPixID
				}, Player, sType);
			}
			else if (errorDataPacket.MsgHeadStacks[0] == LoginError.FACEBOOK_PROVIDER_FAIL)
			{
				delegateCallback(new RegisterAccountResponse
				{
					errortype = ServerRequestErrorType.Facebook_RejectAToken
				}, Player, sType);
			}
			return;
		}
		string originalVikingsID = "";
		string originalVikingsAccessToken = "";
		string originalPixonaID;
		if (pIXID.IndexOf(NameDelimeters) > -1)
		{
			string[] array = pIXID.Split(NameDelimeters);
			string[] array2 = aTOK.Split(NameDelimeters);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				if (SocialTypes.GetSocialTypeFromID(text) == SocialType.Vikings_UID)
				{
					text = SocialTypes.StripPrepend(text);
					string text2 = array2[i];
					originalVikingsAccessToken = text2;
					originalVikingsID = text;
					break;
				}
			}
			originalPixonaID = SocialTypes.StripPrepend(array[0]);
			string text3 = SocialTypes.StripPrepend(array2[0]);
		}
		else
		{
			originalPixonaID = SocialTypes.StripPrepend(pIXID);
		}
		delegateCallback(new RegisterAccountResponse
		{
			errortype = ServerRequestErrorType.NoError_EverythingIsGreat,
			OriginalPixonaID = originalPixonaID,
			OriginalVikingsAccessToken = originalVikingsAccessToken,
			OriginalVikingsID = originalVikingsID
		}, Player, sType);
	}
}
