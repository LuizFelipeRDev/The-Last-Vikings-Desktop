using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.PVP;

namespace TinyNiceVikings.Server;

internal class DoUpdateRelics
{
	private Player Player;

	private GetInbox RequestData;

	private RelicStatusManager.DEL_UploadCurrentRelicStatusResponse delegateCallback;

	public DoUpdateRelics(UploadCurrentRelicStatusRequest inRequest, RelicStatusManager.DEL_UploadCurrentRelicStatusResponse inDelegate, Player _player)
	{
		Player = _player;
		delegateCallback = inDelegate;
		DoRequest(inRequest);
	}

	public void DoRequest(UploadCurrentRelicStatusRequest inRequest)
	{
		bool HasThisID;
		string thisUID = Player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
		if (!HasThisID)
		{
			UploadCurrentRelicStatusResponse eploadCurrentRelicStatusResponse = new UploadCurrentRelicStatusResponse(ServerRequestErrorType.NoInternet);
			delegateCallback(eploadCurrentRelicStatusResponse, Player);
		}
		GetInbox inReq = (RequestData = new GetInbox
		{
			PID = thisUID
		});
		if (!SpringCommManager.Singleton.DoRequest<GetInboxResponse>(inReq, CallToDelegate))
		{
			UploadCurrentRelicStatusResponse eploadCurrentRelicStatusResponse2 = new UploadCurrentRelicStatusResponse(ServerRequestErrorType.NoInternet);
			delegateCallback(eploadCurrentRelicStatusResponse2, Player);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is GetInboxResponse))
		{
			UploadCurrentRelicStatusResponse eploadCurrentRelicStatusResponse = new UploadCurrentRelicStatusResponse(ServerRequestErrorType.NoInternet);
			delegateCallback(eploadCurrentRelicStatusResponse, Player);
		}
		else
		{
			UploadCurrentRelicStatusResponse eploadCurrentRelicStatusResponse2 = new UploadCurrentRelicStatusResponse(ServerRequestErrorType.NoError_EverythingIsGreat);
			delegateCallback(eploadCurrentRelicStatusResponse2, Player);
		}
	}
}
