using Spring.Comms.Request;

namespace Spring.Comms.Response;

public class SendPixBoxConvoPackResponseHandler : ClientResponseHandler<SendPixBoxConvoPackResponse>
{
	public override void HandleResponse(SendPixBoxConvoPackResponse inResponse)
	{
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
	}
}
