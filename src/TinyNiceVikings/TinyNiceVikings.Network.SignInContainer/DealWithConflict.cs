using System.Collections.Generic;
using Spring.Comms;
using TinyNiceVikings.Network.Messages.MessageTypes;

namespace TinyNiceVikings.Network.SignInContainer;

internal class DealWithConflict
{
	internal static bool HasARemote = false;

	private static List<Message_ChangePixonaID> changeIDMessageList;

	internal static SocialType SocialTypeThatCausedConflict;

	internal static void DealWithNewPixonaUID(Player player, string NewPixonsUID, string NewVikingsUID, string NewAccessToken, SocialType socialtypeThePlayerWasTryingToRegisterAsASubAccount)
	{
		bool HasThisID = false;
		SocialTypeThatCausedConflict = socialtypeThePlayerWasTryingToRegisterAsASubAccount;
		string thisUID = player.socialData.GetThisUID(SocialType.Pixona, out HasThisID);
		if (HasThisID)
		{
			string thisUID2 = player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
			if (HasThisID && NewVikingsUID.Length > 0)
			{
				UpdateFriendOnMyUIDList(thisUID, thisUID2, NewPixonsUID, NewVikingsUID, player);
			}
		}
		player.socialData.ForceOverwriteSocial(SocialType.Pixona, NewPixonsUID, NewAccessToken);
		if (NewVikingsUID.Length > 0)
		{
			player.socialData.ForceOverwriteSocial(SocialType.Vikings_UID, NewVikingsUID, NewAccessToken);
		}
		player.socialData.AccessToken = NewAccessToken;
	}

	private static void UpdateFriendOnMyUIDList(string OriginalPixonaUID, string OriginalVikingsUID, string CurrentPixonaUID, string CurrentVikingsUID, Player player)
	{
		for (int i = 0; i < player.friendslist.friends.Count; i++)
		{
			Message_ChangePixonaID message_ChangePixonaID = new Message_ChangePixonaID();
			message_ChangePixonaID.SendersOldPixonaUID = OriginalPixonaUID;
			message_ChangePixonaID.SendersOldVikingsUID = OriginalVikingsUID;
			message_ChangePixonaID.SendersNewPixonaUID = CurrentPixonaUID;
			message_ChangePixonaID.SendersNewVikingsUID = CurrentVikingsUID;
			message_ChangePixonaID.messagetype = NETWORKMESSAGETYPE.PixonaUIDReplaced;
			bool HasThisID;
			string thisUID = player.friendslist.friends[i].GetThisUID(SocialType.Vikings_UID, out HasThisID);
			if (HasThisID)
			{
				player.playermessagemanager.AddNewMessageToSend(message_ChangePixonaID, thisUID, SocialType.Vikings_UID);
			}
		}
	}

	internal static void SetDealWithOtherPlayerUpdatingUID(Message_ChangePixonaID message)
	{
		HasARemote = true;
		if (changeIDMessageList == null)
		{
			changeIDMessageList = new List<Message_ChangePixonaID>();
		}
	}

	internal static void DealWithOtherPlayerUpdatingUID(Player player)
	{
		if (changeIDMessageList.Count <= 0)
		{
			return;
		}
		for (int num = changeIDMessageList.Count - 1; num > -1; num--)
		{
			bool HasThisID;
			if (changeIDMessageList[num].SendersNewPixonaUID != changeIDMessageList[num].SendersOldPixonaUID)
			{
				for (int i = 0; i < player.friendslist.friends.Count; i++)
				{
					if (player.friendslist.friends[i].GetThisUID(SocialType.Pixona, out HasThisID) == changeIDMessageList[num].SendersOldPixonaUID)
					{
						player.friendslist.friends[i].OverwriteThisUID(SocialType.Pixona, changeIDMessageList[num].SendersNewPixonaUID, out var WasSuccesful);
						if (!WasSuccesful)
						{
							player.friendslist.friends[i].AddNewOrExistingID("", SocialType.Pixona, changeIDMessageList[num].SendersNewPixonaUID);
						}
						player.friendslist.friends[i].OverwriteThisUID(SocialType.Vikings_UID, changeIDMessageList[num].SendersNewVikingsUID, out WasSuccesful);
						if (!WasSuccesful)
						{
							player.friendslist.friends[i].AddNewOrExistingID("", SocialType.Vikings_UID, changeIDMessageList[num].SendersNewVikingsUID);
						}
					}
				}
			}
			else if (changeIDMessageList[num].SendersNewVikingsUID != changeIDMessageList[num].SendersOldVikingsUID)
			{
				for (int j = 0; j < player.friendslist.friends.Count; j++)
				{
					if (player.friendslist.friends[j].GetThisUID(SocialType.Vikings_UID, out HasThisID) == changeIDMessageList[num].SendersOldVikingsUID)
					{
						player.friendslist.friends[j].OverwriteThisUID(SocialType.Pixona, changeIDMessageList[num].SendersNewPixonaUID, out var WasSuccesful2);
						if (!WasSuccesful2)
						{
							player.friendslist.friends[j].AddNewOrExistingID("", SocialType.Pixona, changeIDMessageList[num].SendersNewPixonaUID);
						}
						player.friendslist.friends[j].OverwriteThisUID(SocialType.Vikings_UID, changeIDMessageList[num].SendersNewVikingsUID, out WasSuccesful2);
						if (!WasSuccesful2)
						{
							player.friendslist.friends[j].AddNewOrExistingID("", SocialType.Vikings_UID, changeIDMessageList[num].SendersNewVikingsUID);
						}
					}
				}
			}
			changeIDMessageList.RemoveAt(num);
			HasARemote = false;
		}
	}
}
