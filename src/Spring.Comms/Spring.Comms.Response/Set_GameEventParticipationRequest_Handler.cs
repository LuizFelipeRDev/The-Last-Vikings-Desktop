using System;

namespace Spring.Comms.Response;

public class Set_GameEventParticipationRequest_Handler : ClientResponseHandler<Set_GameEventParticipationRequest_Return>
{
	public override void HandleResponse(Set_GameEventParticipationRequest_Return inResponse)
	{
		Console.WriteLine(inResponse);
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
		base.HandleFailedResponse(inFailedResponse);
	}
}
