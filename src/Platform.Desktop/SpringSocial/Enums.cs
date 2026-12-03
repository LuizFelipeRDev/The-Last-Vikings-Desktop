namespace SpringSocial;

public enum SocialManager_SocialType_Deprecate
{
	Pixona,
	GooglePlayServices,
	IOS_GameCentre,
	Facebook,
	PhoneNumber,
	Steam,
	EmailAddress,
	None,
	Game,
	FriendCode,
	Vikings_UID,
	CampaignClicker_UID,
	DIF_UID,
	Count
}

public enum SocialSignInStateAndeErrors
{
	SigningIn,
	SignInSuccess,
	SigninInFailed,
	UserCancelled,
	None
}

public class DebugFlags
{
	internal static bool UseWindowsDebugUsers = true;

	internal static bool AutoAddSocials = false;

	internal static bool SendMessageToSelfOnNameChange = false;

	public static bool SkipServer = false;

	public static bool GenerateNewFontSets = false;

	public static bool UsingFBFriendslist = false;
}

public enum ServerCommunicationErrorType
{
	UnknownError,
	TimeOut,
	NotConnectedToSpringServer,
	SUCCESS,
	NoInternetConnection,
	NotFound,
	None
}
