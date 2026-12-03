using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Speech;
using TinyNiceVikings.Game.Tutorial;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SoundOptions;

internal class VolumeValkyrie
{
	private ValkyrieWithTextBox valkyriewithtest;

	private bool Exiting;

	private float Timer;

	private bool DoNotExit;

	public VolumeValkyrie()
	{
		MenuCameraManager.SetCameraForCredits();
		valkyriewithtest = new ValkyrieWithTextBox(VolumeSettingsTextGetter.GetVolumeSettings(), new Vector2(0f, 900f), new Vector2(100f, 500f), SpeechDirection.RIGHT, new Vector2(100f, 0f));
	}

	public bool UpdateVolumeValkyrie(float DeltaTime, Player player, ref bool StartedExit)
	{
		valkyriewithtest.UpdateValkyrieWithTextBox(DeltaTime);
		if (!DoNotExit)
		{
			if (!Exiting && ((player.player.touchinput.MultiTouchTapArray[0].X > 0f && player.player.touchinput.MultiTouchTapArray[0].X < 650f) || player.inputmap.BackTapped))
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
		}
		return false;
	}

	public void ForceValkyrieToFlyOff()
	{
		valkyriewithtest.FlyOff();
		DoNotExit = true;
	}

	public void FlyBackOnScreen()
	{
		DoNotExit = false;
		valkyriewithtest.FlyIn(VolumeSettingsTextGetter.GetVolumeSettings(), SpeechDirection.RIGHT, new Vector2(0f, 900f), new Vector2(100f, 500f));
	}

	public void DrawVolumeValkyrie(SpriteBatch pointspritebatch)
	{
		valkyriewithtest.DrawValkyrieWithTextBox(pointspritebatch);
	}
}
