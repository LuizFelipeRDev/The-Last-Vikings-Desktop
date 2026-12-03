using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.Network.PVP_Manager.PVP_Events.PVPDataHandling;
using TinyNiceVikings.PVPRaid.Oponent;

namespace TinyNiceVikings.TownMenu.MessageDisplay.PVP_RemoteGame;

internal class PVP_RemoteGameManager
{
	private int TakenVal;

	private int OldCount;

	private int NewCount;

	private bool RemotePlayerBeatThisLocalPlayer;

	public bool IsReadyToExit;

	private RemoteVictoryAgainstYouDisplayManager winmanager;

	public PVP_RemoteGameManager(Player player, Message_PVPGameResult pvpresult, PersistentNetworkManager persistentnetworkmanager)
	{
		RemotePlayerBeatThisLocalPlayer = pvpresult.WasVictory;
		bool flag = false;
		if (pvpresult.WasNemesisLoss)
		{
			flag = true;
		}
		if (pvpresult.WasVictory || pvpresult.WasNemesisLoss)
		{
			int[] smashes = new int[1] { -1 };
			PVP_INVENTORYORDER[] array = new PVP_INVENTORYORDER[1];
			player.livestats.TryToResetServerBattleCounts = true;
			PVP_INVENTORYORDER pVP_INVENTORYORDER_CastToInt = (PVP_INVENTORYORDER)pvpresult.PVP_INVENTORYORDER_CastToInt;
			TakenVal = pvpresult.NumberStolen;
			bool isFromMessage = true;
			if (pVP_INVENTORYORDER_CastToInt == PVP_INVENTORYORDER.Gold_BattlesLost || pVP_INVENTORYORDER_CastToInt == PVP_INVENTORYORDER.Gold)
			{
				OldCount = player.inventory.GetItemCount(LootType.Gold);
				if (!flag)
				{
					TakenVal = OponentManager.currentoponent.GetCount(player.inventory.GetItemCount(LootType.Gold), pvpresult.NumberStolen, isFromMessage, IsGold: true);
					player.inventory.SpendGold(TakenVal, player.pvp_ticketsystem, LocationOfSpend.PVPLoss);
				}
				else
				{
					player.inventory.GiveLootToPlayer(LootType.Gold, TakenVal, player.pvp_ticketsystem, PCSource.Soft_PVP_Battle);
				}
				NewCount = player.inventory.GetItemCount(LootType.Gold);
				array[0] = PVP_INVENTORYORDER.Gold_BattlesLost;
			}
			if (pVP_INVENTORYORDER_CastToInt == PVP_INVENTORYORDER.Cloth || pVP_INVENTORYORDER_CastToInt == PVP_INVENTORYORDER.Cloth_BattlesLost)
			{
				OldCount = player.inventory.GetItemCount(LootType.Cloth);
				if (!flag)
				{
					TakenVal = OponentManager.currentoponent.GetCount(player.inventory.GetItemCount(LootType.Cloth), pvpresult.NumberStolen, isFromMessage, IsGold: false);
					player.inventory.SpendLoot(LootType.Cloth, TakenVal, player.pvp_ticketsystem, LocationOfSpend.PVPLoss);
				}
				else
				{
					player.inventory.GiveLootToPlayer(LootType.Cloth, TakenVal, player.pvp_ticketsystem, PCSource.Soft_PVP_Battle);
				}
				NewCount = player.inventory.GetItemCount(LootType.Cloth);
				array[0] = PVP_INVENTORYORDER.Cloth_BattlesLost;
			}
			if (pVP_INVENTORYORDER_CastToInt == PVP_INVENTORYORDER.Nails || pVP_INVENTORYORDER_CastToInt == PVP_INVENTORYORDER.Nails_BattlesLost)
			{
				OldCount = player.inventory.GetItemCount(LootType.Nails);
				if (!flag)
				{
					TakenVal = OponentManager.currentoponent.GetCount(player.inventory.GetItemCount(LootType.Nails), pvpresult.NumberStolen, isFromMessage, IsGold: false);
					player.inventory.SpendLoot(LootType.Nails, TakenVal, player.pvp_ticketsystem, LocationOfSpend.PVPLoss);
				}
				else
				{
					player.inventory.GiveLootToPlayer(LootType.Nails, TakenVal, player.pvp_ticketsystem, PCSource.Soft_PVP_Battle);
				}
				NewCount = player.inventory.GetItemCount(LootType.Nails);
				array[0] = PVP_INVENTORYORDER.Nails_BattlesLost;
			}
			if (pVP_INVENTORYORDER_CastToInt == PVP_INVENTORYORDER.Rope || pVP_INVENTORYORDER_CastToInt == PVP_INVENTORYORDER.Rope_BattlesLost)
			{
				OldCount = player.inventory.GetItemCount(LootType.Rope);
				if (!flag)
				{
					TakenVal = OponentManager.currentoponent.GetCount(player.inventory.GetItemCount(LootType.Rope), pvpresult.NumberStolen, isFromMessage, IsGold: false);
					player.inventory.SpendLoot(LootType.Rope, TakenVal, player.pvp_ticketsystem, LocationOfSpend.PVPLoss);
				}
				else
				{
					player.inventory.GiveLootToPlayer(LootType.Rope, TakenVal, player.pvp_ticketsystem, PCSource.Soft_PVP_Battle);
				}
				NewCount = player.inventory.GetItemCount(LootType.Rope);
				array[0] = PVP_INVENTORYORDER.Rope_BattlesLost;
			}
			if (pVP_INVENTORYORDER_CastToInt == PVP_INVENTORYORDER.Wood || pVP_INVENTORYORDER_CastToInt == PVP_INVENTORYORDER.Wood_BattlesLost)
			{
				OldCount = player.inventory.GetItemCount(LootType.Wood);
				if (!flag)
				{
					TakenVal = OponentManager.currentoponent.GetCount(player.inventory.GetItemCount(LootType.Wood), pvpresult.NumberStolen, isFromMessage, IsGold: false);
					player.inventory.SpendLoot(LootType.Wood, TakenVal, player.pvp_ticketsystem, LocationOfSpend.PVPLoss);
				}
				else
				{
					player.inventory.GiveLootToPlayer(LootType.Wood, TakenVal, player.pvp_ticketsystem, PCSource.Soft_PVP_Battle);
				}
				NewCount = player.inventory.GetItemCount(LootType.Wood);
				array[0] = PVP_INVENTORYORDER.Wood_BattlesLost;
			}
			if (!flag)
			{
				persistentnetworkmanager.networkpvpManager.UpdloadPVPSmashReset(smashes, array, player);
			}
		}
		if (RemotePlayerBeatThisLocalPlayer || pvpresult.WasNemesisLoss)
		{
			winmanager = new RemoteVictoryAgainstYouDisplayManager(PVP_SeralizationHandler.GetPVP_INVENTORYORDERToLootType((PVP_INVENTORYORDER)pvpresult.PVP_INVENTORYORDER_CastToInt), TakenVal, NewCount, OldCount, pvpresult.DisplayNameOfAttacker, pvpresult.NameOfAlly, pvpresult.WasNemesisLoss);
		}
	}

	public void UpodatePVP_RemoteGameManager(float DeltaTime, Player player)
	{
		if (winmanager != null)
		{
			IsReadyToExit = winmanager.UpdateRemoteVictoryAgainstYouDisplayManager(DeltaTime, player);
		}
	}

	public void DrawPVP_RemoteGameManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (winmanager != null)
		{
			winmanager.DrawRemoteVictoryAgainstYouDisplayManager(pointspritebatch, Offset);
		}
	}
}
