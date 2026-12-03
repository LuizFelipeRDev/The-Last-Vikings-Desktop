using System;
using Spring.Comms.Request;

namespace Spring.Comms.Response;

public class IAP_GoogleResponseHandler : ClientResponseHandler<IAP_GoogleCheckResponse>
{
	public GetPixID LoginData;

	public override void HandleResponse(IAP_GoogleCheckResponse inResponse)
	{
		Console.WriteLine(inResponse);
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
		base.HandleFailedResponse(inFailedResponse);
	}
}
