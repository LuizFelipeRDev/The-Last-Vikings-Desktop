using System.Collections.Generic;
using OldSocial.Facebook;
using Spring.Comms;
using SpringSocial;
using SpringSocial.Facebook;
using TinyNiceVikings.MessageDisplaySystem;
using TinyNiceVikings.Network.Messages.MessageTypes;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;

internal class VikingFacebookHandler
{
	public RequestMode request = RequestMode.NONE;

	internal static FaceBookStatus facebookstatus = FaceBookStatus.None;

	internal static bool fuk = false;

	internal static string UserDisplayName;

	internal static string Player_UID;

	internal static string FaceBookAccessToken;

	internal static bool WaitingForFaceBooFreidnPicker;

	internal static List<SpringSocial.Facebook.FacebookUser> selectedfriends;

	internal static List<SpringSocial.Facebook.FacebookUser> SelectedFacebookFriends;

	internal static OldSocial.Facebook.FRIEND_PICKER_EXIT_CODE exitcode;

	internal static float BlockCrashTimer = 0f;

	internal static void TryToSignInToFaceBook(Player player)
	{
		player.socialmanager.SignInTo(SocialType.Facebook, ResignIn_OrFirstTryOnly: true);
		facebookstatus = FaceBookStatus.WaitingForSginInResponse;
	}

	internal static void CancelOrFailSignInToFaceBook()
	{
		facebookstatus = FaceBookStatus.CancelledOrFailedToSignIn;
	}

	internal static void SignInSuccessGetDeatils()
	{
	}

	internal static void AfterSignInGetDertails(Player player)
	{
		if (player.socialmanager.GetUserInfo() != null)
		{
			bool HasThisID;
			string thisUID = player.socialData.GetThisUID(SocialType.Facebook, out HasThisID);
			if (player.socialmanager.GetUserInfo().id == thisUID || !HasThisID)
			{
				SignInComplete(GetBestFacebookName(player.socialmanager.GetUserInfo()), player.socialmanager.GetUserInfo().id, player.socialmanager.GetUserInfo().accessToken);
				return;
			}
			player.socialmanager.SignOutOf(SocialManager_SocialType_Deprecate.Facebook);
			bool HasName;
			LOCALMESSAGE_SocialSignInError messageToAdd = new LOCALMESSAGE_SocialSignInError(player.socialData.getSPecificDisplayName(SocialType.Facebook, out HasName), player.socialmanager.GetUserInfo().name, isLoggedin: true);
			PendingMessages.AddNewmessage(messageToAdd, player);
		}
		else
		{
			FailedToGetPlayerInfo();
		}
	}

	internal static void OnRetrieveListOfUsers(List<SpringSocial.Facebook.FacebookUser> userList, OldSocial.Facebook.FRIEND_PICKER_EXIT_CODE _exitCode)
	{
		exitcode = _exitCode;
		WaitingForFaceBooFreidnPicker = false;
		if (_exitCode == OldSocial.Facebook.FRIEND_PICKER_EXIT_CODE.ERROR || _exitCode == OldSocial.Facebook.FRIEND_PICKER_EXIT_CODE.CANCELLED)
		{
			OnCanceledFriendPicker();
		}
		else
		{
			SelectedFacebookFriends = userList;
		}
	}

	internal static void OpenFriendPicker(Player player)
	{
		if (!(BlockCrashTimer <= 0f))
		{
			return;
		}
		BlockCrashTimer = 4f;
		if (WaitingForFaceBooFreidnPicker)
		{
			return;
		}
		if (SelectedFacebookFriends == null)
		{
			SelectedFacebookFriends = new List<SpringSocial.Facebook.FacebookUser>();
		}
		exitcode = OldSocial.Facebook.FRIEND_PICKER_EXIT_CODE.NONE;
		WaitingForFaceBooFreidnPicker = true;
		if (player.socialmanager.GetUserInfo() != null)
		{
			bool HasThisID;
			string thisUID = player.socialData.GetThisUID(SocialType.Facebook, out HasThisID);
			if (player.socialmanager.GetUserInfo().id == thisUID || !HasThisID)
			{
				if (SelectedFacebookFriends != null)
				{
					SelectedFacebookFriends.Clear();
				}
				else
				{
					SelectedFacebookFriends = new List<SpringSocial.Facebook.FacebookUser>();
				}
				List<SocialPair> list = new List<SocialPair>();
				UserData user = player.socialmanager.GetUser();
				List<SocialType> list2 = new List<SocialType>();
				list2.Add(SocialType.Facebook);
				player.socialmanager.socialplatformmanager.GetFriendsFromSocialPlatform(list2, player.socialmanager, out var RequestStartedSUccessfully);
				if (RequestStartedSUccessfully)
				{
					list = player.socialmanager.socialplatformmanager.GetAllFreindsFromRequestedPltforms(out var _);
				}
				for (int i = 0; i < list.Count; i++)
				{
					SpringSocial.Facebook.FacebookUser facebookUser = new SpringSocial.Facebook.FacebookUser();
					facebookUser.id = list[i].UID;
					facebookUser.name = list[i].GetDisplayName();
					facebookUser.accessToken = "";
					if (facebookUser.id != null && facebookUser.id.Length > 0)
					{
						SelectedFacebookFriends.Add(facebookUser);
					}
				}
				for (int j = 0; j < SelectedFacebookFriends.Count; j++)
				{
					if (SelectedFacebookFriends[j].id.Length > 0)
					{
						_ = SelectedFacebookFriends[j].id.Length;
						if (0 == 0)
						{
							continue;
						}
					}
					SelectedFacebookFriends.Remove(SelectedFacebookFriends[j]);
				}
			}
			WaitingForFaceBooFreidnPicker = false;
		}
		else
		{
			if (SelectedFacebookFriends == null)
			{
				SelectedFacebookFriends = new List<SpringSocial.Facebook.FacebookUser>();
			}
			SelectedFacebookFriends.Clear();
		}
		WaitingForFaceBooFreidnPicker = false;
	}

	internal static string GetBestFacebookName(SpringSocial.Facebook.FacebookUser fbUserInfo)
	{
		List<string> list = new List<string>();
		bool flag = false;
		if (!string.IsNullOrEmpty(fbUserInfo.firstName))
		{
			flag = true;
			list.Add(fbUserInfo.firstName);
		}
		if (!string.IsNullOrEmpty(fbUserInfo.name))
		{
			list.Add(fbUserInfo.name);
		}
		bool flag2 = false;
		if (!string.IsNullOrEmpty(fbUserInfo.middleName))
		{
			flag2 = true;
			list.Add(fbUserInfo.middleName);
		}
		bool flag3 = false;
		if (!string.IsNullOrEmpty(fbUserInfo.lastName))
		{
			flag3 = true;
			list.Add(fbUserInfo.lastName);
		}
		if (flag && flag3)
		{
			if (flag2)
			{
				list.Add(fbUserInfo.firstName + " " + fbUserInfo.middleName + " " + fbUserInfo.lastName);
			}
			else
			{
				list.Add(fbUserInfo.firstName + " " + fbUserInfo.lastName);
			}
		}
		if (list.Count == 0)
		{
			return fbUserInfo.id;
		}
		list.Sort((string x, string y) => y.Length - x.Length);
		return list[0];
	}

	private static void OnRetrievePlayerInformation(SpringSocial.Facebook.FacebookUser fbUserInfo)
	{
		if (fbUserInfo != null)
		{
			SignInComplete(GetBestFacebookName(fbUserInfo), fbUserInfo.id, fbUserInfo.accessToken);
		}
		else
		{
			FailedToGetPlayerInfo();
		}
	}

	internal static void SignInComplete(string DisplayName, string UID, string _faceBookAccessToken)
	{
		UserDisplayName = DisplayName;
		Player_UID = UID;
		FaceBookAccessToken = _faceBookAccessToken;
		facebookstatus = FaceBookStatus.GotDetailsFromFacebook;
	}

	internal static void FailedToGetPlayerInfo()
	{
		facebookstatus = FaceBookStatus.FailedToGetDetailsFromFacebook;
	}

	private static void OnCanceledFriendPicker()
	{
		facebookstatus = FaceBookStatus.NoFriendsWereSelected_UserCancelled;
	}
}
