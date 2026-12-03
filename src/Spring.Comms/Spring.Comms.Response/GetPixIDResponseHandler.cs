using System;
using Spring.Comms.Request;

namespace Spring.Comms.Response;

public class GetPixIDResponseHandler : ClientResponseHandler<GetPixIDResponse>
{
	public GetPixID LoginData;

	public override void HandleResponse(GetPixIDResponse inResponse)
	{
		Console.WriteLine(inResponse);
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
		base.HandleFailedResponse(inFailedResponse);
	}
}
