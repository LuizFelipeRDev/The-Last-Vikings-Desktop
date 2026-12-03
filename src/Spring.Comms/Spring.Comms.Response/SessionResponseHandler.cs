using System.Threading;
using Spring.Comms.Errors;
using Spring.Comms.Request;

namespace Spring.Comms.Response;

public class SessionResponseHandler : ClientResponseHandler<SessionResponse>
{
	public static int SessionResponseRetry = 10;

	private SpringCommManager SpringCommManager;

	public string SCOMMKEY;

	public SessionResponseHandler(SpringCommManager inSpringCommManager)
	{
		SpringCommManager = inSpringCommManager;
	}

	public string GetMyCommunicationKey()
	{
		return "MYMOTHERFUCKINGKEY";
	}

	public override void HandleResponse(SessionResponse inResponse)
	{
		SessionResponseRetry = 10;
		SesssionFinalizeResponseHandler inHandler = new SesssionFinalizeResponseHandler(SpringCommManager);
		SessionFinalizeRequest inReq = new SessionFinalizeRequest
		{
			SCOMMKEY = SCOMMKEY,
			CSPK = GetMyCommunicationKey()
		};
		SpringCommManager.CRM.SendRequest(inReq, inHandler);
	}

	public override void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
		Thread.Sleep(100);
		if (inFailedResponse.MsgHeadStacks[0] == CommsError.NO_CONNECTION || inFailedResponse.MsgHeadStacks[0] == CommsError.TIMEOUT)
		{
			SpringCommManager.ReconnectSession();
		}
		else
		{
			SpringCommManager.ForceDisconnect();
		}
		base.HandleFailedResponse(inFailedResponse);
	}
}
