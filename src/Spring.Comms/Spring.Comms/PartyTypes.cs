namespace Spring.Comms;

public class PartyTypes
{
	public static PartyType SocialTypeToParty(SocialType socialType)
	{
		return socialType switch
		{
			SocialType.DIF_UID => PartyType.DIF_Clan, 
			SocialType.TDD2_UID => PartyType.TDD2_Clan, 
			_ => PartyType.None, 
		};
	}

	public static PartyType GetPartyTypeFromUID(string inUID)
	{
		PartyType result = PartyType.None;
		if (inUID.Contains("PFRL|"))
		{
			result = PartyType.FriendsList;
		}
		else if (inUID.Contains("PDIF|"))
		{
			result = PartyType.DIF_Clan;
		}
		else if (inUID.Contains("PTDD|"))
		{
			result = PartyType.TDD2_Clan;
		}
		return result;
	}

	public static string PrependReturn(PartyType type, string inUID)
	{
		string prependedParty = GetPrependedParty(type);
		string text = inUID;
		if (string.IsNullOrEmpty(text))
		{
			return "";
		}
		if (inUID.IndexOf(prependedParty) != 0)
		{
			text = prependedParty + inUID;
		}
		return text;
	}

	private static string GetPrependedParty(PartyType type)
	{
		string result = string.Empty;
		switch (type)
		{
		case PartyType.FriendsList:
			result = "PFRL|";
			break;
		case PartyType.DIF_Clan:
			result = "PDIF|";
			break;
		case PartyType.TDD2_Clan:
			result = "PTDD|";
			break;
		}
		return result;
	}

	public static string StripPrepend(string inUID)
	{
		if (string.IsNullOrEmpty(inUID))
		{
			return "";
		}
		string text = inUID;
		if (inUID.Contains("|"))
		{
			text = text.Remove(0, 5);
		}
		return text;
	}
}
