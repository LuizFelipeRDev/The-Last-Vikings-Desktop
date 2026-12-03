using System;
using Spring.Comms.Request;

namespace Spring.Comms.Response;

public class IAP_IOSResponseHandler : ClientResponseHandler<IAP_IOSCheckResponse>
{
	public GetPixID LoginData;

	public override void HandleResponse(IAP_IOSCheckResponse inResponse)
	{
		Console.WriteLine(inResponse);
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
		base.HandleFailedResponse(inFailedResponse);
	}
}
