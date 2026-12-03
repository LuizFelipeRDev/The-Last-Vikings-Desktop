using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Spring.Comms;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.FriendCode.Wait;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.FriendCode;

internal class HasPixonaID_FriendCodeView
{
	private CodeEntry codeentry;

	private YourCode yourcode;

	private UITextButton back;

	private getPlayerButton getplayerbutton;

	private bool HasStartedExit;

	private WaitFriend waitingforfriendmanager;

	private string localplayersFirnedCode;

	public HasPixonaID_FriendCodeView(Player player)
	{
		codeentry = new CodeEntry();
		yourcode = new YourCode(player);
		back = ButtonGetter.GetBackButton();
		getplayerbutton = new getPlayerButton();
		waitingforfriendmanager = new WaitFriend();
		localplayersFirnedCode = player.socialData.GetThisUID(SocialType.FriendCode, out var _);
	}

	public bool UpdateHasPixonaID_FriendCodeView(Player player, Vector2 LateralOffset, float DeltaTime)
	{
		bool flag = false;
		if (!waitingforfriendmanager.ScreenIsActive)
		{
			bool flag2 = codeentry.UpdateCodeEntry(player, LateralOffset, DeltaTime);
			yourcode.UpdateYourCode();
			if (flag2)
			{
				getplayerbutton.PressedKey(codeentry.keylayoutholder.StringIsAtMaximum, localplayersFirnedCode, codeentry.keylayoutholder.CurrentString);
			}
			if (getplayerbutton.UpdategetPlayerButton(DeltaTime, player, LateralOffset) && codeentry.keylayoutholder.StringIsAtMaximum)
			{
				waitingforfriendmanager.StartHunting(codeentry.keylayoutholder.CurrentString, player);
			}
			if (LateralOffset.X == 0f)
			{
				flag = back.IsClicked(player.player.touchinput, LateralOffset);
				if (player.inputmap.BackTapped)
				{
					flag = true;
					player.inputmap.ConsumBackButton();
				}
			}
			if (flag)
			{
				if (!HasStartedExit)
				{
					HasStartedExit = true;
				}
				else
				{
					flag = false;
				}
			}
		}
		else
		{
			waitingforfriendmanager.UpdateWaitFriend(player, DeltaTime);
		}
		return flag;
	}

	public void DrawHasPixonaID_FriendCodeView(Vector2 LateralOffset, SpriteBatch pointspritebatch)
	{
		if (waitingforfriendmanager.Offset.X > -1024f)
		{
			codeentry.DrawCodeEntry(LateralOffset + waitingforfriendmanager.Offset, pointspritebatch);
			yourcode.DrawYourCode(pointspritebatch, LateralOffset + waitingforfriendmanager.Offset);
			back.DrawButton(pointspritebatch, LateralOffset + waitingforfriendmanager.Offset);
			getplayerbutton.DrawgetPlayerButton(pointspritebatch, LateralOffset + waitingforfriendmanager.Offset);
		}
		if (waitingforfriendmanager.ScreenIsActive)
		{
			waitingforfriendmanager.DrawWaitFriend(pointspritebatch);
		}
	}
}
