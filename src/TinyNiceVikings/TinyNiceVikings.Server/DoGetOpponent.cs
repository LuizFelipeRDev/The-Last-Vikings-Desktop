using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.PVP_Manager;

namespace TinyNiceVikings.Server;

internal class DoGetOpponent
{
	private Player Player;

	private GetOpponent RequestData;

	private NetworkPVPManager.DEL_ServerRespondedToOpponentRequest delegateCallback;

	public DoGetOpponent(PVPgetOpponentRequest inRequest, NetworkPVPManager.DEL_ServerRespondedToOpponentRequest inDelegate)
	{
		delegateCallback = inDelegate;
		DoRequest(inRequest);
	}

	public void DoRequest(PVPgetOpponentRequest inRequest)
	{
		if (inRequest.GetRandomOpponent)
		{
			inRequest.GetThisOpponent_UID = "";
		}
		else
		{
			inRequest.GetThisOpponent_UID = SocialTypes.PrependReturn(SocialType.Vikings_UID, inRequest.GetThisOpponent_UID);
		}
		RequestData = new GetOpponent
		{
			OPID = inRequest.GetThisOpponent_UID
		};
		if (!SpringCommManager.Singleton.DoRequest<GetOpponentResponse>(RequestData, CallToDelegate))
		{
			PlayerPVPDataResponse response = new PlayerPVPDataResponse
			{
				errortype = ServerRequestErrorType.NoInternet
			};
			delegateCallback(response);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is GetOpponentResponse getOpponentResponse))
		{
			ErrorDataPacket errorDataPacket = inResponse as ErrorDataPacket;
			PlayerPVPDataResponse response = new PlayerPVPDataResponse
			{
				errortype = ServerRequestErrorType.NoInternet
			};
			if (errorDataPacket == null || errorDataPacket.MsgHeadStacks[0] == "PVP NO OPPONENT")
			{
			}
			delegateCallback(response);
			return;
		}
		PlayerPVPDataResponse playerPVPDataResponse = new PlayerPVPDataResponse
		{
			errortype = ServerRequestErrorType.NoError_EverythingIsGreat
		};
		playerPVPDataResponse.Army = getOpponentResponse.AD;
		if (getOpponentResponse == null)
		{
			playerPVPDataResponse.Army = "";
		}
		playerPVPDataResponse.InventoryStatus = getOpponentResponse.INV;
		playerPVPDataResponse.UID_OfThisEnemy = SocialTypes.StripPrepend(getOpponentResponse.ID);
		playerPVPDataResponse.DisplayName = getOpponentResponse.NAME;
		delegateCallback(playerPVPDataResponse);
	}
}
