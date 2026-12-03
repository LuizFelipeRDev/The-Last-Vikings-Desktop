using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.FacBk;

internal class HasFaceBookManager
{
	private MessageOnlySubScreen messagescreen;

	private UITextButton ViewFriends;

	private UITextButton ShareButton;

	private StateMachineForSignInFlow signinanager;

	private bool FriendPickerActive;

	private bool SharActive;

	public HasFaceBookManager()
	{
		string text = Localization.GetText(1681);
		messagescreen = new MessageOnlySubScreen(text);
		ViewFriends = new UITextButton(Localization.GetText(1682), 0.66666f);
		ViewFriends.vLocation = new Vector2(874f, 675f);
		ShareButton = new UITextButton("POST TO WALL", 0.66666f);
		ShareButton.vLocation = new Vector2(512f, 675f);
		FriendPickerActive = false;
		SharActive = false;
	}

	public bool UpdateHasFaceBookManager(float DeltaTime, Vector2 LateralOffset, Player player)
	{
		bool result = false;
		if (!FriendPickerActive)
		{
			result = messagescreen.UpdateMessageOnlySubScreen(DeltaTime, LateralOffset, player);
			if (LateralOffset.X == 0f && messagescreen.backbuttonhandler.lerper.Value == 0f)
			{
				if (ViewFriends.IsClicked(player.player.touchinput, LateralOffset, 10f, 10f))
				{
					signinanager = new StateMachineForSignInFlow(PixonaSignInState.LaunchFreidnPickerSetUp);
					FriendPickerActive = true;
				}
				if (ShareButton.IsClicked(player.player.touchinput, LateralOffset, 10f, 10f) && !FlagSettings.BlockPostToWall)
				{
				}
			}
		}
		if (FriendPickerActive)
		{
			bool StartedExit = false;
			if (signinanager.UpdateStateMachineForSignInFlow(DeltaTime, player, out StartedExit))
			{
				FriendPickerActive = false;
			}
		}
		return result;
	}

	public void DrawHasFaceBookManager(SpriteBatch pointspritebatch, Vector2 LateralOffset)
	{
		if (!FriendPickerActive)
		{
			messagescreen.DrawMessageOnlySubScreen(pointspritebatch);
			ViewFriends.DrawButton(pointspritebatch, new Vector2(0f, messagescreen.backbuttonhandler.lerper.Value));
		}
		if (SharActive && !FlagSettings.BlockPostToWall)
		{
			ShareButton.DrawButton(pointspritebatch, new Vector2(0f, messagescreen.backbuttonhandler.lerper.Value));
		}
		if (FriendPickerActive)
		{
			signinanager.DrawStateMachineForSignInFlow(pointspritebatch, UseBlackOverlay: false, LateralOffset);
		}
	}
}
