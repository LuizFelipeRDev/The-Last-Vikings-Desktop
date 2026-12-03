using System;

namespace Spring.Comms.Response;

public class Get_GameEventLeaderBoard_Handler : ClientResponseHandler<Get_GameEventLeaderBoard_Response>
{
	public override void HandleResponse(Get_GameEventLeaderBoard_Response inResponse)
	{
		Console.WriteLine(inResponse);
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
		base.HandleFailedResponse(inFailedResponse);
	}
}
