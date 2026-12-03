using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.PVP_Manager;

namespace TinyNiceVikings.Server;

internal class DoUpdateBattleResult
{
	private UpdateBattleResult RequestData;

	private NetworkPVPManager.DEL_ServerRespondedToInventorryUpdate delegateCallback;

	public DoUpdateBattleResult(UpdateBattleResultsRequest inRequest, NetworkPVPManager.DEL_ServerRespondedToInventorryUpdate inDelegate)
	{
		delegateCallback = inDelegate;
		DoRequest(inRequest);
	}

	public void DoRequest(UpdateBattleResultsRequest inRequest)
	{
		RequestData = new UpdateBattleResult();
		RequestData.IVO = inRequest.pvpinventorycategory;
		RequestData.MOD = inRequest.ModByThis;
		RequestData.VID = SocialTypes.PrependReturn(SocialType.Vikings_UID, inRequest.UIDToUpdate);
		if (!SpringCommManager.Singleton.DoRequest<UpdateBattleResultResponse>(RequestData, CallToDelegate))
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
		if (!(inResponse is UpdateBattleResultResponse))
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
