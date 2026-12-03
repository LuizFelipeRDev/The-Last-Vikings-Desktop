using System;
using Microsoft.Xna.Framework.Graphics;
using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.PVP_Manager;
using TinyNiceVikings.Network.Social.GameFriendViewer;
using TinyNiceVikings.Network.Social.GameFriendViewer.WaitingMessage;
using TinyNiceVikings.PVPRaid.Oponent;

namespace TinyNiceVikings.PVPRaid.OpponentPicker;

internal class OpponentPickerManagee
{
	internal static bool IsFightingRandomEnemy;

	internal static string UIDOfOpponent;

	private OpponentPanelOverlay opponentpickerframe;

	private bool WaitingForAnotherPLayersArmy;

	private bool WaitingToPickFriend;

	private bool WaitingToPickNemeses;

	private GameFriendViewerManager friendviewermanager;

	private WaitingMessageManager waitingmanager;

	public OpponentPickerManagee(PersistentNetworkManager persistentnetworkmanager, Player player)
	{
		IsFightingRandomEnemy = false;
		opponentpickerframe = new OpponentPanelOverlay(player);
		if (persistentnetworkmanager.networkpvpManager == null)
		{
			persistentnetworkmanager.networkpvpManager = new NetworkPVPManager();
		}
		WaitingForAnotherPLayersArmy = false;
		WaitingToPickFriend = false;
	}

	public bool UpdateOpponentPickerManager(Player player, float DeltaTime, PersistentNetworkManager persistentnetworkmanager, out bool GoBackDueToError, out bool GoBackToArmySelect)
	{
		GoBackToArmySelect = false;
		GoBackDueToError = false;
		bool result = false;
		bool socialhinttextIsActive = false;
		if (friendviewermanager != null && friendviewermanager.socialhinttext != null)
		{
			socialhinttextIsActive = friendviewermanager.socialhinttext.IsActive;
		}
		if (opponentpickerframe.UpdateOpponentPanelOverlay(player, DeltaTime, socialhinttextIsActive, WaitingToPickFriend, WaitingToPickNemeses, WaitingForAnotherPLayersArmy))
		{
			if (opponentpickerframe.PickedRandomOpponent && !WaitingForAnotherPLayersArmy)
			{
				WaitingForAnotherPLayersArmy = true;
				persistentnetworkmanager.networkpvpManager.GetRandomOpponentForPVPBattle();
				waitingmanager = new WaitingMessageManager(" ", IsRandomOpponent: true);
				IsFightingRandomEnemy = true;
				OponentManager.IsBattlingFriend = false;
			}
			else if (opponentpickerframe.PickedBattleFriend && !WaitingToPickFriend && !WaitingForAnotherPLayersArmy)
			{
				WaitingToPickFriend = true;
				friendviewermanager = new GameFriendViewerManager(player, FRIENDSLISTVIEWERTYPE.SelectOnUserForBattle, -1);
				OponentManager.IsBattlingFriend = true;
			}
			else if (opponentpickerframe.PickedNemesis && !WaitingToPickNemeses)
			{
				WaitingToPickNemeses = true;
				friendviewermanager = new GameFriendViewerManager(player, FRIENDSLISTVIEWERTYPE.SelectNemesis, opponentpickerframe.NemesisIndexSelected);
			}
			else if (opponentpickerframe.PickedBack)
			{
				GoBackToArmySelect = true;
			}
		}
		if ((WaitingToPickFriend || WaitingToPickNemeses) && friendviewermanager.UpdateGameFriendViewerManager(DeltaTime, player))
		{
			if (friendviewermanager.IsGoingBack)
			{
				WaitingToPickFriend = false;
				WaitingToPickNemeses = false;
				opponentpickerframe.LerpBackOn(player);
			}
			else
			{
				string text = "";
				string text2 = " ";
				bool flag = false;
				for (int i = 0; i < friendviewermanager.friends.Count; i++)
				{
					if (friendviewermanager.friends[i].FriendIsSelected && !flag)
					{
						text = friendviewermanager.friends[i].Friend_Ref.GetThisUID(SocialType.Vikings_UID, out var HasThisID);
						if (HasThisID)
						{
							text2 = friendviewermanager.friends[i].DisplayName;
							flag = true;
						}
					}
				}
				if (!flag && WaitingToPickNemeses && opponentpickerframe.NemesisIndexSelected == 0)
				{
					player.playerpvpinfo.DeselectNemesis(IsPrimaryNemesis: true, -1, player);
				}
				if (WaitingToPickNemeses)
				{
					if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
					{
						if (opponentpickerframe.NemesisIndexSelected != 0)
						{
							throw new Exception("Player selected secondary ID, this should be in the List...Or Pop Up the subscription IAP");
						}
						player.playerpvpinfo.HasSelectedANemesis = true;
						player.annalyicsSaveFlags.AssignedNemesis(player);
						player.playerpvpinfo.SelectedNemesisUID = text;
						player.playerpvpinfo.SelectedNemesisDisplayName = text2;
						player.pvp_ticketsystem.SetUploadArmy();
					}
					CancelNemesisView(player);
				}
				else
				{
					UIDOfOpponent = text;
					waitingmanager = new WaitingMessageManager(text2, IsRandomOpponent: false);
					WaitingForAnotherPLayersArmy = true;
					IsFightingRandomEnemy = false;
					WaitingToPickFriend = false;
					persistentnetworkmanager.networkpvpManager.GetSpecificOpponentFromServer(UIDOfOpponent);
				}
			}
		}
		if (WaitingForAnotherPLayersArmy)
		{
			bool flag2 = waitingmanager.UpdateWaitingMessageManager(DeltaTime, player);
			if (!persistentnetworkmanager.networkpvpManager.WaitingForOpponentArmyData && waitingmanager.IsWaiting)
			{
				if (persistentnetworkmanager.networkpvpManager.playerPVPResponse.errortype != ServerRequestErrorType.NoError_EverythingIsGreat)
				{
					waitingmanager.DisplayError(persistentnetworkmanager.networkpvpManager.playerPVPResponse.errortype);
				}
				else
				{
					waitingmanager.EnemyIsRetrieved();
				}
			}
			if (flag2)
			{
				if (persistentnetworkmanager.networkpvpManager.playerPVPResponse.errortype != ServerRequestErrorType.NoError_EverythingIsGreat)
				{
					GoBackDueToError = true;
				}
				else
				{
					result = true;
				}
			}
		}
		return result;
	}

	private void CancelNemesisView(Player player)
	{
		WaitingToPickNemeses = false;
		opponentpickerframe.PickedNemesis = false;
		opponentpickerframe.LerpBackOn(player);
	}

	public void DrawOpponentPickerManagee(SpriteBatch pointspritebatch)
	{
		opponentpickerframe.DrawOpponentPanelOverlay(pointspritebatch);
		if (WaitingToPickFriend || WaitingToPickNemeses)
		{
			friendviewermanager.DrawGameFriendViewerManager(pointspritebatch);
		}
		if (WaitingForAnotherPLayersArmy)
		{
			waitingmanager.DrawWaitingMessageManager(pointspritebatch);
		}
	}
}
