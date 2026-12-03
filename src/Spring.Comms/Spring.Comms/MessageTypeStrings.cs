namespace Spring.Comms;

public class MessageTypeStrings
{
	public static string[] headingstrings;

	public static void SetUpStrings()
	{
		if (headingstrings == null)
		{
			headingstrings = new string[11];
			headingstrings[0] = "Afr";
			headingstrings[1] = "Acf";
			headingstrings[2] = "Adf";
			headingstrings[3] = "Acn";
			headingstrings[4] = "Wjc";
			headingstrings[5] = "Ajc";
			headingstrings[6] = "Rcr";
			headingstrings[7] = "Ukc";
			headingstrings[8] = "Urc";
			headingstrings[9] = "Usc";
			headingstrings[10] = "Gpk";
		}
	}

	public static string GetGenericPixBoxBaseMessageTypeToString(GenericPixBoxBaseMessageType messagetype)
	{
		SetUpStrings();
		if ((int)messagetype < headingstrings.Length)
		{
			return headingstrings[(int)messagetype];
		}
		return "NOTPARSED";
	}

	public static GenericPixBoxBaseMessageType GetStringToGenericPixBoxBaseMessageType(string TextInHeader)
	{
		SetUpStrings();
		if (TextInHeader == headingstrings[0])
		{
			return GenericPixBoxBaseMessageType.RemoteUserSentFriendnRequest;
		}
		if (TextInHeader == headingstrings[1])
		{
			return GenericPixBoxBaseMessageType.RemoteUserConfirmedFriendnRequest;
		}
		if (TextInHeader == headingstrings[2])
		{
			return GenericPixBoxBaseMessageType.RemoteUserDeletedFriendFromFriendsList;
		}
		if (TextInHeader == headingstrings[3])
		{
			return GenericPixBoxBaseMessageType.RemoteUserChangedDisplayName;
		}
		if (TextInHeader == headingstrings[10])
		{
			return GenericPixBoxBaseMessageType.GiftPack_GameSpecific;
		}
		if (TextInHeader == headingstrings[8])
		{
			return GenericPixBoxBaseMessageType.RemoteUserRoleChangedInClan;
		}
		if (TextInHeader == headingstrings[7])
		{
			return GenericPixBoxBaseMessageType.RemoteUserKickedThisUserFromClan;
		}
		if (TextInHeader == headingstrings[4])
		{
			return GenericPixBoxBaseMessageType.RemoteUserWantsToJoinLocalUsersClan;
		}
		if (TextInHeader == headingstrings[9])
		{
			return GenericPixBoxBaseMessageType.RemoteUserSentClanInvite;
		}
		return GenericPixBoxBaseMessageType.NotGenericMessage;
	}
}
