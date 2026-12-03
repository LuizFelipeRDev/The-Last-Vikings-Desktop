using System.Collections.Generic;
using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Friends;

namespace TinyNiceVikings.Server;

internal class DoGetSocialDataFromFaceID
{
	private Player Player;

	private GetSocialDataFromFaceID RequestData;

	private GetPixonaAndVikingIDRequestManager.DEL_ServerResondedToGetPixonaAndVikingIDRequest delegateCallback;

	public DoGetSocialDataFromFaceID(GetID_Request inRequest, Player _player, GetPixonaAndVikingIDRequestManager.DEL_ServerResondedToGetPixonaAndVikingIDRequest inDelegate)
	{
		Player = _player;
		delegateCallback = inDelegate;
		DoRequest(inRequest);
	}

	public void DoRequest(GetID_Request inRequest)
	{
		if (inRequest.FacebookIDentifiers.Count == 0)
		{
			GetIDResponse getIDResponse = new GetIDResponse();
			getIDResponse.errortype = ServerRequestErrorType.NoInternet;
			delegateCallback(getIDResponse);
			return;
		}
		GetSocialDataFromFaceID getSocialDataFromFaceID = new GetSocialDataFromFaceID();
		getSocialDataFromFaceID.FACEID = new List<string>();
		for (int i = 0; i < inRequest.FacebookIDentifiers.Count; i++)
		{
			string text = "";
			text = ((inRequest.SocialIdentifiers.Count <= i) ? SocialTypes.PrependReturn(SocialType.Facebook, inRequest.FacebookIDentifiers[i]) : SocialTypes.PrependReturn(inRequest.SocialIdentifiers[i], inRequest.FacebookIDentifiers[i]));
			getSocialDataFromFaceID.FACEID.Add(text);
		}
		RequestData = getSocialDataFromFaceID;
		if (!SpringCommManager.Singleton.DoRequest<GetSocialDataFromFaceIDResponse>(getSocialDataFromFaceID, CallToDelegate))
		{
			GetIDResponse getIDResponse2 = new GetIDResponse();
			getIDResponse2.errortype = ServerRequestErrorType.NoInternet;
			delegateCallback(getIDResponse2);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is GetSocialDataFromFaceIDResponse getSocialDataFromFaceIDResponse))
		{
			GetIDResponse getIDResponse = new GetIDResponse();
			getIDResponse.errortype = ServerRequestErrorType.NoInternet;
			delegateCallback(getIDResponse);
			return;
		}
		GetIDResponse getIDResponse2 = new GetIDResponse();
		getIDResponse2.errortype = ServerRequestErrorType.NoError_EverythingIsGreat;
		getIDResponse2.vikingusers = new List<VikingUser>();
		foreach (Dictionary<SocialType, string> item in getSocialDataFromFaceIDResponse.RETURNMAP)
		{
			try
			{
				string inID = item[SocialType.Vikings_UID];
				string inID2 = item[SocialType.Pixona];
				string inID3 = item[SocialType.Facebook];
				VikingUser vikingUser = new VikingUser();
				vikingUser.VikingsUID = SocialTypes.StripPrepend(inID);
				vikingUser.PixonaUID = SocialTypes.StripPrepend(inID2);
				vikingUser.FaceBookUID = SocialTypes.StripPrepend(inID3);
				getIDResponse2.vikingusers.Add(vikingUser);
			}
			catch
			{
			}
		}
		delegateCallback(getIDResponse2);
	}
}
