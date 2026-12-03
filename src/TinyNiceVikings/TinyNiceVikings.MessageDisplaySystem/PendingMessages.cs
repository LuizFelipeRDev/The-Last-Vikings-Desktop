using System;
using System.Collections.Generic;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.Network.SignInContainer;

namespace TinyNiceVikings.MessageDisplaySystem;

internal class PendingMessages
{
	internal static List<MessageBase> pendingmessages;

	internal static List<MessageBase> messagesShown;

	internal static bool WaitingToDisplayInstantlyImportantMessage = false;

	internal static bool WaitingToDisplayNormalPriorityMessage = false;

	internal static void AddNewmessage(MessageBase MessageToAdd, Player player)
	{
		if (pendingmessages == null)
		{
			pendingmessages = new List<MessageBase>();
			messagesShown = new List<MessageBase>();
		}
		if (messagesShown == null)
		{
			messagesShown = new List<MessageBase>();
		}
		bool flag = true;
		if (MessageToAdd is Message_Serverstatus)
		{
			flag = false;
			Message_Serverstatus message_Serverstatus = (Message_Serverstatus)MessageToAdd;
			LiveStats.EventIDRetrievedFromServer = true;
			LiveStats.EventID = Convert.ToInt32(message_Serverstatus.CurrentEventUID);
			if (message_Serverstatus.VersionNumberForThisUsersRegionAndPlatform > Game1.VersionNumber)
			{
				LOCALMESSAGE_VersionNumberError item = new LOCALMESSAGE_VersionNumberError(message_Serverstatus.VersionNumberForThisUsersRegionAndPlatform);
				WaitingToDisplayInstantlyImportantMessage = true;
				pendingmessages.Add(item);
			}
		}
		else if (MessageToAdd is Message_ChangePixonaID)
		{
			messagesShown.Add(MessageToAdd);
			DealWithConflict.SetDealWithOtherPlayerUpdatingUID((Message_ChangePixonaID)MessageToAdd);
		}
		else if (MessageToAdd is LOCALMESSAGE_GhostingNotCompleted)
		{
			WaitingToDisplayInstantlyImportantMessage = true;
		}
		else if (MessageToAdd is LOCALMESSAGE_Ghost_UIDSwitched_HadCloudSave)
		{
			WaitingToDisplayInstantlyImportantMessage = true;
		}
		else if (MessageToAdd is LOCALMESSAGE_SocialSignInError)
		{
			WaitingToDisplayInstantlyImportantMessage = true;
		}
		else if (MessageToAdd is Message_AddFriend && player.friendslist.RemotePlayerJustAddedMeAsAFriend(MessageToAdd as Message_AddFriend))
		{
			flag = false;
		}
		if (flag)
		{
			pendingmessages.Add(MessageToAdd);
			WaitingToDisplayNormalPriorityMessage = true;
		}
	}

	internal static void CheckPendingMessagesForAnythingToShow()
	{
		WaitingToDisplayInstantlyImportantMessage = false;
		WaitingToDisplayNormalPriorityMessage = false;
		for (int i = 0; i < pendingmessages.Count; i++)
		{
			if (pendingmessages[i] is LOCALMESSAGE_VersionNumberError)
			{
				WaitingToDisplayInstantlyImportantMessage = true;
			}
			if (pendingmessages[i] is LOCALMESSAGE_GhostingNotCompleted)
			{
				WaitingToDisplayInstantlyImportantMessage = true;
			}
			else
			{
				WaitingToDisplayNormalPriorityMessage = true;
			}
		}
	}

	internal static MessageBase GetMostImportantMessage(bool ForceUnimportant = false)
	{
		if (!ForceUnimportant)
		{
			for (int i = 0; i < pendingmessages.Count; i++)
			{
				if (pendingmessages[i] is LOCALMESSAGE_VersionNumberError)
				{
					return pendingmessages[i];
				}
			}
		}
		if (!ForceUnimportant)
		{
			for (int j = 0; j < pendingmessages.Count; j++)
			{
				if (pendingmessages[j] is LOCALMESSAGE_SocialSignInError)
				{
					return pendingmessages[j];
				}
			}
		}
		if (!ForceUnimportant)
		{
			for (int k = 0; k < pendingmessages.Count; k++)
			{
				if (pendingmessages[k] is LOCALMESSAGE_GhostingNotCompleted)
				{
					return pendingmessages[k];
				}
			}
		}
		if (!ForceUnimportant)
		{
			for (int l = 0; l < pendingmessages.Count; l++)
			{
				if (pendingmessages[l] is LOCALMESSAGE_Ghost_UIDSwitched_HadCloudSave)
				{
					return pendingmessages[l];
				}
			}
		}
		for (int m = 0; m < pendingmessages.Count; m++)
		{
			if (pendingmessages[m] is Message_NewVikingUID)
			{
				return pendingmessages[m];
			}
		}
		for (int n = 0; n < pendingmessages.Count; n++)
		{
			if (pendingmessages[n] is LOCALMESSAGE_PurchaseCannotBeTried)
			{
				return pendingmessages[n];
			}
		}
		for (int num = 0; num < pendingmessages.Count; num++)
		{
			if (pendingmessages[num] is Message_Dev_SetDisplayName)
			{
				return pendingmessages[num];
			}
		}
		for (int num2 = 0; num2 < pendingmessages.Count; num2++)
		{
			if (pendingmessages[num2] is MessageBase_GeneralAnnouncement)
			{
				return pendingmessages[num2];
			}
		}
		for (int num3 = 0; num3 < pendingmessages.Count; num3++)
		{
			if (pendingmessages[num3] is Message_AddFriend)
			{
				return pendingmessages[num3];
			}
		}
		int num4 = 0;
		if (num4 < pendingmessages.Count)
		{
			return pendingmessages[num4];
		}
		return null;
	}
}
