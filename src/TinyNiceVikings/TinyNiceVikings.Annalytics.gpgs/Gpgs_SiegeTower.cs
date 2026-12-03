namespace TinyNiceVikings.Annalytics.gpgs;

internal class Gpgs_SiegeTower
{
	internal static void eventSiegetowerTrainingUpgradesPurchased()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ-AI", 1);
	}

	internal static void eventSiegetowerHasPurchasedOneTrainingUpgrade()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ-QI", 1);
	}

	internal static void eventSiegetowerTroopCapacityUpgradesPurchased()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ-gI", 1);
	}

	internal static void eventSiegetowerHasPurchasedATroopCapacityUpgrade()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ-wI", 1);
	}

	internal static void eventSiegetowerHeroCapacityUpgradesPurchased()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ_AI", 1);
	}

	internal static void eventSiegetowerHasPurchasedAHeroCapacityUpgrade()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ_QI", 1);
	}

	internal static void eventSiegetowerBarspeedUpgradesPurchased()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ_gI", 1);
	}

	internal static void eventSiegetowerHasPurchasedABarspeedUpgrade()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ_wI", 1);
	}
}
