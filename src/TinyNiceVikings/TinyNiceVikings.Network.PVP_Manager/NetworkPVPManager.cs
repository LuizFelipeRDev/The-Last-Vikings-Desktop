using Spring.Comms;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.Network.PVP.PlayerStatus;
using TinyNiceVikings.Network.PVP_Manager.PVP_Events.PVPDataHandling;
using TinyNiceVikings.PVPRaid.Oponent;
using TinyNiceVikings.Server;

namespace TinyNiceVikings.Network.PVP_Manager;

internal class NetworkPVPManager
{
	public delegate void DEL_ServerResponded(SubmitGameStatus_Response response);

	public delegate void DEL_UploadMyArmyResponse(PlayerPVP_LocalPlayerStatusUpdateResponse response);

	public delegate void DEL_ServerRespondedToInventorryUpdate(UpdateBattleResultsResponse updatebattleresponse);

	public delegate void DEL_ServerRespondedToOpponentRequest(PlayerPVPDataResponse response);

	public bool WaitingForServer;

	public bool WaitingToCompleteUploadOfPlayersLocalArmyData;

	public PlayerPVP_LocalPlayerStatusUpdateResponse ArmyUploadResponse;

	private bool ServerJustRespondedToArmyUpload;

	private bool ServerJustRespondedToArmyUploadButWasError;

	public bool WaitingForOpponentArmyData;

	public bool WaitingForPlayerInventory;

	public PlayerPVPDataResponse playerPVPResponse;

	internal static bool HasBattledThisPlayer;

	internal static int[] PlayerInventory;

	private static bool IsWaitingForPlayerInventoryToResetPVPCounts;

	public void UpdateNetworkPVPManager(Player player)
	{
		if (FlagSettings.BlockPVP || !SpringCommManager.Singleton.IsSessionConnected || !player.socialData.HasPixonaID)
		{
			return;
		}
		if (ServerJustRespondedToArmyUpload)
		{
			ServerJustRespondedToArmyUpload = false;
			if (ServerJustRespondedToArmyUploadButWasError)
			{
				ServerJustRespondedToArmyUploadButWasError = false;
				player.pvp_ticketsystem.SetUploadArmy();
				player.pvp_ticketsystem.SetUploadInventory();
			}
			else
			{
				player.pvp_ticketsystem.UploadComplete(ArmyUploadResponse.errortype == ServerRequestErrorType.NoError_EverythingIsGreat);
			}
		}
		if ((player.pvp_ticketsystem.MustUploadArmy || player.pvp_ticketsystem.MustUploadInventory) && !WaitingToCompleteUploadOfPlayersLocalArmyData && player.socialData.DisplayNameHasBeenSet)
		{
			UploadMyArmy(player, player.pvp_ticketsystem.MustUploadArmy, player.pvp_ticketsystem.MustUploadInventory);
		}
		if (FlagSettings.UseServerBattleCounterCleanUp)
		{
			if (!player.livestats.HasTriedToResetPlayerServerBattleCounts && player.livestats.TryToResetServerBattleCounts)
			{
				player.livestats.HasTriedToResetPlayerServerBattleCounts = true;
				PlayerInventory = null;
				GetPlayerInventoryFromServer(player, IsForForceResetOfBattleCounts: true);
				IsWaitingForPlayerInventoryToResetPVPCounts = true;
			}
			if (!WaitingForPlayerInventory && IsWaitingForPlayerInventoryToResetPVPCounts && PlayerInventory != null)
			{
				ForceFullReset(player);
			}
		}
	}

	public void GetRandomOpponentForPVPBattle()
	{
		if (!WaitingForOpponentArmyData && !WaitingForPlayerInventory)
		{
			WaitingForOpponentArmyData = true;
			PVPgetOpponentRequest pVPgetOpponentRequest = new PVPgetOpponentRequest();
			pVPgetOpponentRequest.GetRandomOpponent = true;
			DoGetOpponent doGetOpponent = new DoGetOpponent(pVPgetOpponentRequest, ServerRespondedToOpponentRequest);
		}
	}

	public void ForceFullReset(Player player)
	{
		IsWaitingForPlayerInventoryToResetPVPCounts = false;
		if (PlayerInventory.Length != 10)
		{
			return;
		}
		int num = 0;
		for (int i = 4; i < PlayerInventory.Length; i++)
		{
			if (PlayerInventory[i] != 0)
			{
				num++;
			}
		}
		if (num <= 0)
		{
			return;
		}
		int[] array = new int[num];
		PVP_INVENTORYORDER[] array2 = new PVP_INVENTORYORDER[num];
		int num2 = 0;
		for (int j = 4; j < PlayerInventory.Length; j++)
		{
			if (PlayerInventory[j] != 0)
			{
				array[num2] = -PlayerInventory[j];
				array2[num2] = (PVP_INVENTORYORDER)PlayerInventory[j];
				num2++;
			}
		}
		UpdloadPVPSmashReset(array, array2, player);
	}

	public void GetSpecificOpponentFromServer(string VikingUIDOfOponent)
	{
		if (!WaitingForOpponentArmyData && !WaitingForPlayerInventory)
		{
			WaitingForOpponentArmyData = true;
			PVPgetOpponentRequest pVPgetOpponentRequest = new PVPgetOpponentRequest();
			pVPgetOpponentRequest.GetThisOpponent_UID = VikingUIDOfOponent;
			DoGetOpponent doGetOpponent = new DoGetOpponent(pVPgetOpponentRequest, ServerRespondedToOpponentRequest);
		}
	}

	public void GetPlayerInventoryFromServer(Player player, bool IsForForceResetOfBattleCounts)
	{
		if (!WaitingForOpponentArmyData && !WaitingForPlayerInventory)
		{
			bool HasThisID;
			string thisUID = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
			if (HasThisID)
			{
				WaitingForOpponentArmyData = true;
				WaitingForPlayerInventory = true;
				PVPgetOpponentRequest pVPgetOpponentRequest = new PVPgetOpponentRequest();
				pVPgetOpponentRequest.GetThisOpponent_UID = thisUID;
				pVPgetOpponentRequest.JustGetInventory = true;
				DoGetOpponent doGetOpponent = new DoGetOpponent(pVPgetOpponentRequest, ServerRespondedToOpponentRequest);
				IsWaitingForPlayerInventoryToResetPVPCounts = IsForForceResetOfBattleCounts;
			}
		}
	}

	public void EggoneLookHere_GETOpponentFromServer(PVPgetOpponentRequest request, DEL_ServerRespondedToOpponentRequest outdelegate)
	{
	}

	public void ServerRespondedToOpponentRequest(PlayerPVPDataResponse response)
	{
		playerPVPResponse = response;
		WaitingForOpponentArmyData = false;
		WaitingForPlayerInventory = false;
		if (playerPVPResponse.errortype == ServerRequestErrorType.NoError_EverythingIsGreat)
		{
			if (WaitingForPlayerInventory)
			{
				PlayerInventory = response.InventoryStatus;
				return;
			}
			HasBattledThisPlayer = false;
			PVP_SeralizationHandler.SetOpponentFromString(response.Army, response.DisplayName, response.InventoryStatus, response.UID_OfThisEnemy);
		}
	}

	public void UploadMyArmy(Player player, bool IncludeArmy, bool IncludeInventory)
	{
		if (!WaitingToCompleteUploadOfPlayersLocalArmyData)
		{
			WaitingToCompleteUploadOfPlayersLocalArmyData = true;
			PlayerPVP_LocalPlayerStatusUpdate playerPVP_LocalPlayerStatusUpdate = new PlayerPVP_LocalPlayerStatusUpdate();
			playerPVP_LocalPlayerStatusUpdate.UpdateArmy = IncludeArmy;
			if (IncludeArmy)
			{
				player.pvp_ticketsystem.IsUploadingArmyNow = true;
				playerPVP_LocalPlayerStatusUpdate.PlayerArmyData = PVP_SeralizationHandler.SetArmyString(player);
			}
			playerPVP_LocalPlayerStatusUpdate.UpdateDB = IncludeInventory;
			if (IncludeInventory)
			{
				player.pvp_ticketsystem.IsUploadingInventoryNow = true;
				playerPVP_LocalPlayerStatusUpdate.PlayerIventory = PVP_SeralizationHandler.ConvertPlayerIventory(player);
			}
			if (!FlagSettings.StopArmyUpload)
			{
				DoUploadArmy doUploadArmy = new DoUploadArmy(player, playerPVP_LocalPlayerStatusUpdate, UploadMyArmyResponse);
			}
		}
	}

	public void EGGONELOOKHERE_I_WANTtoUploadMyArmyToTheServer(PlayerPVP_LocalPlayerStatusUpdate request, DEL_UploadMyArmyResponse ourdelegate)
	{
	}

	public void UploadMyArmyResponse(PlayerPVP_LocalPlayerStatusUpdateResponse response)
	{
		if (WaitingToCompleteUploadOfPlayersLocalArmyData)
		{
			WaitingToCompleteUploadOfPlayersLocalArmyData = false;
			ArmyUploadResponse = response;
			if (response.errortype == ServerRequestErrorType.NoError_EverythingIsGreat)
			{
				ServerJustRespondedToArmyUpload = true;
				return;
			}
			ServerJustRespondedToArmyUpload = true;
			ServerJustRespondedToArmyUploadButWasError = true;
		}
	}

	public void UpdloadVictory_OrLoss(string UIDOfEnemy, PVP_INVENTORYORDER InventorySmashType, bool WasWin, string LocalPlayersDisplayName, Player player, int NumberOfThingsStolen, int OffsetValueToHelpResetServer)
	{
		if (WasWin)
		{
			UpdateBattleResultsRequest inRequest = new UpdateBattleResultsRequest(new PVP_INVENTORYORDER[1] { InventorySmashType }, UIDOfEnemy, new int[1] { 1 + OffsetValueToHelpResetServer });
			DoUpdateBattleResult doUpdateBattleResult = new DoUpdateBattleResult(inRequest, ServerRespondedToInventorryUpdate);
		}
		Message_PVPGameResult message_PVPGameResult = new Message_PVPGameResult();
		message_PVPGameResult.WasVictory = WasWin;
		message_PVPGameResult.DisplayNameOfAttacker = LocalPlayersDisplayName;
		message_PVPGameResult.UIDOfAttacker = player.socialData.GetThisUID(SocialType.Vikings_UID, out var _);
		if (WasWin)
		{
			message_PVPGameResult.PVP_INVENTORYORDER_CastToInt = (int)InventorySmashType;
			if (player.herostatusinfo.HeroesForPVP.Count > 0)
			{
				message_PVPGameResult.MainHeroID = player.herostatusinfo.HeroesForPVP[0];
			}
			message_PVPGameResult.NumberStolen = NumberOfThingsStolen;
			message_PVPGameResult.NameOfAlly = "";
		}
		else
		{
			message_PVPGameResult.PVP_INVENTORYORDER_CastToInt = -1;
		}
		player.playerpvpinfo.AddLocalBattleResult(UIDOfEnemy, WasWin, Draw: false, Nemesis: false, OponentManager.currentoponent.DisplayName);
		player.playermessagemanager.AddNewMessageToSend(message_PVPGameResult, UIDOfEnemy, SocialType.Vikings_UID);
	}

	public void UpdloadPVPSmashReset(int[] Smashes, PVP_INVENTORYORDER[] InventorySmashType, Player player)
	{
		bool HasThisID;
		string thisUID = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
		UpdateBattleResultsRequest inRequest = new UpdateBattleResultsRequest(InventorySmashType, thisUID, Smashes);
		DoUpdateBattleResult doUpdateBattleResult = new DoUpdateBattleResult(inRequest, ServerRespondedToInventorryUpdate);
	}

	public void EGGONELOOKHERE_EditInventory(DEL_ServerRespondedToInventorryUpdate outdelegate, UpdateBattleResultsRequest request)
	{
	}

	public void ServerRespondedToInventorryUpdate(UpdateBattleResultsResponse updatebattleresponse)
	{
	}
}
