using System.Collections.Generic;
using System.Threading;
using Spring.Comms.Interface;
using Spring.Comms.Request;

namespace Spring.Comms.Response;

public class CheckPixBoxInboxResponseHandler : ClientResponseHandler<CheckPixBoxInboxResponse>
{
	public override void HandleResponse(CheckPixBoxInboxResponse inResponse)
	{
		if (inResponse.PMSG == null)
		{
			Thread.Sleep(SpringCommManager.Singleton.mPixBoxCheckTime);
			SpringCommManager.Singleton.CheckInbox();
			return;
		}
		List<string> list = new List<string>();
		for (int i = 0; i < inResponse.PMSG.Count; i++)
		{
			PixPackage inPixMsg = inResponse.PMSG[i];
			bool flag = true;
			foreach (SpringPixBoxInteface pixBox in SpringPixBoxIntefaceManager.Singleton.PixBoxList)
			{
				flag &= pixBox.MsgRecieved(inPixMsg);
			}
		}
		SpringCommManager.Singleton.ConfirmPackage(inResponse.PMSG);
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
	}
}
