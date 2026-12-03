using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen;

internal class MessageOnlySubScreen
{
	private ValkyrieWithTextBox VWithtextbox;

	public backButtonHandler backbuttonhandler;

	private bool IsExiting;

	private bool HasExited;

	public MessageOnlySubScreen(string TextToSay)
	{
		VWithtextbox = new ValkyrieWithTextBox(TextToSay, new Vector2(-100f, 900f), new Vector2(100f, 450f), SpeechDirection.RIGHT, new Vector2(100f, 10f), LongerText: true);
		backbuttonhandler = new backButtonHandler();
		HasExited = false;
		IsExiting = false;
	}

	public bool UpdateMessageOnlySubScreen(float DeltaTime, Vector2 LateralOffset, Player player)
	{
		bool flag = VWithtextbox.UpdateValkyrieWithTextBox(DeltaTime);
		bool flag2 = backbuttonhandler.UpdatebackButtonHandler(DeltaTime, player, LateralOffset);
		if (player.inputmap.BackTapped)
		{
			player.inputmap.ConsumBackButton();
			flag2 = true;
		}
		if (flag2 && !IsExiting)
		{
			IsExiting = true;
			VWithtextbox.FlyOff();
		}
		if (flag)
		{
			if (!HasExited)
			{
				HasExited = true;
			}
			else
			{
				flag = false;
			}
		}
		return flag;
	}

	public void DrawMessageOnlySubScreen(SpriteBatch pointspritebatch)
	{
		backbuttonhandler.DrawbackButtonHandler(pointspritebatch);
		VWithtextbox.DrawValkyrieWithTextBox(pointspritebatch, Vector2.Zero, UseOscialtorForDraw: false);
	}
}
