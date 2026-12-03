using Spring.Comms;
using TinyNiceVikings.Server;

namespace TinyNiceVikings.Network.CloudSave;

internal class CloudSaveNetworkManager
{
	public delegate void DEL_ServerRespondedToSaveToCloud(SaveToCloudResponse response);

	public delegate void DEL_ServerRespondedToLoadFromCloud(LoadFromCloudResponse loadfromcloudresponse);

	internal static bool ForceCloudSave = false;

	private static float TimeOutTimer;

	internal static bool IsWaitingForServer_ForSomethingToDoWthCloudSave;

	internal static string CloudSaveString;

	internal static bool IsWaitingToCompleteSaveToCloud;

	internal static ServerRequestErrorType errorFromCloudSave;

	internal static bool IsWaitingToCompleteLoadFromCloud;

	public CloudSaveNetworkManager()
	{
		IsWaitingForServer_ForSomethingToDoWthCloudSave = false;
	}

	public void UpdateCloudSaveNetworkManager(float DeltaTime)
	{
		if (IsWaitingForServer_ForSomethingToDoWthCloudSave || IsWaitingToCompleteSaveToCloud || IsWaitingToCompleteLoadFromCloud)
		{
			TimeOutTimer += DeltaTime;
			if (TimeOutTimer > 10f)
			{
				errorFromCloudSave = ServerRequestErrorType.ServerTimeOut;
				IsWaitingForServer_ForSomethingToDoWthCloudSave = false;
				IsWaitingToCompleteSaveToCloud = false;
				IsWaitingToCompleteLoadFromCloud = false;
			}
		}
		else
		{
			TimeOutTimer = 0f;
		}
	}

	public void SaveToCloud(Player player)
	{
		if (!IsWaitingForServer_ForSomethingToDoWthCloudSave && !SocialRequestManager.BlockSaveWhileGhosting)
		{
			bool HasThisID;
			string thisUID = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
			if (HasThisID)
			{
				IsWaitingForServer_ForSomethingToDoWthCloudSave = true;
				IsWaitingToCompleteSaveToCloud = true;
				SaveToCloudRequest inRequest = new SaveToCloudRequest(thisUID, player.SaveThisPlayer(GetSaveAsString: true));
				DoCloudSaveOnServer doCloudSaveOnServer = new DoCloudSaveOnServer(inRequest, ServerRespondedToSaveToCloud);
			}
		}
	}

	private void EGGMOVEME_IAMSAVETOCLOUDREQUEST(SaveToCloudRequest savetocloudrequest, DEL_ServerRespondedToSaveToCloud outdelegate)
	{
	}

	public void ServerRespondedToSaveToCloud(SaveToCloudResponse savetocloudresponse)
	{
		IsWaitingToCompleteSaveToCloud = false;
		IsWaitingForServer_ForSomethingToDoWthCloudSave = false;
		errorFromCloudSave = savetocloudresponse.error;
	}

	public void LoadFromCloud(Player player)
	{
		if (!IsWaitingForServer_ForSomethingToDoWthCloudSave)
		{
			IsWaitingForServer_ForSomethingToDoWthCloudSave = true;
			IsWaitingToCompleteLoadFromCloud = true;
			SocialType inSTypes = SocialType.Vikings_UID;
			bool HasThisID;
			string thisUID = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
			if (LiveStats.CloudSaveFailedDidNotExist)
			{
				LiveStats.CloudSaveFailedDidNotExist = false;
				inSTypes = SocialType.Pixona;
				thisUID = player.socialData.GetThisUID(SocialType.Pixona, out HasThisID);
			}
			if (HasThisID)
			{
				LoadFromCloudRequest inRequest = new LoadFromCloudRequest(thisUID, inSTypes);
				DoGetCloudSaveFromServer doGetCloudSaveFromServer = new DoGetCloudSaveFromServer(inRequest, ServerRespondedToLoadFromCloud);
			}
		}
	}

	public void EGGONE_IAMLOADFROMCLOUD_MOVEME(LoadFromCloudRequest loadrequest, DEL_ServerRespondedToLoadFromCloud outdelegate)
	{
		LoadFromCloudResponse loadfromcloudresponse = new LoadFromCloudResponse(ServerRequestErrorType.NoInternet, "NULL");
		outdelegate(loadfromcloudresponse);
	}

	public void ServerRespondedToLoadFromCloud(LoadFromCloudResponse loadfromcloudresponse)
	{
		IsWaitingForServer_ForSomethingToDoWthCloudSave = false;
		IsWaitingToCompleteLoadFromCloud = false;
		errorFromCloudSave = loadfromcloudresponse.error;
		if (loadfromcloudresponse.error == ServerRequestErrorType.NoCloudSaveWasFoundToDownload)
		{
			LiveStats.CloudSaveFailedDidNotExist = true;
		}
		else if (loadfromcloudresponse.CloudSaveDataString == null)
		{
			CloudSaveString = loadfromcloudresponse.CloudSaveDataString;
		}
		else if (loadfromcloudresponse.error == ServerRequestErrorType.NoError_EverythingIsGreat)
		{
			CloudSaveString = loadfromcloudresponse.CloudSaveDataString;
		}
	}
}
