using System;
using System.Collections.Generic;
using SEngine;
using SEngine.Localization;
using Spring.Comms;
using SpringSocial;
using TinyNiceVikings.Network.Social;

namespace TinyNiceVikings;

internal class SocialData
{
	public List<Social_ID_Pair> socials;

	private string CurrentDisplayName;

	public string AccessToken;

	private bool HasFaceBook;

	public bool HasPixonaID;

	private bool HasThisPlatformGC_GPGS;

	internal static string DefaultSignInName = "NOT SIGNED IN";

	public bool DisplayNameHasBeenSet;

	public bool NeedsToRegisterWithServer;

	public bool HasAccountToRegisterWithServer;

	public bool NeedsToGetFriendCode = false;

	public string UserCode;

	public bool NeedToRegisterNewDisplayNameWithServer;

	public bool HasLocalSpringCenter;

	public SocialData()
	{
		NeedToRegisterNewDisplayNameWithServer = false;
		socials = new List<Social_ID_Pair>();
		Social_ID_Pair item = new Social_ID_Pair(SocialType.Vikings_UID, Guid.NewGuid().ToString());
		socials.Add(item);
		DefaultSignInName = Localization.GetText(1318);
		CurrentDisplayName = DefaultSignInName;
		DisplayNameHasBeenSet = false;
		NeedsToRegisterWithServer = false;
	}

	public string getSPecificDisplayName(SocialType socialtype, out bool HasName)
	{
		string result = "";
		HasName = false;
		for (int num = socials.Count - 1; num > -1; num--)
		{
			if (socials[num].socialsignintype == socialtype && !string.IsNullOrEmpty(socials[num].DisplayName))
			{
				result = socials[num].DisplayName;
				HasName = true;
			}
		}
		return result;
	}

	public void SetDisplayNameFromOutSide(string DisplayName)
	{
		if (CurrentDisplayName != DisplayName)
		{
			CurrentDisplayName = DisplayName;
			NeedToRegisterNewDisplayNameWithServer = true;
		}
	}

	public string GetMainDisplayName()
	{
		string text = CurrentDisplayName;
		if (string.IsNullOrEmpty(text))
		{
			text = " ";
		}
		return text;
	}

	public void Removefacebook()
	{
		bool flag = false;
		for (int num = socials.Count - 1; num > -1; num--)
		{
			if (!flag && socials[num].socialsignintype == SocialType.Facebook)
			{
				socials.RemoveAt(num);
				HasFaceBook = false;
				flag = true;
			}
		}
		DisplayNameHasBeenSet = false;
	}

	internal static SocialType GetSprineCenterSocialTypeForThisPlatform()
	{
		return SocialType.GooglePlayServices;
	}

	public void RemoveThisPlatformSpringcentre()
	{
		SocialType socialType = SocialType.GooglePlayServices;
		bool flag = false;
		for (int num = socials.Count - 1; num > -1; num--)
		{
			if (!flag && socials[num].socialsignintype == socialType)
			{
				socials.RemoveAt(num);
				HasFaceBook = false;
				flag = true;
			}
		}
		DisplayNameHasBeenSet = false;
	}

	public void RemoveFriendCodeOnGhostingSuccess()
	{
		for (int num = socials.Count - 1; num > -1; num--)
		{
			if (socials[num].socialsignintype == SocialType.FriendCode)
			{
				socials.RemoveAt(num);
				NeedsToGetFriendCode = false;
			}
		}
	}

	public void SetFriendCode(string FriendCode)
	{
		SignInWithNewOrExistingID("", SocialType.FriendCode, FriendCode);
	}

	public void CheckHasAccountToRegisterWithServer()
	{
		HasAccountToRegisterWithServer = false;
		for (int i = 0; i < socials.Count; i++)
		{
			if (socials[i].socialsignintype != SocialType.Pixona && !socials[i].GetHasBeenRgisteredOnServer() && (socials[i].socialsignintype != SocialType.Vikings_UID || HasPixonaID))
			{
				if (socials[i].socialsignintype == SocialType.Pixona)
				{
					socials[i].SetHasBeenRgisteredOnServer(SetToThis: true);
				}
				else if (socials[i].socialsignintype == SocialType.FriendCode)
				{
					socials[i].SetHasBeenRgisteredOnServer(SetToThis: true);
				}
				else if (!socials[i].GetHasBeenRgisteredOnServer())
				{
					HasAccountToRegisterWithServer = true;
				}
			}
		}
	}

	public bool CheckHasAThisccountBeenRegisteredWithServer(SocialType socialtype, out bool DidExiist)
	{
		bool result = false;
		DidExiist = false;
		for (int i = 0; i < socials.Count; i++)
		{
			if (socials[i].socialsignintype == socialtype)
			{
				DidExiist = true;
				if (socials[i].GetHasBeenRgisteredOnServer())
				{
					result = true;
				}
			}
		}
		return result;
	}

	public Social_ID_Pair GetBestSocialID()
	{
		bool flag = false;
		if (HasPixonaID)
		{
			return ForceGetThisSocialPair_DONOTCALL(SocialType.Pixona);
		}
		if (HasFaceBook)
		{
			return ForceGetThisSocialPair_DONOTCALL(SocialType.Facebook);
		}
		return ForceGetThisSocialPair_DONOTCALL(SocialType.Vikings_UID);
	}

	public void ConfirmAddingThisAliasToServer(SocialType socialtype)
	{
		for (int i = 0; i < socials.Count; i++)
		{
			if (socials[i].socialsignintype == socialtype)
			{
				socials[i].SetHasBeenRgisteredOnServer(SetToThis: true);
			}
		}
	}

	public Social_ID_Pair ForceGetThisSocialPair_DONOTCALL(SocialType socialtype)
	{
		Social_ID_Pair result = new Social_ID_Pair();
		bool flag = false;
		for (int i = 0; i < socials.Count; i++)
		{
			if (!flag && socials[i].socialsignintype == socialtype)
			{
				flag = true;
				return socials[i];
			}
		}
		if (!flag)
		{
		}
		return result;
	}

	public void GetUnloggedSubaccount(ref SocialType socialtype, ref string UID)
	{
		bool flag = false;
		socialtype = SocialType.None;
		for (int i = 0; i < socials.Count; i++)
		{
			if (!flag && (socials[i].socialsignintype != SocialType.Vikings_UID || HasPixonaID) && socials[i].socialsignintype != SocialType.Pixona && socials[i].socialsignintype != SocialType.FriendCode && !socials[i].GetHasBeenRgisteredOnServer())
			{
				flag = true;
				UID = socials[i].Social_UID;
				socialtype = socials[i].socialsignintype;
			}
		}
	}

	public void RegisterSubAccountWithServer(SocialType socialtype)
	{
		for (int i = 0; i < socials.Count; i++)
		{
			if (socials[i].socialsignintype == socialtype && !socials[i].GetHasBeenRgisteredOnServer())
			{
				socials[i].SetHasBeenRgisteredOnServer(SetToThis: true);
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

	public bool ReplaceThisUID(SocialType socialtype, string UID)
	{
		bool result = false;
		bool flag = false;
		for (int i = 0; i < socials.Count; i++)
		{
			if (socials[i].socialsignintype == socialtype && socials[i].Social_UID != UID)
			{
				result = true;
				if (socialtype == SocialType.Vikings_UID)
				{
					flag = true;
				}
				socials[i].Social_UID = UID;
			}
		}
		if (flag)
		{
			RemoveFriendCode();
		}
		return result;
	}

	public bool DoesPlayerHavePixonaID()
	{
		return HasPixonaID;
	}

	private void RemoveFriendCode()
	{
		for (int num = socials.Count - 1; num > -1; num--)
		{
			if (socials[num].socialsignintype == SocialType.FriendCode)
			{
				socials.RemoveAt(num);
			}
		}
	}

	public void ForceOverwriteSocial(SocialType socialtype, string UID, string AccessToken)
	{
		bool flag = false;
		for (int i = 0; i < socials.Count; i++)
		{
			if (socials[i].socialsignintype == socialtype && socials[i].Social_UID != UID)
			{
				socials[i].Social_UID = UID;
				socials[i].AccessToken = AccessToken;
			}
		}
		if (flag && socialtype == SocialType.Vikings_UID)
		{
			RemoveFriendCode();
		}
	}

	public void SignInWithNewOrExistingID(string UserDisplayName, SocialType socialtype, string UID)
	{
		bool WasResignInWithExistingAccount = false;
		bool WasDuplicateID = false;
		CheckForDuplicates(out WasResignInWithExistingAccount, out WasDuplicateID, socialtype, UID);
		if (WasDuplicateID && !WasResignInWithExistingAccount)
		{
			if (socialtype == GetSprineCenterSocialTypeForThisPlatform())
			{
				HasLocalSpringCenter = true;
			}
			return;
		}
		if (WasDuplicateID)
		{
			AddNameToSocialPair(socialtype, UserDisplayName);
			if (socialtype == GetSprineCenterSocialTypeForThisPlatform())
			{
				HasLocalSpringCenter = true;
			}
			return;
		}
		Social_ID_Pair social_ID_Pair = new Social_ID_Pair();
		social_ID_Pair.Social_UID = UID;
		social_ID_Pair.socialsignintype = socialtype;
		if (socialtype == SocialType.Pixona)
		{
			if (string.IsNullOrEmpty(UserDisplayName))
			{
				CurrentDisplayName = UserDisplayName;
				DisplayNameHasBeenSet = true;
			}
			HasPixonaID = true;
		}
		if (HasPixonaID && string.IsNullOrEmpty(UserCode))
		{
			NeedsToGetFriendCode = true;
		}
		if (socialtype != SocialType.Pixona && socialtype != SocialType.FriendCode)
		{
			NeedsToRegisterWithServer = true;
		}
		if (!string.IsNullOrEmpty(UserDisplayName))
		{
			if (!string.IsNullOrEmpty(CurrentDisplayName) || CurrentDisplayName == DefaultSignInName)
			{
				CurrentDisplayName = UserDisplayName;
				DisplayNameHasBeenSet = true;
			}
			AddNameToSocialPair(socialtype, UserDisplayName);
			social_ID_Pair.DisplayName = UserDisplayName;
			CheckThisSocialForGPGS_GC(socialtype);
		}
		if (social_ID_Pair.socialsignintype == GetSprineCenterSocialTypeForThisPlatform())
		{
			HasLocalSpringCenter = true;
		}
		socials.Add(social_ID_Pair);
	}

	private void AddNameToSocialPair(SocialType scialtype, string DisplayName)
	{
		for (int i = 0; i < socials.Count; i++)
		{
			if (socials[i].socialsignintype == scialtype && socials[i].DisplayName != DisplayName)
			{
				socials[i].DisplayName = DisplayName;
			}
		}
	}

	private void CheckForDuplicates(out bool WasResignInWithExistingAccount, out bool WasDuplicateID, SocialType socialtype, string UID)
	{
		WasDuplicateID = false;
		WasResignInWithExistingAccount = false;
		bool HasThisID;
		string thisUID = GetThisUID(socialtype, out HasThisID);
		if (HasThisID)
		{
			WasDuplicateID = true;
			if (thisUID == UID)
			{
				WasResignInWithExistingAccount = true;
			}
		}
		else
		{
			WasDuplicateID = false;
		}
	}

	public void SaveSocialData(Writer writer)
	{
		HasPixonaID = false;
		writer.WriteBool("s", DisplayNameHasBeenSet);
		writer.WriteInt("s", socials.Count);
		for (int i = 0; i < socials.Count; i++)
		{
			socials[i].SaveThisSocial(writer);
			if (socials[i].socialsignintype == SocialType.Pixona)
			{
				HasPixonaID = true;
			}
		}
		writer.WriteString("s", CurrentDisplayName);
		writer.WriteString("s", AccessToken);
		Social_ID_Pair bestSocialID = GetBestSocialID();
		if (!bestSocialID.GetHasBeenRgisteredOnServer() && (bestSocialID.socialsignintype != SocialType.Vikings_UID || HasPixonaID) && bestSocialID.socialsignintype != SocialType.FriendCode && bestSocialID.socialsignintype != SocialType.Pixona)
		{
			NeedsToRegisterWithServer = true;
		}
	}

	public void LoadUSocialData(Reader reader, int VersionNumber_ForLoad)
	{
		LoadV1Data(reader);
		if (VersionNumber_ForLoad > 1)
		{
			LoadV2Data(reader);
		}
	}

	private void LoadV1Data(Reader reader)
	{
		HasPixonaID = false;
		HasFaceBook = false;
		reader.ReadBool("s", ref DisplayNameHasBeenSet);
		int _out = 0;
		reader.ReadInt("s", ref _out);
		socials = new List<Social_ID_Pair>();
		for (int i = 0; i < _out; i++)
		{
			Social_ID_Pair social_ID_Pair = new Social_ID_Pair();
			social_ID_Pair.LoadThisSocial(reader);
			socials.Add(social_ID_Pair);
			if (social_ID_Pair.socialsignintype == SocialType.Pixona)
			{
				HasPixonaID = true;
				social_ID_Pair.SetHasBeenRgisteredOnServer(SetToThis: true);
			}
			if (social_ID_Pair.socialsignintype == SocialType.Facebook)
			{
				HasFaceBook = true;
			}
		}
		reader.ReadString("s", ref CurrentDisplayName);
		if (CurrentDisplayName != DefaultSignInName)
		{
			DisplayNameHasBeenSet = true;
		}
	}

	private void LoadV2Data(Reader reader)
	{
		reader.ReadString("s", ref AccessToken);
	}

	public void MigrateSocialDataToSocialManager(ref SocialManagerMain socialmanager)
	{
		for (int i = 0; i < socials.Count; i++)
		{
			Social_ID_Pair social_ID_Pair = socials[i];
			socialmanager.GetUser().socialpaircontainer.AddSocialType(social_ID_Pair.socialsignintype, social_ID_Pair.DisplayName, social_ID_Pair.Social_UID, social_ID_Pair.AccessToken, UpdateUIDIfConflicted: true, socialmanager.GetUser().Partylists, GotFromServer: true);
		}
	}

	public void SaveV35(Writer writer)
	{
		for (int i = 0; i < socials.Count; i++)
		{
			socials[i].SaveV35(writer);
		}
	}

	private void CheckThisSocialForGPGS_GC(SocialType socialtype)
	{
		if (socialtype == SocialType.GooglePlayServices)
		{
			HasThisPlatformGC_GPGS = true;
		}
	}

	public void LoadV35(Reader reader)
	{
		HasThisPlatformGC_GPGS = false;
		for (int i = 0; i < socials.Count; i++)
		{
			socials[i].LoadV35(reader);
			CheckThisSocialForGPGS_GC(socials[i].socialsignintype);
		}
		if (HasPixonaID && string.IsNullOrEmpty(UserCode))
		{
			NeedsToGetFriendCode = true;
		}
	}

	public void SaveV36(Writer writer)
	{
		writer.WriteString("s", UserCode);
		for (int i = 0; i < socials.Count; i++)
		{
			socials[i].SaveV36(writer);
		}
	}

	public void LoadV36(Reader reader)
	{
		reader.ReadString("s", ref UserCode);
		for (int i = 0; i < socials.Count; i++)
		{
			socials[i].LoadV36(reader);
		}
	}

	public void LoadV37(Reader reader)
	{
		reader.ReadBool("s", ref NeedToRegisterNewDisplayNameWithServer);
	}

	public void SaveV37(Writer writer)
	{
		writer.WriteBool("s", NeedToRegisterNewDisplayNameWithServer);
	}
}
