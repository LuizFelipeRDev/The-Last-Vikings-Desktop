using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Spring.Comms;
using TinyNiceVikings.Game.SocialGameStatus;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.PixonaSignIn;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow.FaceBookSignin;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow.PixonaSignIn;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow;

internal class StateMachineForSignInFlow
{
	private FaceBookSingInDisplay facebooksignindisplay;

	private PixonaSignInDisplay pixonasignindisplay;

	private AddFriendsSystem addfriendssytem;

	private PixonaSignInState pixonasigninstate;

	private FacebookWaitingManager facebookwaitingmanager;

	internal static PixonaSignInState CheckIfWeNeedToInitiateFlow(Player player)
	{
		PixonaSignInState result = PixonaSignInState.None;
		player.socialData.GetThisUID(SocialType.Facebook, out var HasThisID);
		if (!HasThisID)
		{
			result = PixonaSignInState.FaceBookSignInSetUp;
		}
		else
		{
			player.socialData.GetThisUID(SocialType.Pixona, out HasThisID);
			if (!HasThisID)
			{
				result = PixonaSignInState.PixonaSigninSetUp;
			}
			else if (player.friendslist.friends.Count == 0)
			{
				result = PixonaSignInState.LaunchFreidnPickerSetUp;
			}
		}
		return result;
	}

	public StateMachineForSignInFlow(PixonaSignInState _pixonasigninstate)
	{
		pixonasigninstate = _pixonasigninstate;
	}

	public bool UpdateStateMachineForSignInFlow(float DeltaTime, Player player, out bool StartedExit)
	{
		bool result = false;
		StartedExit = false;
		if (pixonasigninstate == PixonaSignInState.FaceBookSignInSetUp || pixonasigninstate == PixonaSignInState.FaceBookSignIn)
		{
			if (pixonasigninstate == PixonaSignInState.FaceBookSignInSetUp)
			{
				pixonasigninstate = PixonaSignInState.FaceBookSignIn;
				facebooksignindisplay = new FaceBookSingInDisplay();
			}
			if (facebooksignindisplay.UpdateFaceBookSingInDisplay(DeltaTime, player, ref StartedExit))
			{
				if (facebooksignindisplay.SignInWasSuccess)
				{
					if (player.socialData.HasPixonaID && FlagSettings.UseNewSignIn)
					{
						result = true;
						player.socialData.CheckHasAccountToRegisterWithServer();
					}
					else
					{
						pixonasigninstate = PixonaSignInState.PixonaSigninSetUp;
					}
				}
				else
				{
					result = true;
				}
			}
		}
		if (pixonasigninstate == PixonaSignInState.PixonaSigninSetUp || pixonasigninstate == PixonaSignInState.PixonaSignin)
		{
			if (pixonasigninstate == PixonaSignInState.PixonaSigninSetUp)
			{
				pixonasigninstate = PixonaSignInState.PixonaSignin;
				pixonasignindisplay = new PixonaSignInDisplay();
			}
			if (pixonasignindisplay.UpdatePixonaSignInDisplay(DeltaTime, player))
			{
				if (pixonasignindisplay.WasError)
				{
					player.socialData.Removefacebook();
					player.SaveThisPlayer();
					result = true;
				}
				else
				{
					player.socialData.RegisterSubAccountWithServer(SocialType.Facebook);
					player.socialData.CheckHasAccountToRegisterWithServer();
					pixonasigninstate = PixonaSignInState.LaunchFreidnPickerSetUp;
				}
			}
		}
		if (pixonasigninstate == PixonaSignInState.LaunchFreidnPickerSetUp || pixonasigninstate == PixonaSignInState.LaunchFreidnPicker)
		{
			if (pixonasigninstate == PixonaSignInState.LaunchFreidnPickerSetUp)
			{
				pixonasigninstate = PixonaSignInState.LaunchFreidnPicker;
				addfriendssytem = new AddFriendsSystem(player);
			}
			if (addfriendssytem.UpdateAddFriendsSystem(player, DeltaTime))
			{
				result = true;
			}
		}
		return result;
	}

	public void DrawStateMachineForSignInFlow(SpriteBatch pointspritebatch, bool UseBlackOverlay, Vector2 Offset)
	{
		if (pixonasigninstate == PixonaSignInState.FaceBookSignIn)
		{
			facebooksignindisplay.DrawFaceBookSingInDisplay(pointspritebatch, UseBlackOverlay);
		}
		if (pixonasigninstate == PixonaSignInState.PixonaSignin)
		{
			pixonasignindisplay.DrawPixonaSignInDisplay(pointspritebatch, Offset);
		}
		if (pixonasigninstate == PixonaSignInState.LaunchFreidnPicker)
		{
			addfriendssytem.DrawAddFriendsSystem(pointspritebatch, Offset);
		}
	}
}
