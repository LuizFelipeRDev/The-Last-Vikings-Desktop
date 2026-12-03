using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.Annalytics.gpgs;

internal class Gpgs_Economy
{
	internal static void EarnedHackSilverExcludingTutorial(int NewHSGiven, PCSource pcsource)
	{
		if (pcsource != PCSource.StartOfGame)
		{
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ8QI", NewHSGiven);
		}
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQpgM", NewHSGiven);
		HSGet(NewHSGiven, pcsource);
	}

	internal static void TotalHackSilverSpent_ExcludingTutorial(int HS_Spent, PcLoc pcloc)
	{
		if (TownTutorialManager.activetowntutorial != ActiveTownTutorial.ShowHintAboveBoatShop && TownTutorialManager.activetowntutorial != ActiveTownTutorial.ShowBarry)
		{
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQ8gI", HS_Spent);
		}
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQpQM", HS_Spent);
		UseHS(HS_Spent, pcloc);
	}

	private static void HSGet(int NewHSGiven, PCSource pcsource)
	{
		switch (pcsource)
		{
		case PCSource.Achievement:
			eventHackSilverEarnedFromAchievement(NewHSGiven);
			break;
		case PCSource.Advertising:
			eventHackSilverEarnedFromWatchingAds(NewHSGiven);
			break;
		case PCSource.Colo:
			eventHackSilverEarnedFromColo(NewHSGiven);
			break;
		case PCSource.CompletingWave:
			eventHackSilverEarnedFromCompletingWave(NewHSGiven);
			break;
		case PCSource.Merchant:
			eventHackSilverEarnedFromMerchant(NewHSGiven);
			break;
		case PCSource.FTBP:
			eventHackSilverPurchased(NewHSGiven);
			break;
		case PCSource.t05_hard:
			eventHackSilverPurchased(NewHSGiven);
			break;
		case PCSource.t10_hard:
			eventHackSilverPurchased(NewHSGiven);
			break;
		case PCSource.t20_hard:
			eventHackSilverPurchased(NewHSGiven);
			break;
		case PCSource.t50_hard:
			eventHackSilverPurchased(NewHSGiven);
			break;
		case PCSource.t60_hard:
			eventHackSilverPurchased(NewHSGiven);
			break;
		case PCSource.StartOfGame:
			eventHackSilverEarnedAtStartOfGame(NewHSGiven);
			break;
		case PCSource.DailyCheckIn:
			eventHackSilverEarnedFromDailyCheckIn(NewHSGiven);
			break;
		case PCSource.EventReward:
			eventHackSilverEarnedFromEvent(NewHSGiven);
			break;
		case PCSource.DebugTest:
			break;
		case PCSource.OtherMessage:
		case PCSource.Soft_PVP_NemesisBlock:
		case PCSource.Soft_PVP_Battle:
		case PCSource.Soft_GhostShip:
		case PCSource.Soft_PostBattleLoot:
		case PCSource.Alchemist_Boat:
		case PCSource.Alchemist_LevelUp:
		case PCSource.Alchemist_Forge:
		case PCSource.Alchemist_Siege:
			break;
		}
	}

	internal static void HSFail(int NewHS)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQowM", NewHS);
	}

	internal static void eventHackSilverEarnedAtStartOfGame(int NumberOfHackSilver)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQpAM", NumberOfHackSilver);
	}

	internal static void eventHackSilverEarnedFromCompletingWave(int NumberOfHackSilver)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQdg", NumberOfHackSilver);
	}

	internal static void eventHackSilverEarnedFromWatchingAds(int NumberOfHackSilver)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQdQ", NumberOfHackSilver);
	}

	internal static void eventHackSilverEarnedFromServerDeliveredGiftPack(int NumberOfHackSilver)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQeA", NumberOfHackSilver);
	}

	internal static void eventHackSilverEarnedFromAchievement(int NumberOfHackSilver)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQdw", NumberOfHackSilver);
	}

	internal static void eventHackSilverEarnedFromMerchant(int NumberOfHackSilver)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQdA", NumberOfHackSilver);
	}

	internal static void eventHackSilverEarnedFromColo(int NumberOfHackSilver)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQbw", NumberOfHackSilver);
	}

	internal static void eventHackSilverPurchased(int NumberOfHackSilver)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQcA", NumberOfHackSilver);
	}

	internal static void eventHackSilverEarnedFromDailyCheckIn(int NumberOfHackSilver)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQtQM", NumberOfHackSilver);
	}

	internal static void eventHackSilverEarnedFromEvent(int NumberOfHackSilver)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQuwM", NumberOfHackSilver);
	}

	private static void UseHS(int HS_Spent, PcLoc pcloc)
	{
		switch (pcloc)
		{
		case PcLoc.BarryGoldBox:
			eventHackSilverSpentOnGhostShipGoldBox(HS_Spent);
			break;
		case PcLoc.BarryHeroBox:
			eventHacksilverSpentOnGhostshipHeroBox(HS_Spent);
			break;
		case PcLoc.BarryResourceBox:
			eventHackSilverSpentOnResource(HS_Spent);
			break;
		case PcLoc.Alchemist_BoatSeat:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQqAM", HS_Spent);
			break;
		case PcLoc.Alchemist_Boat:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQpwM", HS_Spent);
			break;
		case PcLoc.Alchemist_SiegeTowerTraining:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQqQM", HS_Spent);
			break;
		case PcLoc.Alchemist_SiegeTowerHeroes:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQqgM", HS_Spent);
			break;
		case PcLoc.Alchemist_SiegeTowerBarSpeed:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQqwM", HS_Spent);
			break;
		case PcLoc.Alchemist_SiegeTowerRecruitCapacity:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQrAM", HS_Spent);
			break;
		case PcLoc.MerchantHeroBox:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQuQM", HS_Spent);
			break;
		case PcLoc.HackSilverForStamina:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQugM", HS_Spent);
			break;
		case PcLoc.None:
			eventHackSilverSpentOnUnknown(HS_Spent);
			break;
		}
	}

	internal static void eventHacksilverSpentOnGhostshipHeroBox(int NumberOfHackSilver)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQcQ", NumberOfHackSilver);
	}

	internal static void eventHackSilverSpentOnResource(int NumberOfHackSilver)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQcw", NumberOfHackSilver);
	}

	internal static void eventHackSilverSpentOnGhostShipGoldBox(int NumberOfHackSilver)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQcg", NumberOfHackSilver);
	}

	internal static void eventHackSilverSpentOnUnknown(int NumberOfHackSilver)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQogM", NumberOfHackSilver);
	}
}
