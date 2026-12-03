using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.PixonaSignIn;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow.FaceBookSignin;

internal class FaceBookSingInDisplay
{
	private FacebookWaitingManager facebookwaitingmanager;

	private FaceBookSignInErrorManager facebookerrormanager;

	private GameObject screenblack;

	private FBSignInState signinstate;

	public bool SignInWasSuccess;

	private LerpHandler_Float lerper;

	private GameObject TextObject;

	private string DisplayName;

	private float SuccessTimer;

	private bool Exiting;

	public FaceBookSingInDisplay()
	{
		signinstate = FBSignInState.FadingIn;
		Exiting = false;
		screenblack = new GameObject();
		screenblack.SetAlpha(AlphaTargetOnly: true, 0.2f, 0f, 0.8f);
		screenblack.SetAllColours(Vector3.Zero);
		screenblack.DrawRect = Game1.WHitePixelRect;
		TextObject = new GameObject();
		TextObject.vLocation = new Vector2(512f, 200f);
	}

	public bool UpdateFaceBookSingInDisplay(float DeltaTime, Player player, ref bool StartedExit)
	{
		bool result = false;
		screenblack.UpdateColours(DeltaTime);
		if (signinstate == FBSignInState.FadingIn && screenblack.fAlpha == screenblack.fTargetAlpha)
		{
			signinstate = FBSignInState.WaitingFOrFaceBook;
			facebookwaitingmanager = new FacebookWaitingManager(player);
		}
		if (signinstate == FBSignInState.WaitingFOrFaceBook)
		{
			facebookwaitingmanager.UpdateFacebookWaitingManager(DeltaTime, out var SignInFailed, out var SignInWasVictory, out var SignInConflict, player);
			if (SignInFailed || SignInWasVictory || SignInConflict)
			{
				DisplayName = player.socialData.GetMainDisplayName();
				if (SignInFailed || SignInConflict)
				{
					facebookerrormanager = new FaceBookSignInErrorManager(SignInConflict, player);
					signinstate = FBSignInState.ErrorMessageDisaplay;
					lerper = new LerpHandler_Float();
					lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
					SignInWasSuccess = false;
				}
				else
				{
					DisplayName = player.socialData.GetMainDisplayName();
					signinstate = FBSignInState.WaitingToExitAfterSuccess;
					DisplayName = "SUCCESS, " + DisplayName + " Signed In";
					SuccessTimer = 1f;
					SignInWasSuccess = true;
				}
			}
		}
		if (signinstate == FBSignInState.WaitingToExitAfterSuccess)
		{
			if (SuccessTimer > 0f)
			{
				SuccessTimer -= DeltaTime;
				if (SuccessTimer <= 0f || player.player.touchinput.ReleaseTapArray[0].X > 0f || player.inputmap.BackTapped)
				{
					Exiting = true;
					SuccessTimer = -1f;
					player.inputmap.ConsumBackButton();
					TextObject.SetAlpha(AlphaTargetOnly: false, 0.3f, 1f, 0f);
					screenblack.SetAlpha(AlphaTargetOnly: true, 0.3f, 0f, 0f);
				}
			}
			TextObject.UpdateColours(DeltaTime);
			if (TextObject.fAlpha == 0f)
			{
				result = true;
			}
		}
		if (signinstate == FBSignInState.ErrorMessageDisaplay)
		{
			lerper.UpdateLerpHandler(DeltaTime);
			facebookerrormanager.UpdateFaceBookSignInErrorManager(DeltaTime, out var PressedBack, out var PressedOK, player, new Vector2(0f, lerper.Value));
			if ((PressedBack || PressedOK) && !Exiting)
			{
				StartedExit = true;
				Exiting = true;
				screenblack.SetAlpha(AlphaTargetOnly: true, 0.3f, 0f, 0f);
				lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
			}
			if (Exiting && lerper.Value < -1000f)
			{
				result = true;
			}
		}
		return result;
	}

	public void DrawFaceBookSingInDisplay(SpriteBatch pointspritebatch, bool UseBlackOverlay)
	{
		if (UseBlackOverlay)
		{
			screenblack.Draw(pointspritebatch, AssetContainer.SpriteSheet, Vector2.Zero, Sengine.ReferenceScreenRes);
		}
		if (signinstate == FBSignInState.ErrorMessageDisaplay)
		{
			facebookerrormanager.DrawFaceBookSignInErrorManager(pointspritebatch, new Vector2(0f, lerper.Value));
		}
		if (signinstate == FBSignInState.WaitingToExitAfterSuccess)
		{
			TextFunctions.DrawJustifiedText(DisplayName, 3f, TextObject.vLocation, Color.GreenYellow, TextObject.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		}
	}
}
