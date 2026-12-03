using System;
using Spring.Comms.Request;

namespace Spring.Comms.Response;

public class Get_GameEventGetAllEventsIDsFromVersion_Handler : ClientResponseHandler<GameEvents_GetGameEventIDsFromCurrentVersion_Response>
{
	public GetPixID LoginData;

	public override void HandleResponse(GameEvents_GetGameEventIDsFromCurrentVersion_Response inResponse)
	{
		Console.WriteLine(inResponse);
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
		base.HandleFailedResponse(inFailedResponse);
	}
}
