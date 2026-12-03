using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Audio;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SoundOptions;

internal class VolumeButtonManager
{
	private UITextButton SFXVOL;

	private UITextButton MUSIC;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	private Vector2 OffsetForVol;

	private GameObject TextLocatort;

	private VolumeDisplayer[] soundlevels;

	private float Timer;

	public VolumeButtonManager()
	{
		Timer = 0f;
		SFXVOL = new UITextButton(Localization.GetText(1624));
		SFXVOL.vLocation = new Vector2(768f, 200f);
		MUSIC = new UITextButton(Localization.GetText(1624));
		MUSIC.vLocation = new Vector2(768f, 450f);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
		TextLocatort = new GameObject();
		TextLocatort.SetAllColours(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
		TextLocatort.scale = 5f;
		TextLocatort.vLocation = new Vector2(0f, -60f);
		soundlevels = new VolumeDisplayer[2];
		soundlevels[0] = new VolumeDisplayer();
		soundlevels[1] = new VolumeDisplayer();
		OffsetForVol = new Vector2(0f, 80f);
		Offset = new Vector2(0f, lerper.Value);
	}

	public void LerpOff()
	{
		lerper.SetLerp(SetStartingSize: true, 0f, -1024f, 2f);
	}

	public void LerpIn()
	{
		lerper.SetLerp(SetStartingSize: false, -1024f, 0f, 2f);
	}

	public void UpdateVolumeButtonManager(float DeltaTime, Player player)
	{
		if (Timer < 0.4f)
		{
			Timer += DeltaTime;
			return;
		}
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(0f, lerper.Value);
		bool flag = false;
		bool flag2 = false;
		if (lerper.Value == 0f)
		{
			flag = SFXVOL.IsClicked(player.player.touchinput, Vector2.Zero);
			flag2 = MUSIC.IsClicked(player.player.touchinput, Vector2.Zero);
		}
		if (!(flag || flag2))
		{
			return;
		}
		player.player.touchinput.MultiTouchTapArray[0] = new Vector2(-10000f, -100000f);
		if (flag2)
		{
			MusicManager.MusicVol += 0.2f;
			if (MusicManager.MusicVol > 1f)
			{
				MusicManager.MusicVol = 0f;
			}
			MediaPlayer.Volume = MusicManager.MusicVol;
		}
		else
		{
			SoundEffectsManager.SFXVolume += 0.2f;
			if (SoundEffectsManager.SFXVolume > 1f)
			{
				SoundEffectsManager.SFXVolume = 0f;
			}
			SoundEffectsManager.PlaySpecificSound(SoundEffectType.Menu_Splash);
		}
	}

	public void DrawVolumeButtonManager(SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawJustifiedText(Localization.GetText(1625), TextLocatort.scale, SFXVOL.vLocation + Offset + TextLocatort.vLocation, TextLocatort.GetColour(), TextLocatort.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		SFXVOL.DrawButton(pointspritebatch, Offset);
		soundlevels[0].DrawVolumeDisplayer(pointspritebatch, SoundEffectsManager.SFXVolume, SFXVOL.vLocation + Offset + OffsetForVol);
		TextFunctions.DrawJustifiedText(Localization.GetText(1626), TextLocatort.scale, MUSIC.vLocation + Offset + TextLocatort.vLocation, TextLocatort.GetColour(), TextLocatort.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		MUSIC.DrawButton(pointspritebatch, Offset);
		soundlevels[1].DrawVolumeDisplayer(pointspritebatch, MusicManager.MusicVol, MUSIC.vLocation + Offset + OffsetForVol);
	}
}
