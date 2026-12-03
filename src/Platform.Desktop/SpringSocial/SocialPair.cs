using Spring.Comms;

namespace SpringSocial;

public class SocialPair
{
	public string UID;

	private string DisplayName;

	private string AccessToken;

	private SocialType socialtype;

	public bool RegisteredWithServer;

	public SocialPair()
	{
		UID = "";
		DisplayName = "";
		AccessToken = "";
		socialtype = SocialType.None;
	}

	public SocialPair(SocialPair socialpairtodeepcopy)
	{
		UID = socialpairtodeepcopy.UID;
		socialtype = socialpairtodeepcopy.GetThisSocialtype();
		DisplayName = socialpairtodeepcopy.GetDisplayName();
	}

	public SocialPair(SocialType _socialtype, string _UID, string _DisplayName, string _AccessToken)
	{
		RegisteredWithServer = false;
		socialtype = _socialtype;
		UID = _UID;
		DisplayName = _DisplayName;
		AccessToken = _AccessToken;
	}

	public static SocialType GetSocialManager_SocialType_DeprecateToSocialType(SocialManager_SocialType_Deprecate social)
	{
		return social switch
		{
			SocialManager_SocialType_Deprecate.CampaignClicker_UID => SocialType.CampaignClicker_UID,
			SocialManager_SocialType_Deprecate.DIF_UID => SocialType.DIF_UID,
			SocialManager_SocialType_Deprecate.EmailAddress => SocialType.EmailAddress,
			SocialManager_SocialType_Deprecate.Facebook => SocialType.Facebook,
			SocialManager_SocialType_Deprecate.FriendCode => SocialType.FriendCode,
			SocialManager_SocialType_Deprecate.Game => SocialType.Game,
			SocialManager_SocialType_Deprecate.GooglePlayServices => SocialType.GooglePlayServices,
			SocialManager_SocialType_Deprecate.IOS_GameCentre => SocialType.IOS_GameCentre,
			SocialManager_SocialType_Deprecate.None => SocialType.None,
			SocialManager_SocialType_Deprecate.PhoneNumber => SocialType.PhoneNumber,
			SocialManager_SocialType_Deprecate.Pixona => SocialType.Pixona,
			SocialManager_SocialType_Deprecate.Steam => SocialType.Steam,
			SocialManager_SocialType_Deprecate.Vikings_UID => SocialType.Vikings_UID,
			_ => SocialType.None,
		};
	}

	public void SetAccessTokenForTheFirstTime(string aToken)
	{
		AccessToken = aToken;
	}

	public string GetAccessToken()
	{
		return AccessToken;
	}

	public SocialType GetThisSocialtype()
	{
		return socialtype;
	}

	public string GetDisplayName()
	{
		return DisplayName;
	}

	public void SetDisplayName(string NewName)
	{
		DisplayName = NewName;
	}
}
