using System;
using Spring.Comms.Interface;
using Spring.Comms.Request;

namespace Spring.Comms.Response;

public class SesssionFinalizeResponseHandler : ClientResponseHandler<SessionFinalizeResponse>
{
	private SpringCommManager SpringCommManager;

	public SesssionFinalizeResponseHandler(SpringCommManager inSpringCommManager)
	{
		SpringCommManager = inSpringCommManager;
	}

	public override void HandleResponse(SessionFinalizeResponse inResponse)
	{
		Console.WriteLine(inResponse.SUCCED);
		foreach (SpringTCPSocketInterface socketList in SpringCommManager.TCPSocketInterManager.SocketLists)
		{
			socketList.SessionConnected();
		}
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
		foreach (SpringTCPSocketInterface socketList in SpringCommManager.TCPSocketInterManager.SocketLists)
		{
			socketList.SessionDisconnected();
		}
	}
}
