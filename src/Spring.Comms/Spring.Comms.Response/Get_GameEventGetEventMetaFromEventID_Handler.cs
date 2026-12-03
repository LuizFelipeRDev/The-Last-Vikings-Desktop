using System;
using Spring.Comms.Core.GameEvents;
using Spring.Comms.Request;

namespace Spring.Comms.Response;

public class Get_GameEventGetEventMetaFromEventID_Handler : ClientResponseHandler<Get_GameEventGetEventMetaFromEventID_Response>
{
	public GetPixID LoginData;

	public override void HandleResponse(Get_GameEventGetEventMetaFromEventID_Response inResponse)
	{
		EventBase eventBase = null;
		if (inResponse.SEME != null && inResponse.SEME.Length > 30)
		{
			eventBase = EventBase.GetEventBaseFromStringArr(inResponse.SEME);
		}
		Console.WriteLine(inResponse);
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
		base.HandleFailedResponse(inFailedResponse);
	}
}
