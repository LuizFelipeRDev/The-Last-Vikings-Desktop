using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.PVP_Manager;

namespace TinyNiceVikings.Server;

internal class DoUploadArmy
{
	private UploadArmy RequestData;

	private NetworkPVPManager.DEL_UploadMyArmyResponse delegateCallback;

	private Player Player;

	public DoUploadArmy(Player inPlayer, PlayerPVP_LocalPlayerStatusUpdate inRequest, NetworkPVPManager.DEL_UploadMyArmyResponse inDelegate)
	{
		Player = inPlayer;
		delegateCallback = inDelegate;
		DoRequest(inRequest);
	}

	public void DoRequest(PlayerPVP_LocalPlayerStatusUpdate inRequest)
	{
		bool HasThisID = false;
		string thisUID = Player.socialData.GetThisUID(SocialType.Pixona, out HasThisID);
		if (!HasThisID)
		{
			PlayerPVP_LocalPlayerStatusUpdateResponse response = new PlayerPVP_LocalPlayerStatusUpdateResponse
			{
				errortype = ServerRequestErrorType.NoInternet
			};
			delegateCallback(response);
			return;
		}
		RequestData = new UploadArmy();
		RequestData.AD = inRequest.PlayerArmyData;
		RequestData.INV = inRequest.PlayerIventory;
		RequestData.UPARMY = inRequest.UpdateArmy;
		RequestData.UPINV = inRequest.UpdateDB;
		RequestData.NAME = "";
		if (Player.socialData.DisplayNameHasBeenSet)
		{
			RequestData.NAME = Player.socialData.GetMainDisplayName();
		}
		if (!SpringCommManager.Singleton.DoRequest<UploadArmyResponse>(RequestData, CallToDelegate))
		{
			PlayerPVP_LocalPlayerStatusUpdateResponse response2 = new PlayerPVP_LocalPlayerStatusUpdateResponse
			{
				errortype = ServerRequestErrorType.NoInternet
			};
			delegateCallback(response2);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is UploadArmyResponse))
		{
			ErrorDataPacket errorDataPacket = inResponse as ErrorDataPacket;
			PlayerPVP_LocalPlayerStatusUpdateResponse response = new PlayerPVP_LocalPlayerStatusUpdateResponse
			{
				errortype = ServerRequestErrorType.NoInternet
			};
			if (errorDataPacket != null)
			{
			}
			delegateCallback(response);
		}
		else
		{
			PlayerPVP_LocalPlayerStatusUpdateResponse response2 = new PlayerPVP_LocalPlayerStatusUpdateResponse
			{
				errortype = ServerRequestErrorType.NoError_EverythingIsGreat
			};
			delegateCallback(response2);
		}
	}
}
