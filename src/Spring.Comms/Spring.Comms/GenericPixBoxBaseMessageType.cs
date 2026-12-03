namespace Spring.Comms;

public enum GenericPixBoxBaseMessageType
{
	RemoteUserSentFriendnRequest,
	RemoteUserConfirmedFriendnRequest,
	RemoteUserDeletedFriendFromFriendsList,
	RemoteUserChangedDisplayName,
	RemoteUserWantsToJoinLocalUsersClan,
	RemoteUserAskedThisUserToJoingTheirClan,
	RemoteUserRespondedToClanRequest,
	RemoteUserKickedThisUserFromClan,
	RemoteUserRoleChangedInClan,
	RemoteUserSentClanInvite,
	GiftPack_GameSpecific,
	Count,
	NotGenericMessage
}
