namespace TinyNiceVikings.Events.PartyManagement.PartyAction;

internal class PartyActionTextGetter
{
	internal static string GetValkyrieText(PartyModifyState messagetype, bool OtherPlayerIsFriend, string OtherPlayerDisplayName, string KingDisplayName, bool PlayerHasFriends, bool PlayerHasFacebook)
	{
		string text = "Nothing To Say";
		switch (messagetype)
		{
		case PartyModifyState.SelectedEmptySlot_PlayerIsPartyLeader:
			text = "You can select friends from the list of you friends that are currently playing the last vikings.~~Just tick all the people you would like to invite.~~Add as many as you like, but once your party is full all other players will be rejected";
			break;
		case PartyModifyState.SelectedEmptySlot_PlayerIsNotPartyLeader:
			text = "You can invite people to this party, however the invites will need to be approved by the current party leader before being sent as this is not your party.~~Select your friends to invite them";
			break;
		case PartyModifyState.SelectedPlayer_LocalPlayerIsPartyLeader:
			text = "If you would like to leave this party you can give ownership to another player.~~Be aware that you score will no longer be counted towards the current event for this team, and you will not be eligable for any rewards the party might earn from this event~~Would you like to leave the party and assign a new party leader?";
			break;
		case PartyModifyState.SelectedPlayer_PlayerisNOTPatyLeader:
			text = "You can leave a party at any time, just be aware that you score will no longer contribute to the score of the currently active event for this party, and you will not be elligable for any of the event rewards that this party might earn";
			break;
		case PartyModifyState.SelectedPlayer_PlayerIsOnlyPartyMember:
			text = "You are the only member of this party, invite your friends to join your party by tapping on the invite buttons.";
			break;
		case PartyModifyState.SelectedOtherPlayer_LocalPlayerIsPartyLeader:
			text = GetSelectedLeader();
			break;
		case PartyModifyState.SelectedOtherPlayer_LocalPlayerIsNOTPartyLeader:
			text = GetOtherSelectedPlayer(OtherPlayerDisplayName);
			break;
		case PartyModifyState.SelectedOtherPlayer_PlayerIsPartyLeader_IsNotFriend:
			text = GetSelectedLeader() + AddExtraTextForAddingFreind();
			break;
		case PartyModifyState.SelectedOtherPlayer_LocalPlayerIsNOTPartyLeader_IsNotFriend:
			text = GetOtherSelectedPlayer(OtherPlayerDisplayName) + AddExtraTextForAddingFreind();
			break;
		}
		if (!PlayerHasFacebook)
		{
			text += "To add friends, you must have signed in to facebook, and have friends who are already playing the last vikings. Please help out my game  developer creators, and ask your friends to start playing the last vikings today!";
		}
		else if (!PlayerHasFriends)
		{
			text += "~If none of your friends are currently playing the last vikings then you will not be able to select them. Ask your friends to join!";
		}
		return text;
	}

	private static string GetSelectedLeader()
	{
		return "You can remove this player from the party~~In doing so their scroe will be removed from your total.~~If a player has activeley contributed to the current event, then I think it's a bit men to remove them from your party, don't you!?";
	}

	private static string GetOtherSelectedPlayer(string OtherPlayerDisplayName)
	{
		return OtherPlayerDisplayName + " is also in your party.";
	}

	private static string AddExtraTextForAddingFreind()
	{
		return "~~This player is currently not in you challengers list! if you would like to add them, you can do so by tapping the add button";
	}
}
