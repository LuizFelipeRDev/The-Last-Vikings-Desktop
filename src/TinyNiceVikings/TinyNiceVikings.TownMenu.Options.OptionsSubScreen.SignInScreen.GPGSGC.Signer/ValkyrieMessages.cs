using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.GPGSGC.Signer;

internal class ValkyrieMessages
{
	private ValkyrieWithTextBox valkyriewithtest;

	private float Timer;

	private DoingSystemSPecificSignin signingstat;

	public ValkyrieMessages()
	{
		signingstat = DoingSystemSPecificSignin.BaseSignIn;
		valkyriewithtest = new ValkyrieWithTextBox("PLEASE WAIT", new Vector2(-100f, 900f), new Vector2(100f, 450f), SpeechDirection.RIGHT, new Vector2(100f, 10f), LongerText: true);
	}

	public void Exit()
	{
		valkyriewithtest.FlyOff();
	}

	public void UpdateValkyrieMessages(float DeltaTime, Player player, DoingSystemSPecificSignin signininstate, ErrorForThisScreen errortype)
	{
		if (signingstat != signininstate)
		{
			signingstat = signininstate;
			if (signingstat == DoingSystemSPecificSignin.PixaonSignIn)
			{
				valkyriewithtest.SetNewText("SIGNING IN TO PIXONA SERVER", SpeechDirection.RIGHT);
			}
			else if (signingstat == DoingSystemSPecificSignin.IsComplete)
			{
				string text = "PLAY SERVICES";
				switch (errortype)
				{
				case ErrorForThisScreen.NoError:
					valkyriewithtest.SetNewText("YOU HAVE SIGNED IN TO " + text + "! NOW YOU CAN PLAY ONLINE, USE THE CLOUD SAVE AND A MILLION OTHER THINGS!", SpeechDirection.RIGHT);
					break;
				case ErrorForThisScreen.LocalServiceSignInfail_timeout:
					valkyriewithtest.SetNewText(GetFailString(text), SpeechDirection.RIGHT);
					break;
				case ErrorForThisScreen.PixonaFail:
					text = "PIXONA";
					valkyriewithtest.SetNewText(GetFailString(text), SpeechDirection.RIGHT);
					break;
				}
			}
		}
		valkyriewithtest.UpdateValkyrieWithTextBox(DeltaTime);
		if (Timer < 0.5f)
		{
			Timer += DeltaTime;
		}
		else if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f && player.player.touchinput.MultiTouchTapArray[0].Y < 500f)
		{
			valkyriewithtest.AutoCompletText();
		}
	}

	public void DrawValkyrieMessages(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		valkyriewithtest.DrawValkyrieWithTextBox(pointspritebatch, Offset, UseOscialtorForDraw: false);
	}

	private static string GetFailString(string Service)
	{
		return "SIGN IN TO " + Service + " FAILED! WHEN FAILING IN OUR LIVES, DO YOU SEE IT IS A SET BACK OR A LEARNING OPPORTUNITY? I LIKE TO THINK EVERYTHING IS AN OPPORTUNITY. I AM ALSO TRAINING AS A MOTIVATIONAL SPEAKER, HOW AM I DOING!?";
	}
}
