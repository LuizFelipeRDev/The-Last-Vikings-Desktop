using System.Collections.Generic;
using SEngine;
using Spring.Comms;
using SpringSocial;
using SpringSocial.Facebook;
using TinyNiceVikings.Network.Friends;
using TinyNiceVikings.Network.Messages.MessageTypes;

namespace TinyNiceVikings;

internal class FreindsList_tlv
{
	public List<Friend_tlv> friends;

	public FreindsList_tlv()
	{
		friends = new List<Friend_tlv>();
	}

	public bool SortAlphabetically()
	{
		bool result = false;
		for (int i = 0; i < friends.Count; i++)
		{
			if (i <= 0)
			{
				continue;
			}
			bool flag = true;
			int num = i;
			while (flag)
			{
				if (num > 0)
				{
					if (string.IsNullOrEmpty(friends[num].CurrentDisplayName) || friends[num].CurrentDisplayName.Length == 0)
					{
						friends[num].CurrentDisplayName = " ";
					}
					if (friends[num].CurrentDisplayName[0] < friends[num - 1].CurrentDisplayName[0])
					{
						Friend_tlv value = friends[num - 1];
						friends[num - 1] = friends[num];
						friends[num] = value;
						num--;
						result = true;
					}
					else if (friends[num].CurrentDisplayName[0] == friends[num - 1].CurrentDisplayName[0])
					{
						bool flag2 = true;
						int num2 = num;
						while (flag2)
						{
							if (num2 > 0)
							{
								if (friends[num2 - 1].CurrentDisplayName.Length > 1)
								{
									if (friends[num2].CurrentDisplayName[1] < friends[num2 - 1].CurrentDisplayName[1] && friends[num2].CurrentDisplayName[0] == friends[num2 - 1].CurrentDisplayName[0])
									{
										Friend_tlv value2 = friends[num2 - 1];
										friends[num2 - 1] = friends[num2];
										friends[num2] = value2;
										num2--;
										result = true;
									}
									else
									{
										flag2 = false;
										flag = false;
									}
								}
								else
								{
									flag2 = false;
									flag = false;
								}
							}
							else
							{
								flag2 = false;
							}
						}
					}
					else
					{
						flag = false;
					}
				}
				else
				{
					flag = false;
				}
			}
		}
		return result;
	}

	private void RecursiveSort(int IndexToSort)
	{
	}

	public void AddFriendsFromMessage(Message_AddFriend message)
	{
		int num = -1;
		for (int i = 0; i < message.st.Count; i++)
		{
			if (message.st[i] == SocialType.Vikings_UID)
			{
				num = i;
			}
		}
		int num2 = -1;
		if (num > -1)
		{
			num2 = DoesAnyFriendHaveThisID(SocialType.Vikings_UID, message.stuid[num]);
		}
		if (num2 >= 0)
		{
			for (int j = 0; j < message.st.Count; j++)
			{
				friends[num2].AddNewOrExistingID(message.DName, message.st[j], message.stuid[j]);
			}
			return;
		}
		for (int k = 0; k < message.st.Count; k++)
		{
			if (num2 < 0)
			{
				num2 = DoesAnyFriendHaveThisID(message.st[k], message.stuid[k]);
			}
		}
		if (num2 == -1)
		{
			Friend_tlv friend_tlv = new Friend_tlv();
			for (int l = 0; l < message.st.Count; l++)
			{
				friend_tlv.AddNewOrExistingID(message.DName, message.st[l], message.stuid[l]);
			}
			friend_tlv.FirstSocialTypeEverUsed = (SocialType)message.Srce;
			friends.Add(friend_tlv);
		}
		else
		{
			for (int m = 0; m < message.st.Count; m++)
			{
				friends[num2].AddNewOrExistingID(message.DName, message.st[m], message.stuid[m]);
			}
		}
	}

	private int DoesAnyFriendHaveThisID(SocialType socialtype, string UID)
	{
		int result = -1;
		bool HasThisID = false;
		for (int i = 0; i < friends.Count; i++)
		{
			string thisUID = friends[i].GetThisUID(socialtype, out HasThisID);
			if (HasThisID && UID == thisUID)
			{
				result = i;
			}
		}
		return result;
	}

	public bool TryToAddFriendFromFromSpringCenter(SpringCenterManager.FriendData GCfriend)
	{
		bool flag = false;
		SocialType socialManager_SocialType_DeprecateToSocialType = SocialPair.GetSocialManager_SocialType_DeprecateToSocialType(SocialManager_SocialType_Deprecate.GooglePlayServices);
		int num = 0;
		for (int i = 0; i < friends.Count; i++)
		{
			bool HasThisID;
			string thisUID = friends[i].GetThisUID(socialManager_SocialType_DeprecateToSocialType, out HasThisID);
			if (HasThisID && thisUID == GCfriend.id)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			Friend_tlv friend_tlv = new Friend_tlv();
			friend_tlv.SetUpNewFriend(socialManager_SocialType_DeprecateToSocialType, GCfriend.id, GCfriend.displayName);
		}
		return !flag;
	}

	public bool RemotePlayerJustAddedMeAsAFriend(Message_AddFriend messagefrompotentiallynewfriendwhoaddedmeremoteley)
	{
		bool flag = false;
		string text = "";
		for (int i = 0; i < messagefrompotentiallynewfriendwhoaddedmeremoteley.st.Count; i++)
		{
			if (flag)
			{
				continue;
			}
			for (int j = 0; j < friends.Count; j++)
			{
				if (flag)
				{
					continue;
				}
				bool flag2 = false;
				text = friends[j].GetThisUID(messagefrompotentiallynewfriendwhoaddedmeremoteley.st[i], out var HasThisID);
				if (HasThisID && text == messagefrompotentiallynewfriendwhoaddedmeremoteley.stuid[i])
				{
					flag = true;
					for (int k = 0; k < messagefrompotentiallynewfriendwhoaddedmeremoteley.st.Count; k++)
					{
						friends[j].AddNewOrExistingID(messagefrompotentiallynewfriendwhoaddedmeremoteley.DName, messagefrompotentiallynewfriendwhoaddedmeremoteley.st[k], messagefrompotentiallynewfriendwhoaddedmeremoteley.stuid[k]);
					}
					friends[j].FirstSocialTypeEverUsed = (SocialType)messagefrompotentiallynewfriendwhoaddedmeremoteley.Srce;
				}
			}
		}
		return flag;
	}

	public void AddFacebookFriend(FacebookUser facebookuser)
	{
		Friend_tlv friend_tlv = new Friend_tlv();
		if (friend_tlv.SetUpNewFriend(SocialType.Facebook, facebookuser.id, facebookuser.name))
		{
			friends.Add(friend_tlv);
		}
	}

	public bool AddFriendFromUserCode_AfterServerRetrieval(string FriendCode, string PixonsUID = null, string username = null, string VikingsUID = null)
	{
		bool result = false;
		int num = FindIndexOfThisFrindCode(FriendCode);
		int IndexOfPixonaID = -1;
		int IndexOfVikingUID = -1;
		FriendCodeRetrieved_FindExistingUserToMerge(ref IndexOfPixonaID, ref IndexOfVikingUID, PixonsUID, VikingsUID);
		if (IndexOfVikingUID >= 1 || IndexOfPixonaID >= 1)
		{
			result = true;
		}
		if (IndexOfVikingUID > -1 && IndexOfPixonaID > -1 && IndexOfVikingUID != IndexOfPixonaID)
		{
			MergUsersAfterFriendCodeRetrieved(ref IndexOfPixonaID, ref IndexOfVikingUID, PixonsUID, VikingsUID);
		}
		if ((IndexOfVikingUID == -1 && IndexOfPixonaID >= 0) || (IndexOfPixonaID == -1 && IndexOfVikingUID >= 0))
		{
			if (IndexOfVikingUID == -1)
			{
				friends[IndexOfPixonaID].AddNewOrExistingID(null, SocialType.Vikings_UID, VikingsUID);
				IndexOfVikingUID = IndexOfPixonaID;
			}
			else if (IndexOfPixonaID == -1)
			{
				friends[IndexOfVikingUID].AddNewOrExistingID(null, SocialType.Pixona, PixonsUID);
				IndexOfVikingUID = IndexOfPixonaID;
			}
		}
		if (IndexOfVikingUID > -1)
		{
			friends[IndexOfVikingUID].AddNewOrExistingID(username, SocialType.FriendCode, FriendCode);
		}
		else if (num > -1)
		{
			if (!string.IsNullOrEmpty(PixonsUID))
			{
				friends[num].AddNewOrExistingID("", SocialType.Pixona, PixonsUID);
			}
			if (!string.IsNullOrEmpty(VikingsUID))
			{
				friends[num].AddNewOrExistingID("", SocialType.Vikings_UID, VikingsUID);
			}
			IndexOfVikingUID = num;
		}
		else
		{
			Friend_tlv friend_tlv = new Friend_tlv();
			friend_tlv.AddNewOrExistingID(username, SocialType.Pixona, PixonsUID);
			friend_tlv.AddNewOrExistingID(username, SocialType.Vikings_UID, VikingsUID);
			friend_tlv.AddNewOrExistingID(username, SocialType.FriendCode, FriendCode);
			friends.Add(friend_tlv);
			SortAlphabetically();
			IndexOfVikingUID = friends.Count - 1;
		}
		IndexOfVikingUID = FindIndexOfThisFrindCode(FriendCode);
		if (IndexOfVikingUID > -1 && friends[IndexOfVikingUID].CurrentDisplayName != username && !string.IsNullOrEmpty(username))
		{
			friends[IndexOfVikingUID].CurrentDisplayName = username;
			SortAlphabetically();
		}
		return result;
	}

	public void TryToGetFriendFromServerWithFriendCode(Player player, string UserCodeOfFriendToFind)
	{
		player.livestats.FindMyFriendWithACode = true;
		player.livestats.FriendCodeToFind = UserCodeOfFriendToFind;
	}

	public int FindIndexOfThisFrindCode(string FriendCode)
	{
		int num = -1;
		for (int i = 0; i < friends.Count; i++)
		{
			if (num != -1)
			{
				continue;
			}
			for (int j = 0; j < friends[i].socials.Count; j++)
			{
				if (friends[i].socials[j].socialsignintype == SocialType.FriendCode && friends[i].socials[j].Social_UID == FriendCode)
				{
					num = i;
				}
			}
		}
		return num;
	}

	private void FriendCodeRetrieved_FindExistingUserToMerge(ref int IndexOfPixonaID, ref int IndexOfVikingUID, string PixonsUID, string VikingsUID)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (!string.IsNullOrEmpty(PixonsUID))
		{
			flag = true;
		}
		if (!string.IsNullOrEmpty(VikingsUID))
		{
			flag2 = true;
		}
		if (!(flag || flag2))
		{
			return;
		}
		for (int i = 0; i < friends.Count; i++)
		{
			for (int j = 0; j < friends[i].socials.Count; j++)
			{
				if (flag && friends[i].socials[j].socialsignintype == SocialType.Pixona && friends[i].socials[j].Social_UID == PixonsUID)
				{
					IndexOfPixonaID = i;
				}
				if (flag2 && friends[i].socials[j].socialsignintype == SocialType.Vikings_UID && friends[i].socials[j].Social_UID == VikingsUID)
				{
					IndexOfVikingUID = i;
				}
			}
		}
	}

	private void MergUsersAfterFriendCodeRetrieved(ref int IndexOfPixonaID, ref int IndexOfVikingUID, string PixonsUID, string VikingsUID)
	{
		int index = IndexOfPixonaID;
		int num = IndexOfVikingUID;
		if (IndexOfVikingUID > IndexOfPixonaID)
		{
			index = IndexOfVikingUID;
			num = IndexOfPixonaID;
		}
		string currentDisplayName = friends[index].CurrentDisplayName;
		if (friends[num].CurrentDisplayName != currentDisplayName && !string.IsNullOrEmpty(currentDisplayName))
		{
			friends[num].CurrentDisplayName = currentDisplayName;
		}
		friends.RemoveAt(index);
		IndexOfVikingUID = num;
		IndexOfPixonaID = num;
		for (int i = 0; i < friends[num].socials.Count; i++)
		{
			if (friends[num].socials[i].socialsignintype == SocialType.Pixona && friends[num].socials[i].Social_UID != PixonsUID)
			{
				friends[num].socials[i].Social_UID = PixonsUID;
			}
			if (friends[num].socials[i].socialsignintype == SocialType.Vikings_UID && friends[num].socials[i].Social_UID != VikingsUID)
			{
				friends[num].socials[i].Social_UID = VikingsUID;
			}
		}
	}

	public void OverwriteVikingUIDFromUpdateMessage(Message_NewVikingUID messagefromotherplayer)
	{
		bool flag = false;
		for (int i = 0; i < friends.Count; i++)
		{
			if (friends[i].GetThisUID(SocialType.Facebook, out var HasThisID) == messagefromotherplayer.faceBookUID)
			{
				flag = true;
				if (friends[i].GetThisUID(SocialType.Vikings_UID, out HasThisID) != messagefromotherplayer.newUID)
				{
					friends[i].OverwriteThisUID(SocialType.Vikings_UID, messagefromotherplayer.newUID, out var _);
				}
			}
		}
		if (flag)
		{
		}
	}

	public void AssignFreindsVikingUIDs(GetIDResponse response, Player player)
	{
		for (int i = 0; i < response.vikingusers.Count; i++)
		{
			for (int j = 0; j < friends.Count; j++)
			{
				bool HasThisID;
				string thisUID = friends[j].GetThisUID(SocialType.Facebook, out HasThisID);
				if (!(response.vikingusers[i].FaceBookUID == thisUID))
				{
					continue;
				}
				friends[j].GetThisUID(SocialType.Vikings_UID, out HasThisID);
				if (!HasThisID)
				{
					Message_AddFriend message_AddFriend = new Message_AddFriend();
					message_AddFriend.DName = player.socialData.GetMainDisplayName();
					message_AddFriend.Srce = (byte)friends[j].FirstSocialTypeEverUsed;
					for (int k = 0; k < player.socialData.socials.Count; k++)
					{
						message_AddFriend.st.Add(player.socialData.socials[k].socialsignintype);
						message_AddFriend.stuid.Add(player.socialData.socials[k].Social_UID);
					}
					player.playermessagemanager.AddNewMessageToSend(message_AddFriend, response.vikingusers[i].VikingsUID, SocialType.Vikings_UID);
				}
				friends[j].AddNewOrExistingID(friends[j].CurrentDisplayName, SocialType.Vikings_UID, response.vikingusers[i].VikingsUID);
				friends[j].AddNewOrExistingID(friends[j].CurrentDisplayName, SocialType.Pixona, response.vikingusers[i].PixonaUID);
			}
		}
	}

	public string FindThisFriendsUserName(string UID, out bool FoundThisFriend)
	{
		FoundThisFriend = false;
		for (int i = 0; i < friends.Count; i++)
		{
			for (int j = 0; j < friends[i].socials.Count; j++)
			{
				if (UID == friends[i].socials[j].Social_UID)
				{
					FoundThisFriend = true;
					return friends[i].CurrentDisplayName;
				}
			}
		}
		string result = "Missing Name";
		if (!FoundThisFriend)
		{
		}
		return result;
	}

	public List<string> GetAllFreindsVikingUIDS()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < friends.Count; i++)
		{
			bool HasThisID = false;
			string thisUID = friends[i].GetThisUID(SocialType.Vikings_UID, out HasThisID);
			if (HasThisID)
			{
				list.Add(thisUID);
			}
		}
		return list;
	}

	public void RemoveFriend()
	{
	}

	public void LoadFreindsList_tlv(Reader reader)
	{
		int _out = 0;
		friends = new List<Friend_tlv>();
		reader.ReadInt("ff", ref _out);
		for (int i = 0; i < _out; i++)
		{
			Friend_tlv friend_tlv = new Friend_tlv();
			friend_tlv.LoadFriend_tlv(reader);
			friends.Add(friend_tlv);
		}
	}

	public void SaveFreindsList_tlv(Writer writer)
	{
		writer.WriteInt("ff", friends.Count);
		for (int i = 0; i < friends.Count; i++)
		{
			friends[i].SaveFriend_tlv(writer);
		}
	}

	public void LoadV35(Reader reader)
	{
		for (int i = 0; i < friends.Count; i++)
		{
			friends[i].LoadFriend_V35(reader);
		}
	}

	public void SaveV35(Writer writer)
	{
		for (int i = 0; i < friends.Count; i++)
		{
			friends[i].SaveFriend_V35(writer);
		}
	}
}
