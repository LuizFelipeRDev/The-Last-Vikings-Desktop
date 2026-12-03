using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Events.PartyManagement.PartyAction;

internal class PartyActionMenuButtons
{
	private UITextButton backbutton;

	private UITextButton ShareToFaceBook;

	private UITextButton ActionButton;

	private bool UseShareToFacebook;

	private bool UseAdFriendsButton;

	private bool UsefaceBookButton;

	private bool UsingKickButton;

	private bool UsingLeaveButton;

	private bool ActionButtonIsActive;

	public PartyActionMenuButtons(PartyModifyState partystate, bool PartyCountGreaterThanZero, bool HasFaceBook)
	{
		backbutton = ButtonGetter.GetBackButton();
		if (!PartyCountGreaterThanZero)
		{
			UseShareToFacebook = true;
			ShareToFaceBook = new UITextButton("SHARE");
			ShareToFaceBook.vLocation = new Vector2(874f, 675f);
		}
		if (!HasFaceBook)
		{
			UsefaceBookButton = true;
			ActionButtonIsActive = true;
			ActionButton = new UITextButton("SIGN IN");
			ActionButton.vLocation = new Vector2(874f, 675f);
		}
		else if (partystate == PartyModifyState.SelectedEmptySlot_PlayerIsNotPartyLeader || partystate == PartyModifyState.SelectedEmptySlot_PlayerIsPartyLeader)
		{
			UseAdFriendsButton = true;
			ActionButtonIsActive = true;
			ActionButton = new UITextButton("ADD TO PARTY");
			ActionButton.vLocation = new Vector2(874f, 675f);
		}
		else
		{
			switch (partystate)
			{
			case PartyModifyState.SelectedPlayer_LocalPlayerIsPartyLeader:
				UseAdFriendsButton = true;
				ActionButtonIsActive = true;
				ActionButton = new UITextButton("ADD TO PARTY");
				ActionButton.vLocation = new Vector2(874f, 675f);
				break;
			case PartyModifyState.SelectedPlayer_PlayerisNOTPatyLeader:
				UsingLeaveButton = true;
				ActionButtonIsActive = true;
				ActionButton = new UITextButton("LEAVE PARTY");
				ActionButton.vLocation = new Vector2(874f, 675f);
				break;
			case PartyModifyState.SelectedPlayer_PlayerIsOnlyPartyMember:
				if (HasFaceBook)
				{
					UseAdFriendsButton = true;
					ActionButtonIsActive = true;
					ActionButton = new UITextButton("ADD TO PARTY");
					ActionButton.vLocation = new Vector2(874f, 675f);
				}
				else
				{
					ShareToFaceBook.vLocation.Y = 675f;
				}
				UsingLeaveButton = true;
				break;
			case PartyModifyState.SelectedOtherPlayer_LocalPlayerIsPartyLeader:
				UsingKickButton = true;
				ActionButtonIsActive = true;
				ActionButton = new UITextButton("REMOVE PLAYER");
				ShareToFaceBook.vLocation = new Vector2(874f, 675f);
				break;
			case PartyModifyState.SelectedOtherPlayer_LocalPlayerIsNOTPartyLeader:
				if (UsefaceBookButton)
				{
					ShareToFaceBook.vLocation.Y = 675f;
				}
				break;
			case PartyModifyState.SelectedOtherPlayer_LocalPlayerIsNOTPartyLeader_IsNotFriend:
				if (UsefaceBookButton)
				{
					ShareToFaceBook.vLocation.Y = 675f;
				}
				break;
			}
		}
		if (ActionButton != null)
		{
			ActionButton.vLocation.X = 512f;
		}
	}

	public void UpdatePartyActionMenuButtons(float DeltaTime, Player player, bool AllowTaps, out bool TransionBackFromSubScreen)
	{
		TransionBackFromSubScreen = backbutton.IsClicked(player.player.touchinput, Vector2.Zero);
		if (UseShareToFacebook)
		{
			ShareToFaceBook.IsClicked(player.player.touchinput, Vector2.Zero);
		}
		if (UsefaceBookButton)
		{
			ActionButton.IsClicked(player.player.touchinput, Vector2.Zero);
		}
	}

	public void DrawPartyActionMenuButtons(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		backbutton.DrawButton(pointspritebatch, Offset);
		if (UseShareToFacebook)
		{
			ShareToFaceBook.DrawButton(pointspritebatch, Offset);
		}
		if (ActionButtonIsActive)
		{
			ActionButton.DrawButton(pointspritebatch, Offset);
		}
	}
}
