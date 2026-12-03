using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using Spring.Comms;
using TinyNiceVikings.Network;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow.PixonaSignIn;

internal class PixonaSignInDisplay
{
	private GameObject screenblack;

	private PixonaErrorHandler pixonaerrordisplay;

	private LerpHandler_Float lerper;

	private PIXONASignInFSM renderstate;

	private PixonaIcon pixonaicon;

	private PixonaWaitingTextDisplay texthandler;

	private PixonaLogInManager pixonasignin;

	private bool Exiting;

	private float SuccessTimer;

	public bool WasError;

	public PixonaSignInDisplay()
	{
		screenblack = new GameObject();
		screenblack.SetAlpha(AlphaTargetOnly: true, 0.2f, 0f, 0.8f);
		screenblack.SetAllColours(Vector3.Zero);
		screenblack.DrawRect = Game1.WHitePixelRect;
		pixonaicon = new PixonaIcon();
		pixonaicon.scale = 4f;
		pixonaicon.vLocation = new Vector2(512f, 500f);
		pixonaicon.SetAlpha(AlphaTargetOnly: false, 0.3f, 0f, 1f);
		Exiting = false;
		texthandler = new PixonaWaitingTextDisplay();
	}

	public bool UpdatePixonaSignInDisplay(float DeltaTime, Player player)
	{
		bool result = false;
		screenblack.UpdateColours(DeltaTime);
		texthandler.UpdatePixonaWaitingTextDisplay(DeltaTime);
		if (renderstate == PIXONASignInFSM.init)
		{
			renderstate = PIXONASignInFSM.Waiting;
			pixonasignin = new PixonaLogInManager(player, SocialType.Facebook);
		}
		if (renderstate == PIXONASignInFSM.Waiting && !pixonasignin.IsWaitingForID)
		{
			if (pixonasignin.errortype == ServerRequestErrorType.NoError_EverythingIsGreat)
			{
				SuccessTimer = 1f;
				pixonasignin.SetPlayer(player);
				renderstate = PIXONASignInFSM.ShowingSuccess;
				texthandler.SetSuccess();
				WasError = false;
			}
			else
			{
				WasError = true;
				pixonaerrordisplay = new PixonaErrorHandler(pixonasignin.errortype, player);
				renderstate = PIXONASignInFSM.ShowingError;
				lerper = new LerpHandler_Float();
				lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
			}
		}
		if (renderstate == PIXONASignInFSM.ShowingSuccess)
		{
			if (SuccessTimer > 0f)
			{
				SuccessTimer -= DeltaTime;
				if (SuccessTimer <= 0f || player.player.touchinput.ReleaseTapArray[0].X > 0f || player.inputmap.BackTapped)
				{
					Exiting = true;
					SuccessTimer = -1f;
					player.inputmap.ConsumBackButton();
					screenblack.SetAlpha(AlphaTargetOnly: true, 0.3f, 0f, 0f);
				}
			}
			if (Exiting && screenblack.fAlpha == 0f)
			{
				result = true;
			}
		}
		if (renderstate == PIXONASignInFSM.ShowingError)
		{
			lerper.UpdateLerpHandler(DeltaTime);
			pixonaerrordisplay.UpdatePixonaErrorHandler(DeltaTime, out var PressedBack, out var PressedOK, player, new Vector2(0f, lerper.Value));
			if ((PressedBack || PressedOK) && !Exiting)
			{
				Exiting = true;
				lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
				screenblack.SetAlpha(AlphaTargetOnly: true, 0.3f, 0f, 0f);
			}
			if (Exiting && lerper.Value < -1000f)
			{
				result = true;
			}
		}
		return result;
	}

	public void DrawPixonaSignInDisplay(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (renderstate == PIXONASignInFSM.ShowingSuccess || renderstate == PIXONASignInFSM.Waiting)
		{
			pixonaicon.Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		}
		if (renderstate == PIXONASignInFSM.ShowingError)
		{
			pixonaerrordisplay.DrawFacePixonaErrorHandler(pointspritebatch, new Vector2(0f, lerper.Value) + Offset);
		}
		else
		{
			texthandler.DrawPixonaWaitingTextDisplay(pointspritebatch, screenblack.fAlpha, Offset);
		}
	}
}
