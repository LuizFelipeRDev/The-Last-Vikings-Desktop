using System.Threading;
using Spring.Comms.Request;

namespace Spring.Comms.Response;

public class CheckPixBoxOutboxResponseHandler : ClientResponseHandler<CheckPixBoxOutboxResponse>
{
	public override void HandleResponse(CheckPixBoxOutboxResponse inResponse)
	{
		if (inResponse.PMSG == null)
		{
			Thread.Sleep(SpringCommManager.Singleton.mPixBoxCheckTime);
			SpringCommManager.Singleton.CheckOutbox();
		}
		else
		{
			SpringCommManager.Singleton.ConfirmOutbox(inResponse.PMSG);
		}
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
		Thread.Sleep(SpringCommManager.Singleton.mPixBoxCheckTime);
		SpringCommManager.Singleton.CheckOutbox();
	}
}
