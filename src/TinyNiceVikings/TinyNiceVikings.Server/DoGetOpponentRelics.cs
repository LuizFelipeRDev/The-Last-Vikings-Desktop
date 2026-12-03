using Spring.Comms;
using TinyNiceVikings.Network.PVP;

namespace TinyNiceVikings.Server;

internal class DoGetOpponentRelics
{
	private Player Player;

	private GetInbox RequestData;

	private RelicStatusManager.Del_ServerRespondedToRelicRequest delegateCallback;

	public DoGetOpponentRelics(GetRelicStatusRequest inRequest, RelicStatusManager.Del_ServerRespondedToRelicRequest inDelegate, Player _player = null)
	{
		Player = _player;
		delegateCallback = inDelegate;
		DoRequest(inRequest);
	}

	public void DoRequest(GetRelicStatusRequest inRequest)
	{
		bool HasThisID;
		string thisUID = Player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
		if (!HasThisID)
		{
			GetRelicStatusResponse relicsepconse = new GetRelicStatusResponse(null);
			delegateCallback(relicsepconse);
		}
		GetInbox inReq = (RequestData = new GetInbox
		{
			PID = thisUID
		});
		if (!SpringCommManager.Singleton.DoRequest<GetInboxResponse>(inReq, CallToDelegate))
		{
			GetRelicStatusResponse relicsepconse2 = new GetRelicStatusResponse(null);
			delegateCallback(relicsepconse2);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is GetInboxResponse))
		{
			GetRelicStatusResponse relicsepconse = new GetRelicStatusResponse(null);
			delegateCallback(relicsepconse);
		}
		else
		{
			GetRelicStatusResponse relicsepconse2 = new GetRelicStatusResponse(null);
			delegateCallback(relicsepconse2);
		}
	}
}
