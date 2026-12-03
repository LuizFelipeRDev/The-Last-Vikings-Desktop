namespace Spring.Comms;

public class SocialTypes
{
	public static readonly int SOCIAL_PREPEND_LENGTH = 4;

	public static string GetPrependedSocial(SocialType socialtype)
	{
		string result = "";
		switch (socialtype)
		{
		case SocialType.Pixona:
			result = "PIX|";
			break;
		case SocialType.Facebook:
			result = "FAC|";
			break;
		case SocialType.Vikings_UID:
			result = "LVK|";
			break;
		case SocialType.PhoneNumber:
			result = "PHO|";
			break;
		case SocialType.GooglePlayServices:
			result = "GOG|";
			break;
		case SocialType.IOS_GameCentre:
			result = "IOS|";
			break;
		case SocialType.FriendCode:
			result = "FCO|";
			break;
		case SocialType.CampaignClicker_UID:
			result = "CAC|";
			break;
		case SocialType.DIF_UID:
			result = "DIF|";
			break;
		case SocialType.Pix_FriendCode:
			result = "PFC|";
			break;
		case SocialType.TDD2_UID:
			result = "TDD|";
			break;
		case SocialType.TDD1_UID:
			result = "TD1|";
			break;
		}
		return result;
	}

	public static SocialType GetSocialTypeFromID(string inUID)
	{
		SocialType result = SocialType.None;
		if (inUID.Contains("PIX|"))
		{
			result = SocialType.Pixona;
		}
		else if (inUID.Contains("FAC|"))
		{
			result = SocialType.Facebook;
		}
		else if (inUID.Contains("LVK|"))
		{
			result = SocialType.Vikings_UID;
		}
		else if (inUID.Contains("PHO|"))
		{
			result = SocialType.PhoneNumber;
		}
		else if (inUID.Contains("GOG|"))
		{
			result = SocialType.GooglePlayServices;
		}
		else if (inUID.Contains("IOS|"))
		{
			result = SocialType.IOS_GameCentre;
		}
		else if (inUID.Contains("FCO|"))
		{
			result = SocialType.FriendCode;
		}
		else if (inUID.Contains("CAC|"))
		{
			result = SocialType.CampaignClicker_UID;
		}
		else if (inUID.Contains("DIF|"))
		{
			result = SocialType.DIF_UID;
		}
		else if (inUID.Contains("TDD|"))
		{
			result = SocialType.TDD2_UID;
		}
		else if (inUID.Contains("PFC|"))
		{
			result = SocialType.Pix_FriendCode;
		}
		else if (inUID.Contains("TD1|"))
		{
			result = SocialType.TDD1_UID;
		}
		else if (inUID.Contains("|"))
		{
			result = SocialType.Game;
		}
		return result;
	}

	public static string PrependReturn(SocialType outSocialType, string inID)
	{
		string prependedSocial = GetPrependedSocial(outSocialType);
		string text = inID;
		if (text == "" || text == null)
		{
			return "";
		}
		if (inID.IndexOf(prependedSocial) != 0)
		{
			text = prependedSocial + inID;
		}
		return text;
	}

	public static string StripPrepend(string inID)
	{
		if (inID == null)
		{
			return "";
		}
		string text = inID;
		if (inID.Contains("|"))
		{
			text = text.Remove(0, 4);
		}
		return text;
	}

	public static string GetNonPrependedSocialUID(SocialType socialtype, string prependedSocialUID)
	{
		string prependedSocial = GetPrependedSocial(socialtype);
		if (prependedSocialUID.StartsWith(prependedSocial))
		{
			return prependedSocialUID.Substring(prependedSocial.Length);
		}
		return prependedSocialUID;
	}
}
