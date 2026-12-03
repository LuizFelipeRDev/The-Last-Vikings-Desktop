using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;

namespace TinyNiceVikings.Audio;

internal static class SoundEffectsManager
{
	internal static float SFXVolume = 1f;

	private static List<SoundEffectInstance> ActiveInstances;

	internal static SoundEffect Menu_GBintro;

	internal static SoundEffect Generic_PlayerAttackStart;

	internal static SoundEffect Generic_PlayProjectileHitEnemy1;

	internal static SoundEffect Generic_EnemyProjectileHitBoat1;

	internal static SoundEffect Generic_EnemyProjectileFired;

	internal static SoundEffect SmallWaterSplash;

	internal static SoundEffect SwitchPageInTown;

	internal static SoundEffect BigSplash;

	internal static SoundEffect Click;

	internal static SoundEffect FirreForForge;

	internal static SoundEffect MissBoatBar;

	internal static SoundEffect Lightning;

	internal static SoundEffect BarricadeHit;

	internal static SoundEffect BarricadeSmash;

	internal static SoundEffect Coin02;

	internal static SoundEffect Sp_FLyBy;

	internal static SoundEffect Sp_Newest01;

	internal static SoundEffect Sp_Newest02;

	internal static SoundEffect Sp_Noise_Chop;

	internal static SoundEffect Sp_Noise_High;

	internal static SoundEffect Sp_RandomSPaceSqueel;

	internal static SoundEffect Sp_ShorttNoise;

	internal static SoundEffect Sp_SpaceWobble;

	internal static SoundEffect Sp_UFOFlyBy;

	internal static SoundEffect Sp_WobbleDecrease;

	private static float SplashSFXTimer;

	private static float ThrowRowerSFXTimer;

	internal static void LoadSplashSound()
	{
		ActiveInstances = new List<SoundEffectInstance>();
		Menu_GBintro = Game1.SFXMngr.Load<SoundEffect>("SFX/GBIntro");
		if (FlagSettings.SFXDisabled)
		{
			SFXVolume = 0f;
		}
	}

	internal static void LoadSFX()
	{
		if (FlagSettings.SFXDisabled)
		{
			SFXVolume = 0f;
		}
		Generic_PlayerAttackStart = Game1.SFXMngr.Load<SoundEffect>("SFX/Generic_PlayerAttackStart");
		Generic_PlayProjectileHitEnemy1 = Game1.SFXMngr.Load<SoundEffect>("SFX/Generic_PlayProjectileHitEnemy1");
		Generic_EnemyProjectileHitBoat1 = Game1.SFXMngr.Load<SoundEffect>("SFX/Generic_EnemyPHitBoat");
		Generic_EnemyProjectileFired = Game1.SFXMngr.Load<SoundEffect>("SFX/Generic_EnemyProjectileFired");
		SmallWaterSplash = Game1.SFXMngr.Load<SoundEffect>("SFX/SmallWaterSplash");
		SwitchPageInTown = Game1.SFXMngr.Load<SoundEffect>("SFX/SwitchPageInTown");
		BigSplash = Game1.SFXMngr.Load<SoundEffect>("SFX/BigSplash");
		MissBoatBar = Game1.SFXMngr.Load<SoundEffect>("SFX/MissBoatBar");
		FirreForForge = Game1.SFXMngr.Load<SoundEffect>("SFX/FirreForForge");
		Click = Game1.SFXMngr.Load<SoundEffect>("SFX/Click");
		Lightning = Game1.SFXMngr.Load<SoundEffect>("SFX/Lightning");
		BarricadeSmash = Game1.SFXMngr.Load<SoundEffect>("SFX/BarricadeSmash");
		BarricadeHit = Game1.SFXMngr.Load<SoundEffect>("SFX/BarricadeHit");
		Coin02 = Game1.SFXMngr.Load<SoundEffect>("SFX/Coin02");
		Sp_FLyBy = Game1.SFXMngr.Load<SoundEffect>("SFX/Sp_FLyBy");
		Sp_Newest01 = Game1.SFXMngr.Load<SoundEffect>("SFX/Sp_Newest01");
		Sp_Newest02 = Game1.SFXMngr.Load<SoundEffect>("SFX/Sp_Newest02");
		Sp_Noise_Chop = Game1.SFXMngr.Load<SoundEffect>("SFX/Sp_Noise_Chop");
		Sp_Noise_High = Game1.SFXMngr.Load<SoundEffect>("SFX/Sp_Noise_High");
		Sp_RandomSPaceSqueel = Game1.SFXMngr.Load<SoundEffect>("SFX/Sp_RandomSPaceSqueel");
		Sp_ShorttNoise = Game1.SFXMngr.Load<SoundEffect>("SFX/Sp_ShorttNoise");
		Sp_SpaceWobble = Game1.SFXMngr.Load<SoundEffect>("SFX/Sp_SpaceWobble");
		Sp_UFOFlyBy = Game1.SFXMngr.Load<SoundEffect>("SFX/Sp_UFOFlyBy");
		Sp_WobbleDecrease = Game1.SFXMngr.Load<SoundEffect>("SFX/Sp_WobbleDecrease");
	}

	internal static void PlaySPlashSoundEffect()
	{
		if (SplashSFXTimer <= 0f)
		{
			SplashSFXTimer = 0.2f;
			PlaySpecificSound(SoundEffectType.SmallWaterSplash);
		}
	}

	internal static float GetPicth()
	{
		float num = Game1.Rnd.Next(75, 125);
		num -= 100f;
		return num * 0.01f;
	}

	internal static void ThrowRowerFromBoat()
	{
		if (ThrowRowerSFXTimer <= 0f)
		{
			PlaySpecificSound(SoundEffectType.Generic_EnemyProjectileHitBoat);
			ThrowRowerSFXTimer = 0.2f;
		}
	}

	internal static void PlaySpecificSound(SoundEffectType soundeffecttype)
	{
		if (MusicManager.IsCustomSoundtrackPlaying)
		{
		}
		switch (soundeffecttype)
		{
		case SoundEffectType.Menu_Splash:
			PlaySoundEffect(Menu_GBintro);
			break;
		case SoundEffectType.Generic_PlayerAttackStart:
			PlaySoundEffect(Generic_PlayerAttackStart);
			break;
		case SoundEffectType.Generic_PlayerProjectile_HitEnemy:
			PlaySoundEffect(Generic_PlayProjectileHitEnemy1);
			break;
		case SoundEffectType.Generic_EnemyProjectileHitBoat:
			PlaySoundEffect(Generic_EnemyProjectileHitBoat1);
			break;
		case SoundEffectType.SmallWaterSplash:
			PlaySoundEffect(SmallWaterSplash, (float)Game1.Rnd.Next(10, 30) * 0.01f, (float)Game1.Rnd.Next(-70, 15) * 0.01f);
			break;
		case SoundEffectType.SwitchPageInTown:
			PlaySoundEffect(SwitchPageInTown, 0.1f, 0.3f);
			break;
		case SoundEffectType.BigSplash:
			PlaySoundEffect(BigSplash, 0.7f, GetPicth());
			break;
		case SoundEffectType.Lightning:
			PlaySoundEffect(BigSplash, 0.7f, GetPicth());
			break;
		case SoundEffectType.BigSplashAtBarry:
			PlaySoundEffect(BigSplash, 0.4f, GetPicth());
			break;
		case SoundEffectType.BigSplashAtBarryQuiet:
			PlaySoundEffect(BigSplash, 0.2f, GetPicth());
			break;
		case SoundEffectType.MissBoatBar:
			PlaySoundEffect(MissBoatBar);
			break;
		case SoundEffectType.Click:
			PlaySoundEffect(Click);
			break;
		case SoundEffectType.FirreForForge:
			PlaySoundEffect(FirreForForge, 0.7f, -0.5f);
			break;
		case SoundEffectType.BarricadeSmash:
			PlaySoundEffect(BarricadeSmash);
			break;
		case SoundEffectType.BarricadeHit:
			PlaySoundEffect(BarricadeHit, 0.7f, -0.5f);
			break;
		case SoundEffectType.Coin02:
			PlaySoundEffect(Coin02, 0.3f);
			break;
		case SoundEffectType.GateClosed:
			PlaySoundEffect(Sp_ShorttNoise, 0.2f, -0.8f);
			PlaySoundEffect(Generic_PlayProjectileHitEnemy1, 0.4f, -0.4f);
			break;
		case SoundEffectType.Generic_EnemyProjectileFired:
		case SoundEffectType.PopSoundForgettingXP:
			break;
		}
	}

	internal static void PlaySpecialAttackSoundEffect(SoundEffect thisSound, float Vol = 1f, float Pitch = 0f)
	{
		PlaySoundEffect(thisSound, Vol * 0.5f, Pitch);
	}

	internal static void PlaySoundEffect(SoundEffect thisSound, float Vol = 1f, float Pitch = 0f)
	{
		if (SFXVolume > 0f)
		{
			thisSound.Play(Vol * SFXVolume, 0f, 0f);
		}
	}

	internal static void CleanSoundEffects(float DeltaTime)
	{
		SplashSFXTimer -= DeltaTime;
		ThrowRowerSFXTimer -= DeltaTime;
		for (int num = ActiveInstances.Count - 1; num >= 0; num--)
		{
			if (ActiveInstances[num] != null && ActiveInstances[num].State == SoundState.Stopped)
			{
				ActiveInstances[num].Dispose();
				ActiveInstances.RemoveAt(num);
			}
		}
	}

	internal static void ClearSoundEffects(float DeltaTime)
	{
		for (int num = ActiveInstances.Count - 1; num >= 0; num--)
		{
			ActiveInstances[num].Dispose();
			ActiveInstances.RemoveAt(num);
		}
	}
}
