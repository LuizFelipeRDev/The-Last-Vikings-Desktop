using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.FacBk;

internal class SignInForFirstTimeManager
{
	private StateMachineForSignInFlow signinanager;

	private MessageOnlySubScreen messagescreen;

	private UITextButton SignnInButton;

	private bool IsSigningIn;

	private bool Exiting;

	public SignInForFirstTimeManager(Player player)
	{
		messagescreen = new MessageOnlySubScreen(Localization.GetText(1678));
		SignnInButton = new UITextButton(Localization.GetText(1637));
		SignnInButton.vLocation = new Vector2(874f, 675f);
		PixonaSignInState pixonasigninstate = StateMachineForSignInFlow.CheckIfWeNeedToInitiateFlow(player);
		IsSigningIn = false;
		signinanager = new StateMachineForSignInFlow(pixonasigninstate);
	}

	public bool UpdateSignInForFirstTimeManager(float DeltaTime, Player player, Vector2 LateralOffset)
	{
		bool StartedExit = false;
		bool flag = false;
		if (!IsSigningIn)
		{
			flag = messagescreen.UpdateMessageOnlySubScreen(DeltaTime, LateralOffset, player);
			if (LateralOffset.X == 0f && messagescreen.backbuttonhandler.lerper.Value == 0f && SignnInButton.IsClicked(player.player.touchinput, LateralOffset, 10f, 10f))
			{
				IsSigningIn = true;
			}
		}
		if (IsSigningIn)
		{
			flag = signinanager.UpdateStateMachineForSignInFlow(DeltaTime, player, out StartedExit);
		}
		if (flag)
		{
			if (!Exiting)
			{
				Exiting = true;
			}
			else
			{
				flag = false;
			}
		}
		return flag;
	}

	public void DrawSignInForFirstTimeManager(SpriteBatch pointspritebatch, Vector2 LateralOffset)
	{
		if (!IsSigningIn)
		{
			SignnInButton.DrawButton(pointspritebatch, new Vector2(0f, messagescreen.backbuttonhandler.lerper.Value));
			messagescreen.DrawMessageOnlySubScreen(pointspritebatch);
		}
		else
		{
			signinanager.DrawStateMachineForSignInFlow(pointspritebatch, UseBlackOverlay: false, LateralOffset);
		}
	}
}
