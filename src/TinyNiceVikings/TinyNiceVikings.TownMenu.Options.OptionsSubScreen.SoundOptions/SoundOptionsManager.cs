using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;
using TinyNiceVikings.Audio;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.LanguageSelect;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SoundOptions;

internal class SoundOptionsManager
{
	private bool Exiting;

	private VolumeValkyrie volumevalkyrie;

	private VolumeButtonManager volumebuttonmanager;

	private LanguageButton languagebutton;

	private LanguageSelectManager languageselectmanager;

	private bool IsInLanguageSubMenu;

	private float StartingSFX;

	private float StartingMusic;

	public SoundOptionsManager(Player player)
	{
		StartingSFX = SoundEffectsManager.SFXVolume;
		StartingMusic = MusicManager.MusicVol;
		Exiting = false;
		volumevalkyrie = new VolumeValkyrie();
		volumebuttonmanager = new VolumeButtonManager();
		languagebutton = new LanguageButton();
		languageselectmanager = new LanguageSelectManager(player);
	}

	public bool UpdateSoundOptionsManager(TouchInput touchinput, float DeltaTime, out bool StartedExit, Player player)
	{
		bool flag = false;
		StartedExit = false;
		volumebuttonmanager.UpdateVolumeButtonManager(DeltaTime, player);
		if (languagebutton.UpdateLanguageButton(DeltaTime, player))
		{
			IsInLanguageSubMenu = true;
			volumebuttonmanager.LerpOff();
			languagebutton.LerpOff();
			volumevalkyrie.ForceValkyrieToFlyOff();
			languageselectmanager = new LanguageSelectManager(player);
		}
		flag = volumevalkyrie.UpdateVolumeValkyrie(DeltaTime, player, ref StartedExit);
		if (IsInLanguageSubMenu)
		{
			if (languageselectmanager.UpdateLanguageSelectManager(player, DeltaTime, player.player.touchinput.ReleaseTapArray))
			{
				IsInLanguageSubMenu = false;
				volumebuttonmanager.LerpIn();
				languagebutton.LerpIn();
				volumevalkyrie.FlyBackOnScreen();
			}
		}
		else
		{
			if (StartedExit)
			{
				volumebuttonmanager.LerpOff();
				languagebutton.LerpOff();
			}
			if (!Exiting & StartedExit)
			{
				StartedExit = true;
				touchinput.ReleaseTapArray[0] = new Vector2(-10000f, -10000f);
				Exiting = true;
				if (StartingSFX != SoundEffectsManager.SFXVolume || StartingMusic != MusicManager.MusicVol)
				{
					player.SaveThisPlayer();
				}
			}
		}
		return flag;
	}

	public void DrawSoundOptionsManager(SpriteBatch pointspritebatch)
	{
		volumevalkyrie.DrawVolumeValkyrie(pointspritebatch);
		volumebuttonmanager.DrawVolumeButtonManager(pointspritebatch);
		languagebutton.DrawLanguageButton();
		if (IsInLanguageSubMenu)
		{
			languageselectmanager.DrawLanguageSelectManager(Vector2.Zero);
		}
	}
}
