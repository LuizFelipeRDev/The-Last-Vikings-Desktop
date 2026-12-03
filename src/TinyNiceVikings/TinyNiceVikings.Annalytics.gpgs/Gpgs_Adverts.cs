namespace TinyNiceVikings.Annalytics.gpgs;

internal class Gpgs_Adverts
{
	internal static void FinishedWatchingAnAdvert(ADVERTLOCATION locationOfView)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQag", 1);
		switch (locationOfView)
		{
		case ADVERTLOCATION.LootCave:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQaw", 1);
			break;
		case ADVERTLOCATION.Stamina:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQbA", 1);
			break;
		}
	}

	internal static void AdvertNotCompleted(bool AdvertWasStufkDueToProvider)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQbg", 1);
	}
}
