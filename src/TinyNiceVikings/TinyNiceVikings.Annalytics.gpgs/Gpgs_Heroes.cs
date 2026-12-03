namespace TinyNiceVikings.Annalytics.gpgs;

internal class Gpgs_Heroes
{
	internal static void AssignedPrimaryHero()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ9wI", 1);
	}

	internal static void HeroesFoundTotal_IncludingDuplicates()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQpgE", 1);
	}

	internal static void TotalUniqueHeroesUnlocked()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQZQ", 1);
	}

	internal static void eventHeroesFoundFromLandBattleGacha()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQpwE", 1);
	}

	internal static void eventHeroPruchasedFromGhostShip()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQqAE", 1);
	}
}
