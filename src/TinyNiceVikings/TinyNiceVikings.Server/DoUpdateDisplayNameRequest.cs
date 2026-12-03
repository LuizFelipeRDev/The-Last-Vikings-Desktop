using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.SignInContainer;

namespace TinyNiceVikings.Server;

internal class DoUpdateDisplayNameRequest
{
	private Player Player;

	private SocialRequestManager.DEL_ServerRespondedToRegisterNameRequest delegateCallback;

	private UpdateDisplayNameRequest DataPacket;

	public DoUpdateDisplayNameRequest(UpdateMyDisplayNameRequest inRequest, Player inPlayer, SocialRequestManager.DEL_ServerRespondedToRegisterNameRequest inDelegate)
	{
		delegateCallback = inDelegate;
		Player = inPlayer;
		DoRequest(inRequest);
	}

	public void DoRequest(UpdateMyDisplayNameRequest inRequest)
	{
		DataPacket = new UpdateDisplayNameRequest
		{
			NAME = inRequest.name
		};
		if (!SpringCommManager.Singleton.DoRequest<UpdateDisplayNameResponse>(DataPacket, CallToDelegate))
		{
			UpdateMyDisplayNameResponse response = new UpdateMyDisplayNameResponse
			{
				errortype = ServerRequestErrorType.NoInternet
			};
			delegateCallback(response, Player);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is UpdateDisplayNameResponse))
		{
			UpdateMyDisplayNameResponse response = new UpdateMyDisplayNameResponse
			{
				errortype = ServerRequestErrorType.NoInternet
			};
			delegateCallback(response, Player);
		}
		else
		{
			UpdateMyDisplayNameResponse response2 = new UpdateMyDisplayNameResponse
			{
				errortype = ServerRequestErrorType.NoError_EverythingIsGreat
			};
			delegateCallback(response2, Player);
		}
	}
}
