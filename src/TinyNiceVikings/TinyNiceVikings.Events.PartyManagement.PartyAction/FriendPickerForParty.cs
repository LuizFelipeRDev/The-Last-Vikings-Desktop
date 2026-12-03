using TinyNiceVikings.Network.Social.GameFriendViewer;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;

namespace TinyNiceVikings.Events.PartyManagement.PartyAction;

internal class FriendPickerForParty
{
	private bool IsActive;

	private bool WaitingForFriendPicker;

	private GameFriendViewerManager friendlist;

	public void Activate(Player player)
	{
		IsActive = true;
		WaitingForFriendPicker = true;
		VikingFacebookHandler.OpenFriendPicker(player);
		friendlist = new GameFriendViewerManager(player, FRIENDSLISTVIEWERTYPE.SelectPeopleToSendMessageTo_ForPartySelect, -1);
	}

	public void UpdateFriendPickerForParty(float DeltaTime, Player player)
	{
		if (!IsActive)
		{
		}
	}
}
