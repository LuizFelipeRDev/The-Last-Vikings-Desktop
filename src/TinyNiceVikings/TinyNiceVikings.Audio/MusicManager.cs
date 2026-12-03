using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;

namespace TinyNiceVikings.Audio;

internal static class MusicManager
{
	internal static int LastRandomBattleSong = -1;

	private static int SecondLastRandomBattleSOng = -1;

	internal static int LastMenuTrack = -1;

	internal static float MusicVol = 1f;

	internal static SongTitle CurrentlyPlayingSong;

	private static SongTitle SongToPlayNextAfterFade;

	private static Song song;

	private static float fadetime;

	private static bool FadeOut = false;

	private static float OriginalVolume;

	internal static bool PlayingCaptureGameMusic;

	internal static bool CustomSoundtrack = false;

	private static int SpecialEventSongCounter;

	private static bool isWaitingToPlayNextSongForAndroidBugOnly = false;

	private static int playFrameDelayForAndroidBugOnly;

	private static bool PlaySongUponResuming;

	internal static bool resumedInterruptedCustomMusic = false;

	private static int checkCounter;

	internal static bool IsCustomSoundtrackPlaying { get; private set; }

	/// <summary>
	/// DesktopGL's Song type only streams Ogg Vorbis from raw files, so use the
	/// raw .ogg copies when the content pipeline has no .xnb for the track.
	/// </summary>
	private static Song LoadSong(ContentManager contentManager, string songName)
	{
		string contentRoot = Path.Combine(AppContext.BaseDirectory, contentManager.RootDirectory ?? "Content");
		if (File.Exists(Path.Combine(contentRoot, songName + ".xnb")))
		{
			return contentManager.Load<Song>(songName);
		}
		string oggPath = Path.Combine(contentRoot, songName + ".ogg");
		if (File.Exists(oggPath))
		{
			return Song.FromUri(songName, new Uri(oggPath));
		}
		Console.WriteLine("[Music] Missing track: " + songName);
		return null;
	}

	public static void ResumedApplication()
	{
		PlaySongUponResuming = false;
		if (!CustomSoundtrack)
		{
			CustomSoundtrack = CheckForCustomSoundTrack();
			if (CustomSoundtrack)
			{
				Microsoft.Xna.Framework.Media.MediaPlayer.Stop();
				Microsoft.Xna.Framework.Media.MediaPlayer.IsRepeating = false;
			}
		}
		else
		{
			CustomSoundtrack = CheckForCustomSoundTrack();
			if (!CustomSoundtrack)
			{
				PlaySongUponResuming = true;
			}
		}
	}

	public static void playsong(SongTitle SongToPlay, ref ContentManager MusicMngr, bool restart, bool Looping = true)
	{
		bool flag = true;
		bool flag2 = false;
		if (CurrentlyPlayingSong != SongToPlay || restart)
		{
			Microsoft.Xna.Framework.Media.MediaPlayer.Stop();
			flag2 = true;
			CurrentlyPlayingSong = SongToPlay;
		}
		if (IsCustomSoundtrackPlaying || !flag2)
		{
			return;
		}
		float num = 1f;
		Microsoft.Xna.Framework.Media.MediaPlayer.Stop();
		Microsoft.Xna.Framework.Media.MediaPlayer.IsRepeating = Looping;
		if (SongToPlay == SongTitle.IntroTrack)
		{
			song = LoadSong(MusicMngr, "Music/Intro");
		}
		switch (SongToPlay)
		{
		case SongTitle.RandomGameTrack02:
			song = LoadSong(MusicMngr, "Music/AnIntroductionToTheSlayer");
			break;
		case SongTitle.BeachBattle:
			song = LoadSong(MusicMngr, "Music/Intromenulessdrama");
			break;
		case SongTitle.Vallhalla:
			song = LoadSong(MusicMngr, "Music/Spa");
			break;
		case SongTitle.IntroStory:
			song = LoadSong(MusicMngr, "Music/IntroStory");
			break;
		case SongTitle.Chest:
			song = LoadSong(MusicMngr, "Music/Chest");
			break;
		case SongTitle.Spooky:
			song = LoadSong(MusicMngr, "Music/T1_POC2");
			break;
		case SongTitle.Boss:
			song = LoadSong(MusicMngr, "Music/Boss");
			break;
		case SongTitle.Event:
			song = LoadSong(MusicMngr, "Music/EventTheme");
			break;
		case SongTitle.Forge:
			song = LoadSong(MusicMngr, "Music/Forge");
			break;
		case SongTitle.GameOver:
			song = LoadSong(MusicMngr, "Music/GameOver");
			break;
		case SongTitle.Ascend:
			song = LoadSong(MusicMngr, "Music/Ascend");
			break;
		case SongTitle.GameOverWin:
			song = LoadSong(MusicMngr, "Music/GameOverWin");
			break;
		case SongTitle.RandomMenu:
			if (GameFlags.IsValentines)
			{
				song = LoadSong(MusicMngr, "Music/TheThemeFromRomance");
				break;
			}
			if (GameFlags.IsCNY || GameFlags.IsCNYTwo)
			{
				song = LoadSong(MusicMngr, "Music/CNY");
				break;
			}
			if (!AssetContainer.IsChristmas && !GameFlags.IsSongkran)
			{
				song = LoadSong(MusicMngr, "Music/NewMenu");
				break;
			}
			SpecialEventSongCounter++;
			if (SpecialEventSongCounter > 1)
			{
				SpecialEventSongCounter = 0;
			}
			if (GameFlags.IsSongkran)
			{
				switch (SpecialEventSongCounter)
				{
				case 0:
					song = LoadSong(MusicMngr, "Music/SongKranTrackOne");
					break;
				case 1:
					song = LoadSong(MusicMngr, "Music/SongKranTrackZero");
					break;
				default:
					song = LoadSong(MusicMngr, "Music/SongKranTrackOne");
					break;
				}
				break;
			}
			if (AssetContainer.IsChristmas)
			{
				SpecialEventSongCounter = 1;
			}
			switch (SpecialEventSongCounter)
			{
			case 0:
				song = LoadSong(MusicMngr, "Music/NewMenu");
				break;
			case 1:
				song = LoadSong(MusicMngr, "Music/IntromenulessdramaXmas");
				break;
			default:
				song = LoadSong(MusicMngr, "Music/NewMenu");
				break;
			}
			break;
		case SongTitle.RandomBattleMusic:
		{
			bool flag3 = false;
			while (!flag3)
			{
				int num2 = Game1.Rnd.Next(0, 4);
				if (num2 != LastRandomBattleSong && num2 != SecondLastRandomBattleSOng)
				{
					flag3 = true;
					SecondLastRandomBattleSOng = LastRandomBattleSong;
					LastRandomBattleSong = num2;
					switch (num2)
					{
					case 0:
						song = LoadSong(MusicMngr, "Music/T3_Track3");
						break;
					case 1:
						song = LoadSong(MusicMngr, "Music/T2_POK");
						break;
					case 2:
						song = LoadSong(MusicMngr, "Music/T3_Track3");
						break;
					default:
						song = LoadSong(MusicMngr, "Music/10_Battle2");
						break;
					}
				}
			}
			break;
		}
		}
		if (song != null && !FlagSettings.MusicDisabled)
		{
			Microsoft.Xna.Framework.Media.MediaPlayer.Stop();
			Microsoft.Xna.Framework.Media.MediaPlayer.IsRepeating = Looping;
			isWaitingToPlayNextSongForAndroidBugOnly = true;
			playFrameDelayForAndroidBugOnly = 5;
		}
	}

	public static void BeginFadeOut(float FadeOutTime, SongTitle nextsongtoplay)
	{
		if (!CustomSoundtrack)
		{
			FadeOut = true;
			fadetime = FadeOutTime;
			OriginalVolume = Microsoft.Xna.Framework.Media.MediaPlayer.Volume;
			SongToPlayNextAfterFade = nextsongtoplay;
		}
	}

	internal static void SetVolumeForOptions(float MusicVol)
	{
		if (!CustomSoundtrack && !FadeOut)
		{
			Microsoft.Xna.Framework.Media.MediaPlayer.Volume = MusicVol;
		}
	}

	public static bool CheckForCustomSoundTrack()
	{
		resumedInterruptedCustomMusic = false;
		IsCustomSoundtrackPlaying = false;
		return IsCustomSoundtrackPlaying;
	}

	public static void UpdateMusic(float DeltaTime, ref ContentManager MusicMngr)
	{
		if (PlaySongUponResuming && CurrentlyPlayingSong != SongTitle.None)
		{
			playsong(CurrentlyPlayingSong, ref Game1.MusicMngr, restart: true);
			PlaySongUponResuming = false;
		}
		if (isWaitingToPlayNextSongForAndroidBugOnly && playFrameDelayForAndroidBugOnly-- <= 0)
		{
			isWaitingToPlayNextSongForAndroidBugOnly = false;
			Microsoft.Xna.Framework.Media.MediaPlayer.Play(song);
		}
		if (CustomSoundtrack || !FadeOut)
		{
			return;
		}
		float num = 0f;
		num = ((fadetime != 0f) ? (OriginalVolume * DeltaTime * (1f / fadetime)) : 1f);
		float volume = Microsoft.Xna.Framework.Media.MediaPlayer.Volume;
		volume -= num;
		volume = (Microsoft.Xna.Framework.Media.MediaPlayer.Volume = MathHelper.Max(volume, 0f));
		if (volume == 0f)
		{
			FadeOut = false;
			CurrentlyPlayingSong = SongTitle.None;
			Microsoft.Xna.Framework.Media.MediaPlayer.Stop();
			if (SongToPlayNextAfterFade != SongTitle.None)
			{
				Microsoft.Xna.Framework.Media.MediaPlayer.Volume = MusicVol;
				playsong(SongToPlayNextAfterFade, ref MusicMngr, restart: true);
			}
		}
	}
}
