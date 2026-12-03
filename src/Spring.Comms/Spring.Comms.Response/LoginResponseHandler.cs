using System;
using Spring.Comms.Interface;
using Spring.Comms.Request;

namespace Spring.Comms.Response;

public class LoginResponseHandler : ClientResponseHandler<LoginResponse>
{
	private SpringCommManager SpringCommManager;

	public Login LoginData;

	public LoginResponseHandler(SpringCommManager inSpringCommManager)
	{
		SpringCommManager = inSpringCommManager;
	}

	public override void HandleResponse(LoginResponse inResponse)
	{
		Console.WriteLine(inResponse);
		foreach (SpringTCPSocketInterface socketList in SpringCommManager.TCPSocketInterManager.SocketLists)
		{
			socketList.LoginSucceded(inResponse);
		}
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
		base.HandleFailedResponse(inFailedResponse);
		foreach (SpringTCPSocketInterface socketList in SpringCommManager.TCPSocketInterManager.SocketLists)
		{
			socketList.LoginFailed(inFailedResponse);
		}
	}
}
