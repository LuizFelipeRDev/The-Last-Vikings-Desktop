using System;
using System.Collections.Generic;
using Spring.Comms;
using SpringSocial.Facebook;
using SpringSocial.SocialPlatforms;

namespace SpringSocial;

/// <summary>
/// Desktop social manager. The original class wires Facebook / Play Games /
/// Game Center. On desktop there is no platform sign-in, so the profile stays
/// local and all network-backed social features are inert.
/// </summary>
public class SocialManagerMain
{
	public static Random rnd = new Random();

	internal static int VersionNumber = 10;

	public SocialSignInStateAndeErrors signinstate;

	public static bool NeedsToGetFriendCode;

	public static bool RetrieveNameOnStartup;

	public static bool WaitingToGetFriendsListOnLogin;

	public SocialPlatformManager socialplatformmanager;

	public SocialSignIn signins;

	internal static SocialType ThisGameSocial = SocialType.None;

	public static bool BlockSaveGameDuringAccountConflict = false;

	internal static bool UsingPixBox;

	private UserData User;

	public SocialManagerMain(bool DontForgetToCallInitialize, SocialType inGameSocial, bool UsePixBox, string PlatformSpecificCloudSaveFileName)
	{
		UsingPixBox = UsePixBox;
		NeedsToGetFriendCode = true;
		RetrieveNameOnStartup = true;
		WaitingToGetFriendsListOnLogin = false;
		signinstate = SocialSignInStateAndeErrors.None;
		User = new UserData();
		signins = new SocialSignIn();
		socialplatformmanager = new SocialPlatformManager();
		ThisGameSocial = inGameSocial;
	}

	public static void OnCreate_Android(object _mainActivity, bool UseFacebook = true, bool UseGooglePlayGames = true)
	{
	}

	public static void OnActivityResult(int requestCode, int resultCode, object data)
	{
	}

	public static void CloudSaveImage(object bitmap)
	{
	}

	public static void InitCloudSave(string saveFileName)
	{
	}

	public void UpdateSocialManager()
	{
	}

	public bool GetIsSignedIn(SocialType social)
	{
		return false;
	}

	public UserData GetUser()
	{
		return User;
	}

	public FacebookUser GetUserInfo()
	{
		return null;
	}

	public void SignInTo(SocialType social, bool ResignIn_OrFirstTryOnly)
	{
	}

	public void SignOutOf(SocialManager_SocialType_Deprecate social)
	{
	}

	public void GetFriendsFromSocialPlatform(List<SocialType> platformsToGet, out bool WasStartedSuccesfully)
	{
		WasStartedSuccesfully = false;
	}
}
