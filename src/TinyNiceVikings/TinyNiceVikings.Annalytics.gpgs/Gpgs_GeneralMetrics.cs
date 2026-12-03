namespace TinyNiceVikings.Annalytics.gpgs;

internal class Gpgs_GeneralMetrics
{
	internal static void PlayerattemptedToBuyBoatSeatWithNotEnoughMoney()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQjQM", 1);
	}

	internal static void PlayerattemptedToBuyBoatWithNotEnoughMoney()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQgQM", 1);
	}

	internal static void SFXCrash()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQuAM", 1);
	}

	internal static void HasSignedInToFacebook()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ7wI", 1);
	}

	internal static void GameStateManagerWasUll()
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQtwM", 1);
	}
}
