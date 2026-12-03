using TinyNiceVikings.Audio;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender;

internal class SpecialSFXPlayer
{
	internal static void StartAttack_PlaySound(HEROSKILL heroskill)
	{
		switch (heroskill)
		{
		case HEROSKILL.VikingRespawn__VIKINGPARTICLES_LB:
			break;
		case HEROSKILL.ValkyrieShield__SHIELD_LB:
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_WobbleDecrease, 0.6f, (float)Game1.Rnd.Next(0, 10) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_WobbleDecrease, 0.6f, (float)Game1.Rnd.Next(-50, -40) * 0.01f);
			break;
		case HEROSKILL.WindsOfNjord__TRAIL_LB:
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_RandomSPaceSqueel, 0.5f, (float)Game1.Rnd.Next(-50, -30) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_Newest01, 0.8f, (float)Game1.Rnd.Next(-50, -40) * 0.01f);
			break;
		case HEROSKILL.GodOfWealthbetterGoldLootDrop:
			break;
		case HEROSKILL.GodOfArmies_AddPercentageToRecruits_LB:
			break;
		case HEROSKILL.GodOfFire_FireSpecialAttack_LB:
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_UFOFlyBy, 0.8f, (float)Game1.Rnd.Next(-30, -20) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_Newest02, 0.8f, (float)Game1.Rnd.Next(-50, -40) * 0.01f);
			break;
		case HEROSKILL.GodOfWater_WaterSpecialAttack_LB:
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_Noise_Chop, 0.5f, (float)Game1.Rnd.Next(-30, -20) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_Noise_Chop, 0.9f, (float)Game1.Rnd.Next(-80, -75) * 0.01f);
			break;
		case HEROSKILL.EarnPercentMoreResources_LB:
			break;
		case HEROSKILL.LightningSpecialAttack_LB:
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_RandomSPaceSqueel, 0.8f, (float)Game1.Rnd.Next(-30, -20) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_Noise_High, 0.8f, (float)Game1.Rnd.Next(-50, -40) * 0.01f);
			break;
		case HEROSKILL.MeteeorStorm_LB:
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_RandomSPaceSqueel, 0.7f, (float)Game1.Rnd.Next(-90, -85) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_UFOFlyBy, 0.5f, (float)Game1.Rnd.Next(-30, -20) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_Newest02, 0.8f, (float)Game1.Rnd.Next(-50, -40) * 0.01f);
			break;
		case HEROSKILL.FloralBarrage_LB:
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_WobbleDecrease, 0.8f, (float)Game1.Rnd.Next(-30, -20) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_FLyBy, 0.8f, (float)Game1.Rnd.Next(-90, -88) * 0.01f);
			break;
		case HEROSKILL.Trident_Wave_LB:
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_Noise_Chop, 0.8f, (float)Game1.Rnd.Next(-60, -55) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_Newest01, 0.8f, (float)Game1.Rnd.Next(-90, -88) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_Noise_High, 0.8f, (float)Game1.Rnd.Next(-90, -88) * 0.01f);
			break;
		case HEROSKILL.AxeCrescendo_LB:
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_SpaceWobble, 0.8f, (float)Game1.Rnd.Next(-40, -35) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_Noise_High, 0.8f, (float)Game1.Rnd.Next(-70, -65) * 0.01f);
			break;
		case HEROSKILL.MoonPull_LB:
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_UFOFlyBy, 0.8f, (float)Game1.Rnd.Next(-80, -75) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_RandomSPaceSqueel, 0.4f, (float)Game1.Rnd.Next(-60, -55) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_SpaceWobble, 0.6f, (float)Game1.Rnd.Next(-60, -55) * 0.01f);
			break;
		case HEROSKILL.CanonStrike_LB:
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_Noise_High, 0.8f, (float)Game1.Rnd.Next(-30, -20) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_Noise_High, 0.8f, (float)Game1.Rnd.Next(-90, -88) * 0.01f);
			break;
		case HEROSKILL.RainOfSpiders_LB:
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_RandomSPaceSqueel, 0.5f, (float)Game1.Rnd.Next(-50, -45) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_Noise_Chop, 0.8f, (float)Game1.Rnd.Next(-20, -15) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_Noise_Chop, 0.4f, (float)Game1.Rnd.Next(20, 25) * 0.01f);
			break;
		case HEROSKILL.VortextOfShadows_LB:
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_RandomSPaceSqueel, 0.8f, (float)Game1.Rnd.Next(-30, -25) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_RandomSPaceSqueel, 0.6f, (float)Game1.Rnd.Next(-80, -78) * 0.01f);
			break;
		case HEROSKILL.FireWave_LB:
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_Newest02, 0.8f, (float)Game1.Rnd.Next(-50, -45) * 0.01f);
			break;
		case HEROSKILL.Nordicalypse_LB:
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_UFOFlyBy, 1f, (float)Game1.Rnd.Next(-50, -45) * 0.01f);
			break;
		case HEROSKILL.CrossOver_LB:
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_ShorttNoise, 0.8f, (float)Game1.Rnd.Next(-30, -25) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_UFOFlyBy, 0.8f, (float)Game1.Rnd.Next(40, 50) * 0.01f);
			SoundEffectsManager.PlaySpecialAttackSoundEffect(SoundEffectsManager.Sp_Noise_High, 0.8f, (float)Game1.Rnd.Next(-60, -58) * 0.01f);
			break;
		case HEROSKILL.MoreManaEarned_LB:
			SoundEffectsManager.PlaySpecificSound(SoundEffectType.Generic_PlayerAttackStart);
			break;
		case HEROSKILL.MoreManaCapacity_LB:
			break;
		case HEROSKILL.TeleportToNextCity:
		case HEROSKILL.GodOfWeapons_MoreChanceOfFindingWeapons:
		case HEROSKILL.BiggerAmmoZone:
		case HEROSKILL.BiggerBoostZone:
		case HEROSKILL.PercentageBoostsAreUpgraded:
		case HEROSKILL.PercentChanceOfOneHitKill__EXPLOSION_ONHIT:
		case HEROSKILL.AmmunitionCollectionIncreasedByX:
		case HEROSKILL.ChanceAmmunitionWontBeSpentWhenFiring:
		case HEROSKILL.PercentageDamageBoostAgainstVehicles__EXPLOSION_ONHIT:
		case HEROSKILL.ExtraStatIncreasePerBoatSeat__VIKINGPARTICLES:
		case HEROSKILL.PercentageChanceGet10AmmoEveryTimeYouTakeDamage:
		case HEROSKILL.PercentageBoatDonotStopWhenMissRow__TRAIL:
		case HEROSKILL.MerchantSUpport_Barry__SWEEP:
			break;
		}
	}
}
