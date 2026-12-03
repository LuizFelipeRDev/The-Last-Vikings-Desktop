using System.Threading;
using Spring.Comms.Request;

namespace Spring.Comms.Response;

public class ConfirmPixBoxOutboxResponseHandler : ClientResponseHandler<ConfirmPixBoxOutboxResponse>
{
	public override void HandleResponse(ConfirmPixBoxOutboxResponse inResponse)
	{
		Thread.Sleep(SpringCommManager.Singleton.mPixBoxCheckTime);
		SpringCommManager.Singleton.CheckOutbox();
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
		Thread.Sleep(SpringCommManager.Singleton.mPixBoxCheckTime);
		SpringCommManager.Singleton.CheckOutbox();
	}
}
