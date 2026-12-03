using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.SignInContainer;

namespace TinyNiceVikings.Server;

internal class DoGhostAccount
{
	private SocialRequestManager.DEL_ServerRespondedToGhostRequest delegateCallback;

	private Player Player;

	private CreateGhostAccountRequest req;

	public DoGhostAccount(CreateGhostAccountRequest ghostrequest_NewPixonaUIDAssigned, SocialRequestManager.DEL_ServerRespondedToGhostRequest outdelegate, Player player)
	{
		delegateCallback = outdelegate;
		Player = player;
		req = ghostrequest_NewPixonaUIDAssigned;
		if (ghostrequest_NewPixonaUIDAssigned.socail_UIDs_ToConvert != null)
		{
			for (int i = 0; i < ghostrequest_NewPixonaUIDAssigned.socail_UIDs_ToConvert.Count; i++)
			{
				ghostrequest_NewPixonaUIDAssigned.socail_UIDs_ToConvert[i] = ghostrequest_NewPixonaUIDAssigned.socail_UIDs_ToConvert[i].Replace(':', '_');
			}
		}
		DoRequest();
	}

	public void DoRequest()
	{
		string accessToken = Player.socialData.AccessToken;
		if (!SpringCommManager.Singleton.DoRequest<GhostAccountResponse>(new GhostAccount
		{
			EPID = SocialTypes.PrependReturn(SocialType.Pixona, req.ExistingPixonaID_ToBeRetained),
			GPID = SocialTypes.PrependReturn(SocialType.Pixona, req.GhostedPixonaUID),
			ATOK = req.AcsTkn,
			ID = req.socail_UIDs_ToConvert,
			ST = req.socailsToConvert
		}, CallToDelegate))
		{
			CreateGhostAccountResponse createGhostAccountResponse = new CreateGhostAccountResponse();
			createGhostAccountResponse.errortype = ServerRequestErrorType.NoInternet;
			delegateCallback(createGhostAccountResponse, Player);
		}
	}

	private void CallToDelegate(object inResponse)
	{
		if (!(inResponse is GhostAccountResponse))
		{
			ErrorDataPacket errorDataPacket = inResponse as ErrorDataPacket;
			CreateGhostAccountResponse createGhostAccountResponse = new CreateGhostAccountResponse();
			createGhostAccountResponse.errortype = ServerRequestErrorType.NoInternet;
			delegateCallback(createGhostAccountResponse, Player);
		}
		else
		{
			CreateGhostAccountResponse createGhostAccountResponse2 = new CreateGhostAccountResponse();
			createGhostAccountResponse2.errortype = ServerRequestErrorType.NoError_EverythingIsGreat;
			delegateCallback(createGhostAccountResponse2, Player);
		}
	}
}
