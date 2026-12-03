using System;

namespace Spring.Comms.Response;

public class Set_GameEventSubmitEventRequest_Handler : ClientResponseHandler<Set_GameEventSubmitEventRequest_Response>
{
	public override void HandleResponse(Set_GameEventSubmitEventRequest_Response inResponse)
	{
		Console.WriteLine(inResponse);
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
		base.HandleFailedResponse(inFailedResponse);
	}
}
