using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.CloudSave;

namespace TinyNiceVikings.Server;

internal class DoGetCloudSaveFromServer
{
	private CloudSaveNetworkManager.DEL_ServerRespondedToLoadFromCloud delegateCallback;

	private GetCloudSaveFromServer DataPacket;

	public DoGetCloudSaveFromServer(LoadFromCloudRequest inRequest, CloudSaveNetworkManager.DEL_ServerRespondedToLoadFromCloud inDelegate)
	{
		delegateCallback = inDelegate;
		DoRequest(inRequest);
	}

	public void DoRequest(LoadFromCloudRequest inRequest)
	{
		DataPacket = new GetCloudSaveFromServer
		{
			ID = SocialTypes.GetPrependedSocial(inRequest.STypes) + inRequest.Player_UID
		};
		if (!SpringCommManager.Singleton.DoRequest<GetCloudSaveFromServerResponse>(DataPacket, CallToDelegate))
		{
			LoadFromCloudResponse loadfromcloudresponse = new LoadFromCloudResponse(ServerRequestErrorType.NoInternet, "");
			delegateCallback(loadfromcloudresponse);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is GetCloudSaveFromServerResponse getCloudSaveFromServerResponse))
		{
			ErrorDataPacket errorDataPacket = inResponse as ErrorDataPacket;
			LoadFromCloudResponse loadfromcloudresponse = new LoadFromCloudResponse(ServerRequestErrorType.NoInternet, "");
			if (errorDataPacket == null)
			{
				delegateCallback(new LoadFromCloudResponse(ServerRequestErrorType.NoInternet, ""));
				loadfromcloudresponse = new LoadFromCloudResponse(ServerRequestErrorType.NoInternet, "");
			}
			else if (errorDataPacket.MsgHeadStacks[0] == "NO CLOUD SAVE")
			{
				delegateCallback(new LoadFromCloudResponse(ServerRequestErrorType.NoCloudSaveWasFoundToDownload, ""));
				loadfromcloudresponse = new LoadFromCloudResponse(ServerRequestErrorType.NoCloudSaveWasFoundToDownload, "");
			}
			delegateCallback(loadfromcloudresponse);
		}
		else
		{
			LoadFromCloudResponse loadfromcloudresponse2 = new LoadFromCloudResponse(ServerRequestErrorType.NoError_EverythingIsGreat, getCloudSaveFromServerResponse.CLOUDDATA);
			delegateCallback(loadfromcloudresponse2);
		}
	}
}
