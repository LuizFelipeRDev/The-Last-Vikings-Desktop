using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.SocialGameStatus;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.LaunchPixoneManaer;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.PixonaSignIn;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.PixoneDownloadApp;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;

internal class PixonaSignInManager
{
	private StateMachineForSignInFlow SignInFlow;

	private bool UsingSignInFlow;

	private PixonaSignInState nextsigninstate;

	private PixonaSignInState signinstate;

	private PixonaTryToSignInManager trytosigninmanager;

	private PixonaLaunchManager pixonalaunchmanager;

	private PixonaDownloadManager downloadmanager;

	private ScreenLerpManager lerpmanager;

	private FacebookWaitingManager facebookwaitingmanager;

	private FaceBookSignInErrorManager facebooksigninerrormanager;

	private AddFriendsSystem addfriends;

	private bool Exiting;

	private bool MustTransitToSignInFailed;

	private bool UseBlackOverlay;

	public PixonaSignInManager(Player player, bool _UseBlackOverlay)
	{
		UseBlackOverlay = _UseBlackOverlay;
		PixonaSignInState pixonaSignInState = StateMachineForSignInFlow.CheckIfWeNeedToInitiateFlow(player);
		if (pixonaSignInState == PixonaSignInState.None)
		{
			pixonaSignInState = PixonaSignInState.LaunchFreidnPickerSetUp;
		}
		UsingSignInFlow = true;
		SignInFlow = new StateMachineForSignInFlow(pixonaSignInState);
	}

	private void SignInCOnfirmed(Player player)
	{
		Game1.signincontroller.SignIn(VikingFacebookHandler.UserDisplayName, VikingFacebookHandler.Player_UID, player);
		nextsigninstate = PixonaSignInState.SignedIn_LaunchPixonaSetUp;
		lerpmanager.LerpOff();
		if (Game1.gamestate != GameState.Menu)
		{
			Exiting = true;
			nextsigninstate = signinstate;
		}
	}

	public bool UpdatePixonaSignInManager(float DeltaTime, out bool FullyExitNow, Player player, out bool BiginExit)
	{
		FullyExitNow = false;
		BiginExit = false;
		if (UsingSignInFlow)
		{
			FullyExitNow = SignInFlow.UpdateStateMachineForSignInFlow(DeltaTime, player, out BiginExit);
		}
		player.player.touchinput.EmptyTouchInput();
		if (Exiting && !lerpmanager.LerpActive)
		{
			FullyExitNow = true;
		}
		return FullyExitNow;
	}

	public void DrawPixonaSignInManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (UsingSignInFlow)
		{
			SignInFlow.DrawStateMachineForSignInFlow(pointspritebatch, UseBlackOverlay, Offset);
		}
	}
}
