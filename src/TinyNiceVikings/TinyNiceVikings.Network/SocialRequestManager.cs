using Spring.Comms;
using TinyNiceVikings.MessageDisplaySystem;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.Network.SignInContainer;
using TinyNiceVikings.Server;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.FriendCode.Wait;

namespace TinyNiceVikings.Network;

internal class SocialRequestManager
{
	public delegate void DEL_ServerRespondedToRegisterNameRequest(UpdateMyDisplayNameResponse response, Player player);

	public delegate void DEL_ServerRespondedRegisterAccountRequest(RegisterAccountResponse registeraccountresponse, Player player, SocialType socialtypeThePlayerWasTryingToRegisterAsASubAccount);

	public delegate void DEL_ServerRespondedToGhostRequest(CreateGhostAccountResponse response, Player player);

	public delegate void DEL_ServerRespondedToGetMyFriendCodeRequest(GetMyFriendCodeResponse response, Player player);

	public delegate void DEL_ServerRespondedToTryingToGetFriendWithCode(GetFriendWithCodeResponse response, Player player);

	private bool WaitingForServerToRegisterName;

	private bool WaitingForServerToRegisterSubAccount;

	private bool WaitingForServerToFinishGhosting;

	private bool WaitingForServerToDeliverDriendCode;

	private bool Server_WaitingToFindFriendWithCoee;

	internal static bool HasStartedGhosting = false;

	internal static bool GhostingSuccess = false;

	internal static bool GHOSTPIXONIDNOW = false;

	internal static string OldPixonaUID;

	internal static string NewPixonaUID;

	internal static bool BlockSaveWhileGhosting = false;

	internal static bool WaitingForAllFriendsToRecieveNewUID_AfterGosting = false;

	internal static bool WaitingForGostingServerResponse = false;

	internal static int GhiostingCounter;

	public void UpdateSocialRequestManager(Player player)
	{
		if (WaitingForServerToRegisterName || WaitingForServerToRegisterSubAccount || WaitingForServerToFinishGhosting || WaitingForServerToDeliverDriendCode || Server_WaitingToFindFriendWithCoee)
		{
			return;
		}
		if (GHOSTPIXONIDNOW)
		{
			if (HasStartedGhosting)
			{
				return;
			}
			WaitingForServerToFinishGhosting = true;
			HasStartedGhosting = true;
			CreateGhostAccountRequest createGhostAccountRequest = new CreateGhostAccountRequest();
			createGhostAccountRequest.GhostedPixonaUID = OldPixonaUID;
			createGhostAccountRequest.ExistingPixonaID_ToBeRetained = NewPixonaUID;
			for (int i = 0; i < player.socialData.socials.Count; i++)
			{
				if (player.socialData.socials[i].socialsignintype != SocialType.FriendCode && player.socialData.socials[i].socialsignintype != SocialType.Pixona && player.socialData.socials[i].socialsignintype != SocialType.Vikings_UID && player.socialData.socials[i].socialsignintype != DealWithConflict.SocialTypeThatCausedConflict)
				{
					createGhostAccountRequest.socail_UIDs_ToConvert.Add(player.socialData.socials[i].Social_UID);
					createGhostAccountRequest.socailsToConvert.Add(player.socialData.socials[i].socialsignintype);
					if (player.socialData.socials[i].socialsignintype == SocialType.Facebook)
					{
						createGhostAccountRequest.AcsTkn.Add(VikingFacebookHandler.FaceBookAccessToken);
					}
					else if (player.socialData.socials[i].socialsignintype == SocialType.Vikings_UID)
					{
						createGhostAccountRequest.AcsTkn.Add(player.socialData.AccessToken);
					}
					else
					{
						createGhostAccountRequest.AcsTkn.Add("0");
					}
				}
			}
			EGGONE_MOVETHIS_GhostRequest(createGhostAccountRequest, ServerRespondedToGhostRequest, player);
		}
		else if (player.socialData.HasAccountToRegisterWithServer)
		{
			RegisterAccountRequest registerAccountRequest = new RegisterAccountRequest();
			bool HasThisID = false;
			string thisUID = player.socialData.GetThisUID(SocialType.Pixona, out HasThisID);
			if (HasThisID)
			{
				registerAccountRequest.ExistingPixonaID = thisUID;
			}
			player.socialData.GetUnloggedSubaccount(ref registerAccountRequest.socialtypeToAdd, ref registerAccountRequest.SubAccountUID);
			if (registerAccountRequest.socialtypeToAdd == SocialType.Facebook)
			{
				registerAccountRequest.AccessToken = player.livestats.GetFaceBookAccessToken();
			}
			if (registerAccountRequest.socialtypeToAdd == SocialType.Vikings_UID)
			{
				registerAccountRequest.AccessToken = player.socialData.AccessToken;
			}
			if (registerAccountRequest.socialtypeToAdd != SocialType.None)
			{
				WaitingForServerToRegisterSubAccount = true;
				if (registerAccountRequest.socialtypeToAdd == SocialType.Facebook && !player.socialData.HasPixonaID)
				{
					WaitingForServerToRegisterSubAccount = false;
				}
				else
				{
					DoSecondaryAccountLogin doSecondaryAccountLogin = new DoSecondaryAccountLogin(registerAccountRequest, ServerRespondedRegisterAccountRequest, player);
				}
			}
			if (registerAccountRequest.socialtypeToAdd == SocialType.None)
			{
				WaitingForServerToRegisterSubAccount = false;
				player.socialData.HasAccountToRegisterWithServer = false;
			}
		}
		else if (player.socialData.NeedsToGetFriendCode)
		{
			player.socialData.GetThisUID(SocialType.FriendCode, out var HasThisID2);
			if (!HasThisID2)
			{
				GetMyFriendCodeRequest getMyFriendCodeRequest = new GetMyFriendCodeRequest();
				bool HasThisID3 = false;
				getMyFriendCodeRequest.VikingUID = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID3);
				player.socialData.NeedsToGetFriendCode = false;
				if (HasThisID3)
				{
					WaitingForServerToDeliverDriendCode = true;
					DoGetFCodeRequest doGetFCodeRequest = new DoGetFCodeRequest(getMyFriendCodeRequest, ServerRespondedToGetMyFriendCodeRequest, player);
				}
			}
			else
			{
				player.socialData.NeedsToGetFriendCode = false;
			}
		}
		else if (player.socialData.NeedToRegisterNewDisplayNameWithServer)
		{
			if (Game1.timemanager.GetDateTimeNow(out var WasServerTime) > player.livestats.LastTimeNewNameRegistered.AddMinutes(5.0))
			{
				player.livestats.LastTimeNewNameRegistered = Game1.timemanager.GetDateTimeNow(out WasServerTime);
				WaitingForServerToRegisterName = true;
				UpdateMyDisplayNameRequest updateMyDisplayNameRequest = new UpdateMyDisplayNameRequest();
				updateMyDisplayNameRequest.name = player.socialData.GetMainDisplayName();
				DoUpdateDisplayNameRequest doUpdateDisplayNameRequest = new DoUpdateDisplayNameRequest(updateMyDisplayNameRequest, player, ServerRespondedToRegisterNameRequest);
			}
		}
		else if (player.livestats.FindMyFriendWithACode)
		{
			player.livestats.FindMyFriendWithACode = false;
			Server_WaitingToFindFriendWithCoee = true;
			WaitFriend.WaitComplete = false;
			GetFriendWithFriendCodeRequest getFriendWithFriendCodeRequest = new GetFriendWithFriendCodeRequest();
			getFriendWithFriendCodeRequest.FriendCode = player.livestats.FriendCodeToFind;
			DoGetVikingsIDFromFriendCodeServer doGetVikingsIDFromFriendCodeServer = new DoGetVikingsIDFromFriendCodeServer(getFriendWithFriendCodeRequest, player, ServerRespondedToTryingToGetFriendWithCode);
		}
	}

	public void EGGONE_MOVETHIS_RegisterNewNameWithServer(UpdateMyDisplayNameRequest request, Player player, DEL_ServerRespondedToRegisterNameRequest outdelegate)
	{
	}

	public void ServerRespondedToRegisterNameRequest(UpdateMyDisplayNameResponse response, Player player)
	{
		WaitingForServerToRegisterName = false;
		if (response.errortype == ServerRequestErrorType.NoError_EverythingIsGreat)
		{
			player.socialData.NeedToRegisterNewDisplayNameWithServer = false;
			player.SaveThisPlayer();
			player.socialData.CheckHasAccountToRegisterWithServer();
		}
	}

	public void EGGONE_MOVETHIS_GetFriendWithCode(GetFriendWithFriendCodeRequest getfriendwithcoderequest, Player player, DEL_ServerRespondedToTryingToGetFriendWithCode outdelegate)
	{
	}

	public void ServerRespondedToTryingToGetFriendWithCode(GetFriendWithCodeResponse response, Player player)
	{
		WaitFriend.WaitComplete = true;
		Server_WaitingToFindFriendWithCoee = false;
		if (response.errortype == ServerRequestErrorType.NoError_EverythingIsGreat)
		{
			bool flag = player.friendslist.AddFriendFromUserCode_AfterServerRetrieval(player.livestats.FriendCodeToFind, response.PixonaUID, response.DisplayName, response.VikingsUID);
			WaitFriend.FriendAddedOK = true;
			if (flag)
			{
				WaitFriend.FriendDuplicate = true;
			}
			else
			{
				player.SaveThisPlayer();
			}
			WaitFriend.FriendName = response.DisplayName;
		}
		else if (response.errortype == ServerRequestErrorType.SerchByFriendCode_UserDidNotExist)
		{
			WaitFriend.FriendDIDNOTEXIST = true;
			WaitFriend.FriendAddError = true;
		}
		else
		{
			WaitFriend.FriendAddError = true;
		}
	}

	public void ServerRespondedToGetMyFriendCodeRequest(GetMyFriendCodeResponse response, Player player)
	{
		WaitingForServerToDeliverDriendCode = false;
		if (response.errortype == ServerRequestErrorType.NoError_EverythingIsGreat)
		{
			player.socialData.SetFriendCode(response.FriendCode);
			player.SaveThisPlayer();
		}
	}

	public void EGGONE_MOVETHIS_GhostRequest(CreateGhostAccountRequest ghostrequest_NewPixonaUIDAssigned, DEL_ServerRespondedToGhostRequest outdelegate, Player player)
	{
		DoGhostAccount doGhostAccount = new DoGhostAccount(ghostrequest_NewPixonaUIDAssigned, outdelegate, player);
	}

	public void ServerRespondedToGhostRequest(CreateGhostAccountResponse response, Player player)
	{
		WaitingForServerToFinishGhosting = false;
		WaitingForGostingServerResponse = false;
		if (response.errortype == ServerRequestErrorType.NoError_EverythingIsGreat)
		{
			HasStartedGhosting = false;
			GhostingSuccess = true;
			GhostingIsComplete(player);
			return;
		}
		GhiostingCounter++;
		HasStartedGhosting = false;
		if (GhiostingCounter > 3)
		{
			GHOSTPIXONIDNOW = false;
			LOCALMESSAGE_GhostingNotCompleted messageToAdd = new LOCALMESSAGE_GhostingNotCompleted();
			PendingMessages.AddNewmessage(messageToAdd, player);
		}
	}

	internal static void GhostingIsComplete(Player player)
	{
		GhiostingCounter = 0;
		GHOSTPIXONIDNOW = false;
		BlockSaveWhileGhosting = false;
		player.SaveThisPlayer();
		player.socialData.RemoveFriendCodeOnGhostingSuccess();
		if (player.stats.PlayerHasUsedCloudSave)
		{
			LOCALMESSAGE_Ghost_UIDSwitched_HadCloudSave messageToAdd = new LOCALMESSAGE_Ghost_UIDSwitched_HadCloudSave();
			PendingMessages.AddNewmessage(messageToAdd, player);
		}
	}

	public void EGGONE_MOVETHIS_DoRequestToRegisterAccount(RegisterAccountRequest request, DEL_ServerRespondedRegisterAccountRequest outdelegate, Player player)
	{
		RegisterAccountResponse registerAccountResponse = new RegisterAccountResponse();
		registerAccountResponse.errortype = ServerRequestErrorType.NoInternet;
		outdelegate(registerAccountResponse, player, SocialType.None);
	}

	public void ServerRespondedRegisterAccountRequest(RegisterAccountResponse registerccountresponse, Player player, SocialType socialtypeThePlayerWasTryingToRegisterAsASubAccount)
	{
		WaitingForServerToRegisterSubAccount = false;
		if (registerccountresponse.errortype == ServerRequestErrorType.NoError_EverythingIsGreat)
		{
			bool HasThisID = false;
			string thisUID = player.socialData.GetThisUID(SocialType.Pixona, out HasThisID);
			bool HasThisID2;
			string thisUID2 = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID2);
			if (HasThisID)
			{
				if (registerccountresponse.OriginalPixonaID != thisUID || !string.IsNullOrEmpty(registerccountresponse.OriginalVikingsID))
				{
					DealWithConflict.DealWithNewPixonaUID(player, registerccountresponse.OriginalPixonaID, registerccountresponse.OriginalVikingsID, registerccountresponse.OriginalVikingsAccessToken, socialtypeThePlayerWasTryingToRegisterAsASubAccount);
					OldPixonaUID = thisUID;
					NewPixonaUID = registerccountresponse.OriginalPixonaID;
					HasStartedGhosting = false;
					GHOSTPIXONIDNOW = true;
					WaitingForAllFriendsToRecieveNewUID_AfterGosting = true;
					WaitingForGostingServerResponse = true;
				}
				else
				{
					if (thisUID != registerccountresponse.OriginalPixonaID)
					{
						player.socialData.SignInWithNewOrExistingID("", SocialType.Pixona, registerccountresponse.OriginalPixonaID);
						player.socialData.RegisterSubAccountWithServer(socialtypeThePlayerWasTryingToRegisterAsASubAccount);
					}
					player.socialData.RegisterSubAccountWithServer(socialtypeThePlayerWasTryingToRegisterAsASubAccount);
				}
			}
			else
			{
				player.socialData.SignInWithNewOrExistingID("", SocialType.Pixona, registerccountresponse.OriginalPixonaID);
			}
		}
		player.socialData.CheckHasAccountToRegisterWithServer();
	}
}
