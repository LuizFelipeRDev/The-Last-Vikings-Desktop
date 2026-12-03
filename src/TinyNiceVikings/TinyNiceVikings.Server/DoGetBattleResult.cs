using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.PVP_Manager;

namespace TinyNiceVikings.Server;

internal class DoGetBattleResult
{
	private GetBattleResult RequestData;

	private NetworkPVPManager.DEL_ServerRespondedToInventorryUpdate delegateCallback;

	public DoGetBattleResult(UpdateBattleResultsRequest inRequest, NetworkPVPManager.DEL_ServerRespondedToInventorryUpdate inDelegate)
	{
		delegateCallback = inDelegate;
		DoRequest(inRequest);
	}

	public void DoRequest(UpdateBattleResultsRequest inRequest)
	{
		RequestData = new GetBattleResult();
		if (!SpringCommManager.Singleton.DoRequest<GetBattleResult>(RequestData, CallToDelegate))
		{
			UpdateBattleResultsResponse updatebattleresponse = new UpdateBattleResultsResponse
			{
				errortype = ServerRequestErrorType.NoInternet
			};
			delegateCallback(updatebattleresponse);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is GetBattleResultResponse))
		{
			ErrorDataPacket errorDataPacket = inResponse as ErrorDataPacket;
			UpdateBattleResultsResponse updatebattleresponse = new UpdateBattleResultsResponse
			{
				errortype = ServerRequestErrorType.NoInternet
			};
			if (errorDataPacket != null)
			{
			}
			delegateCallback(updatebattleresponse);
		}
		else
		{
			UpdateBattleResultsResponse updatebattleresponse2 = new UpdateBattleResultsResponse
			{
				errortype = ServerRequestErrorType.NoError_EverythingIsGreat
			};
			delegateCallback(updatebattleresponse2);
		}
	}
}
