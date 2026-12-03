using System.Collections.Generic;
using SEngine;
using Spring.Comms;
using TinyNiceVikings.Network.Social;

namespace TinyNiceVikings;

internal class SocialDataBase
{
	public List<Social_ID_Pair> socials;

	public string CurrentDisplayName;

	public bool DisplayNameHasBeenSet;

	private bool HasPixonaID;

	private bool NeedsPixonaIDFromServer;

	private bool HasFaceBook;

	public SocialType FirstSocialTypeEverUsed;

	public SocialDataBase()
	{
		socials = new List<Social_ID_Pair>();
	}

	internal static string GetSocialTypeTpString(SocialType socialtype)
	{
		string result = " ";
		switch (socialtype)
		{
		case SocialType.EmailAddress:
			result = "EMAIL";
			break;
		case SocialType.Facebook:
			result = "FACEBOOK";
			break;
		case SocialType.FriendCode:
			result = "USER CODE";
			break;
		case SocialType.GooglePlayServices:
			result = "GOOGLE PLAY";
			break;
		case SocialType.IOS_GameCentre:
			result = "GAME CENTER";
			break;
		case SocialType.PhoneNumber:
			result = "PHONE NUMBER";
			break;
		case SocialType.Pixona:
			result = "PIXONA";
			break;
		case SocialType.Vikings_UID:
			result = "THE LAST VIKINGS";
			break;
		}
		return result;
	}

	public bool AddNewOrExistingID(string UserDisplayName, SocialType socialtype, string UID)
	{
		bool result = false;
		bool WasDuplicateID = false;
		bool WasUIDConflict = false;
		CheckForDuplicates(out var WasResignInWithExistingAccount, out WasDuplicateID, socialtype, UID, out WasUIDConflict);
		if (!string.IsNullOrEmpty(UID) && (!WasDuplicateID || WasResignInWithExistingAccount) && !WasDuplicateID)
		{
			if (WasUIDConflict)
			{
				RemoveThisSocialType(socialtype);
			}
			result = true;
			Social_ID_Pair social_ID_Pair = new Social_ID_Pair();
			social_ID_Pair.Social_UID = UID;
			social_ID_Pair.socialsignintype = socialtype;
			if (!HasPixonaID || socialtype == SocialType.Pixona)
			{
				CurrentDisplayName = UserDisplayName;
				DisplayNameHasBeenSet = true;
			}
			if (string.IsNullOrEmpty(CurrentDisplayName) && !string.IsNullOrEmpty(UserDisplayName))
			{
				CurrentDisplayName = UserDisplayName;
				DisplayNameHasBeenSet = true;
			}
			if (socialtype != SocialType.Pixona && !HasPixonaID)
			{
				NeedsPixonaIDFromServer = true;
			}
			if (socialtype == SocialType.FriendCode)
			{
				NeedsPixonaIDFromServer = false;
			}
			if (socials.Count == 0)
			{
				FirstSocialTypeEverUsed = socialtype;
			}
			socials.Add(social_ID_Pair);
		}
		return result;
	}

	private void ForceOverwriteThisFriendsUID_DONOTCALLUNLESSYOUKNOWWHATYOUAREDOING(int IndexOfSocial, string NewUID)
	{
		if (socials[IndexOfSocial].Social_UID != NewUID)
		{
			socials[IndexOfSocial].Social_UID = NewUID;
		}
	}

	private void RemoveThisSocialType(SocialType socialtype)
	{
		for (int num = socials.Count - 1; num > -1; num--)
		{
			if (socials[num].socialsignintype == socialtype)
			{
				socials.RemoveAt(num);
			}
		}
	}

	private void CheckForDuplicates(out bool WasResignInWithExistingAccount, out bool WasDuplicateID, SocialType socialtype, string UID, out bool WasUIDConflict)
	{
		WasUIDConflict = false;
		WasDuplicateID = false;
		WasResignInWithExistingAccount = false;
		bool HasThisID;
		if (socialtype == SocialType.Facebook && HasFaceBook)
		{
			WasResignInWithExistingAccount = true;
			if (UID == GetThisUID(SocialType.Facebook, out HasThisID))
			{
				WasDuplicateID = true;
			}
			else
			{
				WasUIDConflict = true;
				WasDuplicateID = false;
			}
		}
		if (socialtype == SocialType.Pixona && HasPixonaID)
		{
			WasResignInWithExistingAccount = true;
			if (UID == GetThisUID(SocialType.Facebook, out HasThisID))
			{
				WasDuplicateID = true;
			}
			else
			{
				WasDuplicateID = false;
			}
		}
		for (int i = 0; i < socials.Count; i++)
		{
			if (socials[i].socialsignintype == socialtype)
			{
				if (socials[i].Social_UID == UID)
				{
					WasDuplicateID = true;
					continue;
				}
				WasDuplicateID = true;
				socials[i].Social_UID = UID;
			}
		}
	}

	public void OverwriteThisUID(SocialType socialtype, string NewUID, out bool WasSuccesful)
	{
		WasSuccesful = false;
		bool flag = false;
		for (int i = 0; i < socials.Count; i++)
		{
			if (socials[i].socialsignintype == socialtype)
			{
				flag = true;
				WasSuccesful = true;
				socials[i].Social_UID = NewUID;
				break;
			}
		}
	}

	public string GetThisUID(SocialType socialtype, out bool HasThisID)
	{
		string result = "";
		HasThisID = false;
		bool flag = false;
		for (int i = 0; i < socials.Count; i++)
		{
			if (socials[i].socialsignintype == socialtype)
			{
				result = socials[i].Social_UID;
				flag = true;
				HasThisID = true;
			}
		}
		return result;
	}

	public void SaveSocialDatabase(Writer writer, bool IsLocalPlayer = true)
	{
		writer.WriteInt("s", socials.Count);
		for (int i = 0; i < socials.Count; i++)
		{
			socials[i].SaveThisSocial(writer, IsLocalPlayer);
		}
		writer.WriteString("s", CurrentDisplayName);
	}

	public void LoadSocialDataBase(Reader reader, bool IsLocalPlayer = true)
	{
		int _out = 0;
		reader.ReadInt("s", ref _out);
		socials = new List<Social_ID_Pair>();
		for (int i = 0; i < _out; i++)
		{
			Social_ID_Pair social_ID_Pair = new Social_ID_Pair();
			social_ID_Pair.LoadThisSocial(reader, IsLocalPlayer);
			if (!string.IsNullOrEmpty(social_ID_Pair.Social_UID))
			{
				socials.Add(social_ID_Pair);
			}
		}
		reader.ReadString("s", ref CurrentDisplayName);
	}

	public void SaveV35(Writer writer)
	{
		writer.WriteByte("s", (byte)FirstSocialTypeEverUsed);
		for (int i = 0; i < socials.Count; i++)
		{
			socials[i].SaveV35(writer);
		}
	}

	public void LoadV35(Reader reader)
	{
		byte _out = 0;
		reader.ReadByte("s", ref _out);
		FirstSocialTypeEverUsed = (SocialType)_out;
		for (int i = 0; i < socials.Count; i++)
		{
			socials[i].LoadV35(reader);
		}
	}
}
