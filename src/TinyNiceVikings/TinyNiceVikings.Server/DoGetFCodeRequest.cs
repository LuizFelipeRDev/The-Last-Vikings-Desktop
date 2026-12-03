using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.SignInContainer;

namespace TinyNiceVikings.Server;

internal class DoGetFCodeRequest
{
	private Player Player;

	private SocialRequestManager.DEL_ServerRespondedToGetMyFriendCodeRequest delegateCallback;

	private GetFCodeRequest DataPacket;

	public DoGetFCodeRequest(GetMyFriendCodeRequest inRequest, SocialRequestManager.DEL_ServerRespondedToGetMyFriendCodeRequest inDelegate, Player player)
	{
		delegateCallback = inDelegate;
		Player = player;
		DoRequest();
	}

	public void DoRequest()
	{
		DataPacket = new GetFCodeRequest();
		if (!SpringCommManager.Singleton.DoRequest<GetFCodeRequestResponse>(DataPacket, CallToDelegate))
		{
			GetMyFriendCodeResponse response = new GetMyFriendCodeResponse
			{
				errortype = ServerRequestErrorType.NoInternet
			};
			delegateCallback(response, Player);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is GetFCodeRequestResponse getFCodeRequestResponse))
		{
			if (!(inResponse is ErrorDataPacket errorDataPacket))
			{
				GetMyFriendCodeResponse response = new GetMyFriendCodeResponse
				{
					errortype = ServerRequestErrorType.NoInternet
				};
				delegateCallback(response, Player);
			}
			else if (errorDataPacket.MsgHeadStacks[0] == "NO VIKING FRIEND" || errorDataPacket.MsgHeadStacks[0] == "NO VIKING FRIEND")
			{
				GetMyFriendCodeResponse response2 = new GetMyFriendCodeResponse
				{
					errortype = ServerRequestErrorType.SerchByFriendCode_UserDidNotExist
				};
				delegateCallback(response2, Player);
			}
			else
			{
				GetMyFriendCodeResponse response3 = new GetMyFriendCodeResponse
				{
					errortype = ServerRequestErrorType.NoInternet
				};
				delegateCallback(response3, Player);
			}
		}
		else
		{
			GetMyFriendCodeResponse response4 = new GetMyFriendCodeResponse
			{
				errortype = ServerRequestErrorType.NoError_EverythingIsGreat,
				FriendCode = getFCodeRequestResponse.FCOD
			};
			delegateCallback(response4, Player);
		}
	}
}
