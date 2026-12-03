using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.SignInContainer;

namespace TinyNiceVikings.Server;

internal class DoGetVikingsIDFromFriendCodeServer
{
	private SocialRequestManager.DEL_ServerRespondedToTryingToGetFriendWithCode delegateCallback;

	private Player Player;

	private GetVikIdFromFCodeRequest DataPacket;

	public DoGetVikingsIDFromFriendCodeServer(GetFriendWithFriendCodeRequest inRequest, Player inPlayer, SocialRequestManager.DEL_ServerRespondedToTryingToGetFriendWithCode inDelegate)
	{
		delegateCallback = inDelegate;
		Player = inPlayer;
		DoRequest(inRequest);
	}

	public void DoRequest(GetFriendWithFriendCodeRequest inRequest)
	{
		DataPacket = new GetVikIdFromFCodeRequest
		{
			FCOD = inRequest.FriendCode
		};
		if (!SpringCommManager.Singleton.DoRequest<GetVikIdFromFCodeResponse>(DataPacket, CallToDelegate))
		{
			GetFriendWithCodeResponse response = new GetFriendWithCodeResponse
			{
				errortype = ServerRequestErrorType.NoInternet
			};
			delegateCallback(response, Player);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is GetVikIdFromFCodeResponse getVikIdFromFCodeResponse))
		{
			if (!(inResponse is ErrorDataPacket errorDataPacket))
			{
				GetFriendWithCodeResponse response = new GetFriendWithCodeResponse
				{
					errortype = ServerRequestErrorType.NoInternet
				};
				delegateCallback(response, Player);
			}
			else if (errorDataPacket.MsgHeadStacks[0] == "NO VIKING FRIEND" || errorDataPacket.MsgHeadStacks[0] == "NO VIKING FRIEND")
			{
				GetFriendWithCodeResponse response2 = new GetFriendWithCodeResponse
				{
					errortype = ServerRequestErrorType.SerchByFriendCode_UserDidNotExist
				};
				delegateCallback(response2, Player);
			}
			else
			{
				GetFriendWithCodeResponse response3 = new GetFriendWithCodeResponse
				{
					errortype = ServerRequestErrorType.NoInternet
				};
				delegateCallback(response3, Player);
			}
		}
		else
		{
			GetFriendWithCodeResponse response4 = new GetFriendWithCodeResponse
			{
				errortype = ServerRequestErrorType.NoError_EverythingIsGreat,
				VikingsUID = SocialTypes.StripPrepend(getVikIdFromFCodeResponse.VIKID),
				DisplayName = getVikIdFromFCodeResponse.DNAME,
				PixonaUID = SocialTypes.StripPrepend(getVikIdFromFCodeResponse.PIXONA)
			};
			delegateCallback(response4, Player);
		}
	}
}
