using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using Spring.Comms;
using SpringSocial;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow.PixonaSignIn;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.GPGSGC.Signer;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.GPGSGC;

internal class SignInToGPGSStuff
{
	private float Timer;

	private bool HasID;

	private SocialType socialtypeforthisplatform;

	private bool NeedsPixona;

	private RenderingComponent rendercomponent;

	private DoingSystemSPecificSignin signinbasestate;

	private PixonaSignInDisplay pixonasignindisplay;

	private ErrorForThisScreen errortypeForThisScreen;

	private UITextButton backbutton;

	private UITextButton OKButton;

	private LerpHandler_Float Lerper;

	private bool Exiting;

	public SignInToGPGSStuff(Player player)
	{
		backbutton = ButtonGetter.GetBackButton();
		errortypeForThisScreen = ErrorForThisScreen.NoError;
		rendercomponent = new RenderingComponent();
		signinbasestate = DoingSystemSPecificSignin.BaseSignInSetUp;
		Lerper = new LerpHandler_Float();
		Lerper.SetLerp(SetStartingSize: true, 400f, 0f, 3f);
	}

	public bool UpdateSignInToGPGSButton(float DeltaTime, Player player)
	{
		bool result = false;
		if (signinbasestate == DoingSystemSPecificSignin.BaseSignInSetUp)
		{
			SpringCenterManager.Instance().SignIn();
			player.InitializeSignInToLocalGameCenter();
			socialtypeforthisplatform = SocialPair.GetSocialManager_SocialType_DeprecateToSocialType(SocialManager_SocialType_Deprecate.GooglePlayServices);
			player.socialData.GetThisUID(socialtypeforthisplatform, out HasID);
			if (player.socialData.HasPixonaID)
			{
				NeedsPixona = false;
			}
			else
			{
				NeedsPixona = true;
			}
			signinbasestate = DoingSystemSPecificSignin.BaseSignIn;
		}
		if (signinbasestate == DoingSystemSPecificSignin.BaseSignIn)
		{
			Timer += DeltaTime;
			if (SpringCenterManager.Instance().IsSignedIn())
			{
				bool flag = false;
				if (!HasID)
				{
					player.socialData.SignInWithNewOrExistingID(SpringCenterManager.Instance().GetPlayerName(), socialtypeforthisplatform, SpringCenterManager.Instance().GetPlayerID());
					flag = true;
				}
				else
				{
					flag = true;
				}
				if (flag && NeedsPixona)
				{
					signinbasestate = DoingSystemSPecificSignin.PixaonSignInSetUp;
				}
			}
			else if (Timer > 6f)
			{
				signinbasestate = DoingSystemSPecificSignin.IsCompleteSetUp;
				errortypeForThisScreen = ErrorForThisScreen.LocalServiceSignInfail_timeout;
			}
		}
		if (signinbasestate == DoingSystemSPecificSignin.PixaonSignInSetUp)
		{
			signinbasestate = DoingSystemSPecificSignin.PixaonSignIn;
			pixonasignindisplay = new PixonaSignInDisplay();
		}
		if (signinbasestate == DoingSystemSPecificSignin.PixaonSignIn && pixonasignindisplay.UpdatePixonaSignInDisplay(DeltaTime, player))
		{
			if (pixonasignindisplay.WasError)
			{
				errortypeForThisScreen = ErrorForThisScreen.LocalServiceSignInfail_timeout;
				player.socialData.RemoveThisPlatformSpringcentre();
				player.SaveThisPlayer();
				signinbasestate = DoingSystemSPecificSignin.IsCompleteSetUp;
			}
			else
			{
				errortypeForThisScreen = ErrorForThisScreen.LocalServiceSignInfail_timeout;
			}
		}
		if (signinbasestate == DoingSystemSPecificSignin.IsCompleteSetUp)
		{
			signinbasestate = DoingSystemSPecificSignin.IsComplete;
		}
		bool flag2 = false;
		if (signinbasestate == DoingSystemSPecificSignin.IsComplete)
		{
			Lerper.UpdateLerpHandler(DeltaTime);
			if (Lerper.Value == 0f)
			{
				flag2 = backbutton.IsClicked(player.player.touchinput, Vector2.Zero, 10f, 10f);
			}
		}
		if (flag2 && !Exiting)
		{
			rendercomponent.Exit();
			Exiting = true;
			Lerper.SetLerp(SetStartingSize: false, 0f, 300f, 3f);
		}
		if (Exiting && Lerper.Value > 300f)
		{
			result = true;
		}
		rendercomponent.UpdateRenderingComponent(signinbasestate, player, DeltaTime, errortypeForThisScreen);
		return result;
	}

	public void DrawSignInToGPGSStuff(SpriteBatch pointspritebatch, Vector2 LateralOffset)
	{
		rendercomponent.DrawRenderingComponent(LateralOffset, pointspritebatch);
		backbutton.DrawButton(pointspritebatch, LateralOffset + new Vector2(0f, Lerper.Value));
	}
}
