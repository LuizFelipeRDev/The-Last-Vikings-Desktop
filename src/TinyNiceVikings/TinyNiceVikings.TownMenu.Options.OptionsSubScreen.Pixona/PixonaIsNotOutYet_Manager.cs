using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;

internal class PixonaIsNotOutYet_Manager
{
	private ValkyrieWithTextBox valkyriewithtest;

	private bool Exiting;

	private float Timer;

	public PixonaIsNotOutYet_Manager()
	{
		MenuCameraManager.SetCameraForCredits();
		valkyriewithtest = new ValkyrieWithTextBox("PIXONA IS THE HEART OF THE PIXELVERSE, COMBINE YOUR PROGRESS FROM ALL SPRINGLOADED GAMES IN ONE EPIC PLACE! ITS GOING TO GET UNVEILED SOON.. .AND WHEN IT DOES WE WILL LET YOU KNOW!", new Vector2(100f, 900f), new Vector2(200f, 500f), SpeechDirection.RIGHT, new Vector2(100f, 0f));
	}

	public bool UpdateixonaIsNotOutYet_Manager(float DeltaTime, Player player, ref bool StartedExit)
	{
		valkyriewithtest.UpdateValkyrieWithTextBox(DeltaTime);
		if (!Exiting && (player.player.touchinput.ReleaseTapArray[0].X > 0f || player.inputmap.BackTapped))
		{
			player.inputmap.ConsumBackButton();
			StartedExit = true;
			Exiting = true;
			MenuCameraManager.SetCameraForCredits(StartShowingCredits: false);
			valkyriewithtest.FlyOff();
		}
		if (Exiting)
		{
			Timer += DeltaTime;
			if (Timer > 1f)
			{
				return true;
			}
		}
		return false;
	}

	public void DrawPixonaIsNotOutYet_Manager(SpriteBatch pointspritebatch)
	{
		valkyriewithtest.DrawValkyrieWithTextBox(pointspritebatch);
	}
}
