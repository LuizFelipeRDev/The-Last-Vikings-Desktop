using Spring.Comms.Interface;
using Spring.Comms.Request;

namespace Spring.Comms.Response;

public class SendPixBoxPackageResponseHandler : ClientResponseHandler<SendPixBoxPackageResponse>
{
	public override void HandleResponse(SendPixBoxPackageResponse inResponse)
	{
		foreach (SpringPixBoxInteface pixBox in SpringPixBoxIntefaceManager.Singleton.PixBoxList)
		{
			pixBox.MsgSent(inResponse.PPID, inResponse.PLOH);
		}
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
		foreach (SpringPixBoxInteface pixBox in SpringPixBoxIntefaceManager.Singleton.PixBoxList)
		{
			pixBox.MsgSentFailed();
		}
	}
}
