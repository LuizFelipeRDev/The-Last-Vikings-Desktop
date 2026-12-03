namespace TinyNiceVikings.Annalytics.Flurry;

internal class OnEndStage
{
	internal static void PlayerFinishedLandBattle()
	{
	}

	internal static void PlayerFinishedOceanStage(Player player)
	{
		Common.DoCommon(player);
	}
}
