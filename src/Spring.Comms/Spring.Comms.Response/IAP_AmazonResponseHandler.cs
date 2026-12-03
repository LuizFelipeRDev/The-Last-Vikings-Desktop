using System;

namespace Spring.Comms.Response;

public class IAP_AmazonResponseHandler : ClientResponseHandler<IAP_AmazonCheckResponse>
{
	public override void HandleResponse(IAP_AmazonCheckResponse inResponse)
	{
		Console.WriteLine(inResponse);
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
		base.HandleFailedResponse(inFailedResponse);
	}
}
