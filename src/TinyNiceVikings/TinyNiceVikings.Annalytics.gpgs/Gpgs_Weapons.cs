namespace TinyNiceVikings.Annalytics.gpgs;

internal class Gpgs_Weapons
{
	internal static void PlayerFiredShot(bool HadAmmo)
	{
		if (HadAmmo)
		{
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQaA", 1);
		}
		else
		{
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQaQ", 1);
		}
	}

	internal static void FoundANewUniqueWeapon()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ5QI", 1);
	}

	internal static void FoundAWeapon_IncludesDuplicates()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQowE", 1);
	}

	internal static void AssignedAWeapon()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQYw", 1);
	}

	internal static void WeaponForgeSuccess()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQoQE", 1);
	}

	internal static void WeaponForgesFailed()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQogE", 1);
	}

	internal static void PlayerFoundWeaponFromLootDrop()
	{
	}

	internal static void PlayerGotWeaponFromPremiumGachaIncludingDuplicates()
	{
	}

	internal static void PlayerFoundDuplicateWeaponInPremiumGacha()
	{
	}
}
