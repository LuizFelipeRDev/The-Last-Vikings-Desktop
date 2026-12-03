using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.CloudSave;

namespace TinyNiceVikings.Server;

internal class DoCloudSaveOnServer
{
	private CloudSaveNetworkManager.DEL_ServerRespondedToSaveToCloud delegateCallback;

	private CloudSaveOnServer DataPacket;

	public DoCloudSaveOnServer(SaveToCloudRequest inRequest, CloudSaveNetworkManager.DEL_ServerRespondedToSaveToCloud inDelegate)
	{
		delegateCallback = inDelegate;
		DoRequest(inRequest);
	}

	public void DoRequest(SaveToCloudRequest inRequest)
	{
		DataPacket = new CloudSaveOnServer
		{
			ID = SocialTypes.GetPrependedSocial(SocialType.Vikings_UID) + inRequest.Player_UID,
			CLOUDDATA = inRequest.CoudSaveDataString
		};
		if (!SpringCommManager.Singleton.DoRequest<CloudSaveOnServerResponse>(DataPacket, CallToDelegate))
		{
			SaveToCloudResponse response = new SaveToCloudResponse(ServerRequestErrorType.NoInternet);
			delegateCallback(response);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is CloudSaveOnServerResponse))
		{
			ErrorDataPacket errorDataPacket = inResponse as ErrorDataPacket;
			SaveToCloudResponse saveToCloudResponse = new SaveToCloudResponse(ServerRequestErrorType.NoInternet);
			if (errorDataPacket != null && errorDataPacket.MsgHeadStacks[0] == "NO CLOUD SAVE")
			{
				saveToCloudResponse.error = ServerRequestErrorType.NoCloudSaveWasFoundToDownload;
			}
			delegateCallback(saveToCloudResponse);
		}
		else
		{
			SaveToCloudResponse response = new SaveToCloudResponse(ServerRequestErrorType.NoError_EverythingIsGreat);
			delegateCallback(response);
		}
	}
}
