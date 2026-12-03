using System.Threading;
using Spring.Comms.Request;

namespace Spring.Comms.Response;

public class ConfirmPixBoxInboxResponseHandler : ClientResponseHandler<ConfirmPixBoxInboxResponse>
{
	public override void HandleResponse(ConfirmPixBoxInboxResponse inResponse)
	{
		Thread.Sleep(SpringCommManager.Singleton.mPixBoxCheckTime);
		SpringCommManager.Singleton.CheckInbox();
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
		Thread.Sleep(SpringCommManager.Singleton.mPixBoxCheckTime);
		SpringCommManager.Singleton.CheckInbox();
	}
}
