using System;

namespace Spring.Comms.Response;

public class Set_GameEventCollectReward_Handler : ClientResponseHandler<Set_GameEventCollectReward_Return>
{
	public override void HandleResponse(Set_GameEventCollectReward_Return inResponse)
	{
		Console.WriteLine(inResponse);
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
		base.HandleFailedResponse(inFailedResponse);
	}
}
