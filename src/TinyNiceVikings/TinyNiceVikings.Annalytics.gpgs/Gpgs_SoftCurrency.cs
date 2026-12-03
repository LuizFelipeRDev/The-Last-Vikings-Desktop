using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.Annalytics.gpgs;

internal class Gpgs_SoftCurrency
{
	internal static PcLoc GetLocationOfSpendToPCSource(LocationOfSpend location)
	{
		PcLoc result = PcLoc.None;
		switch (location)
		{
		case LocationOfSpend.BoatSeat:
			result = PcLoc.Alchemist_BoatSeat;
			break;
		case LocationOfSpend.NewBoat:
			result = PcLoc.Alchemist_Boat;
			break;
		case LocationOfSpend.SiegeTower_Barracks:
			result = PcLoc.Alchemist_SiegeTowerRecruitCapacity;
			break;
		case LocationOfSpend.SiegeTower_BarSpeed:
			result = PcLoc.Alchemist_SiegeTowerBarSpeed;
			break;
		case LocationOfSpend.SiegeTower_Herores:
			result = PcLoc.Alchemist_SiegeTowerHeroes;
			break;
		case LocationOfSpend.SiegeTower_RecruitTraining:
			result = PcLoc.Alchemist_SiegeTowerTraining;
			break;
		}
		return result;
	}

	internal static void SpentSoftCurrency(LootList loottype, LocationOfSpend locationOfSpend)
	{
		for (int i = 0; i < loottype.lootentries.Count; i++)
		{
			SpentSoftCurrency(loottype.lootentries[i].loottype, loottype.lootentries[i].GetPieceCount(), locationOfSpend);
		}
	}

	internal static void SpentSoftCurrency(LootType loottype, int CurrencySpent, LocationOfSpend locationOfSpend)
	{
		switch (loottype)
		{
		case LootType.Gold:
			eventGoldSpentTotal(CurrencySpent);
			switch (locationOfSpend)
			{
			case LocationOfSpend.AscendHero:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQqQE", CurrencySpent);
				break;
			case LocationOfSpend.BoatSeat:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQqgE", CurrencySpent);
				break;
			case LocationOfSpend.ForgeWeapon:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQrAE", CurrencySpent);
				break;
			case LocationOfSpend.NewBoat:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQqwE", CurrencySpent);
				break;
			case LocationOfSpend.PVPLoss:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQgwE", CurrencySpent);
				break;
			case LocationOfSpend.Recruits_PurchasedInTown:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQrQE", CurrencySpent);
				break;
			case LocationOfSpend.SiegeTower_Barracks:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQrgE", CurrencySpent);
				break;
			case LocationOfSpend.SiegeTower_BarSpeed:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQsQE", CurrencySpent);
				break;
			case LocationOfSpend.SiegeTower_Herores:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQsAE", CurrencySpent);
				break;
			case LocationOfSpend.SiegeTower_RecruitTraining:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQrwE", CurrencySpent);
				break;
			case LocationOfSpend.GhostVault:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQiAM", CurrencySpent);
				break;
			}
			break;
		case LootType.Wood:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQfg", CurrencySpent);
			switch (locationOfSpend)
			{
			case LocationOfSpend.AscendHero:
				break;
			case LocationOfSpend.BoatSeat:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQsgE", CurrencySpent);
				break;
			case LocationOfSpend.ForgeWeapon:
				break;
			case LocationOfSpend.NewBoat:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQswE", CurrencySpent);
				break;
			case LocationOfSpend.PVPLoss:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQhgE", CurrencySpent);
				break;
			case LocationOfSpend.Recruits_PurchasedInTown:
				break;
			case LocationOfSpend.SiegeTower_Barracks:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQtAE", CurrencySpent);
				break;
			case LocationOfSpend.SiegeTower_BarSpeed:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQtwE", CurrencySpent);
				break;
			case LocationOfSpend.SiegeTower_Herores:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQtgE", CurrencySpent);
				break;
			case LocationOfSpend.SiegeTower_RecruitTraining:
				GpgsMain.SubmitGPGS_Event("gkI6q2495EREAIQtQE", CurrencySpent);
				break;
			case LocationOfSpend.GhostVault:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQiQM ", CurrencySpent);
				break;
			}
			break;
		case LootType.Rope:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQfA", CurrencySpent);
			switch (locationOfSpend)
			{
			case LocationOfSpend.AscendHero:
				break;
			case LocationOfSpend.BoatSeat:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQuAE", CurrencySpent);
				break;
			case LocationOfSpend.ForgeWeapon:
				break;
			case LocationOfSpend.NewBoat:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQuQE", CurrencySpent);
				break;
			case LocationOfSpend.PVPLoss:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQhwE", CurrencySpent);
				break;
			case LocationOfSpend.Recruits_PurchasedInTown:
				break;
			case LocationOfSpend.SiegeTower_Barracks:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQugE", CurrencySpent);
				break;
			case LocationOfSpend.SiegeTower_BarSpeed:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQvQE", CurrencySpent);
				break;
			case LocationOfSpend.SiegeTower_Herores:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQvAE", CurrencySpent);
				break;
			case LocationOfSpend.SiegeTower_RecruitTraining:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQuwE", CurrencySpent);
				break;
			case LocationOfSpend.GhostVault:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQigM ", CurrencySpent);
				break;
			}
			break;
		case LootType.Cloth:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQgAE", CurrencySpent);
			switch (locationOfSpend)
			{
			case LocationOfSpend.AscendHero:
				break;
			case LocationOfSpend.BoatSeat:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQvgE", CurrencySpent);
				break;
			case LocationOfSpend.ForgeWeapon:
				break;
			case LocationOfSpend.NewBoat:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQvwE", CurrencySpent);
				break;
			case LocationOfSpend.PVPLoss:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQiQE", CurrencySpent);
				break;
			case LocationOfSpend.Recruits_PurchasedInTown:
				break;
			case LocationOfSpend.SiegeTower_Barracks:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQwAE", CurrencySpent);
				break;
			case LocationOfSpend.SiegeTower_BarSpeed:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQwgE", CurrencySpent);
				break;
			case LocationOfSpend.SiegeTower_Herores:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQwQE", CurrencySpent);
				break;
			case LocationOfSpend.SiegeTower_RecruitTraining:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQwwE", CurrencySpent);
				break;
			case LocationOfSpend.GhostVault:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQiwM", CurrencySpent);
				break;
			}
			break;
		case LootType.Nails:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQggE", CurrencySpent);
			switch (locationOfSpend)
			{
			case LocationOfSpend.AscendHero:
				break;
			case LocationOfSpend.BoatSeat:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQxAE", CurrencySpent);
				break;
			case LocationOfSpend.ForgeWeapon:
				break;
			case LocationOfSpend.NewBoat:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQxQE", CurrencySpent);
				break;
			case LocationOfSpend.PVPLoss:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQiwE", CurrencySpent);
				break;
			case LocationOfSpend.Recruits_PurchasedInTown:
				break;
			case LocationOfSpend.SiegeTower_Barracks:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQxgE", CurrencySpent);
				break;
			case LocationOfSpend.SiegeTower_BarSpeed:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQyAE", CurrencySpent);
				break;
			case LocationOfSpend.SiegeTower_Herores:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQyQE", CurrencySpent);
				break;
			case LocationOfSpend.SiegeTower_RecruitTraining:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQxwE", CurrencySpent);
				break;
			case LocationOfSpend.GhostVault:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQjAM", CurrencySpent);
				break;
			}
			break;
		}
	}

	internal static void EarnedSoftCurrency(LootType loottype, int CurrencyGiven, PCSource sourceofcurrency)
	{
		if (loottype < LootType.Wood)
		{
			return;
		}
		switch (loottype)
		{
		case LootType.Gold:
			eventGoldEarnedTotal(CurrencyGiven);
			break;
		case LootType.Wood:
			eventWoodEarnedTotal(CurrencyGiven);
			break;
		case LootType.Rope:
			eventRopeEarnedTotal(CurrencyGiven);
			break;
		case LootType.Nails:
			eventNailsEarnedTotal(CurrencyGiven);
			break;
		case LootType.Cloth:
			eventClothEarnedTotal(CurrencyGiven);
			break;
		}
		switch (sourceofcurrency)
		{
		case PCSource.Achievement:
			switch (loottype)
			{
			case LootType.Gold:
				eventGoldEarnedFromAchievement(CurrencyGiven);
				break;
			case LootType.Wood:
				eventWoodEarnedFromAchievement(CurrencyGiven);
				break;
			case LootType.Rope:
				eventRopeEarnedFromAchievement(CurrencyGiven);
				break;
			case LootType.Nails:
				eventNailsEarnedFromAchievement(CurrencyGiven);
				break;
			case LootType.Cloth:
				eventClothEarnedFromAchievement(CurrencyGiven);
				break;
			}
			break;
		case PCSource.Advertising:
			switch (loottype)
			{
			case LootType.Gold:
				eventGoldEarnedFromAdvert(CurrencyGiven);
				break;
			case LootType.Wood:
				eventWoodEarnedFromAdvert(CurrencyGiven);
				break;
			case LootType.Rope:
				eventRopeEarnedFromAdvert(CurrencyGiven);
				break;
			case LootType.Nails:
				eventNailsEarnedFromAdvert(CurrencyGiven);
				break;
			case LootType.Cloth:
				eventClothEarnedFromAdvert(CurrencyGiven);
				break;
			}
			break;
		case PCSource.Colo:
			switch (loottype)
			{
			}
			break;
		case PCSource.CompletingWave:
			switch (loottype)
			{
			case LootType.Gold:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQggM", CurrencyGiven);
				break;
			}
			break;
		case PCSource.FTBP:
			switch (loottype)
			{
			case LootType.Gold:
				eventGoldEarnedFromPremiumPurchase(CurrencyGiven);
				break;
			case LootType.Wood:
				eventWoodEarnedFromPremiumPurchase(CurrencyGiven);
				break;
			case LootType.Rope:
				eventRopeEarnedFromPremiumPurchase(CurrencyGiven);
				break;
			case LootType.Nails:
				eventNailsEarnedFromPremiumPurchase(CurrencyGiven);
				break;
			case LootType.Cloth:
				eventClothEarnedFromPremiumPurchase(CurrencyGiven);
				break;
			}
			break;
		case PCSource.Merchant:
			switch (loottype)
			{
			case LootType.Gold:
				eventGoldEarnedFromMerchant(CurrencyGiven);
				break;
			case LootType.Wood:
				eventWoodEarnedFromMerchant(CurrencyGiven);
				break;
			case LootType.Rope:
				eventRopeEarnedFromMerchant(CurrencyGiven);
				break;
			case LootType.Nails:
				eventNailsEarnedFromMerchant(CurrencyGiven);
				break;
			case LootType.Cloth:
				eventClothEarnedFromMerchant(CurrencyGiven);
				break;
			}
			break;
		case PCSource.Soft_GhostShip:
			switch (loottype)
			{
			case LootType.Gold:
				eventGoldEarnedFromPremiumGacha(CurrencyGiven);
				break;
			case LootType.Wood:
				eventWoodEarnedFromPremiumGacha(CurrencyGiven);
				break;
			case LootType.Rope:
				eventRopeEarnedFromPremiumGacha(CurrencyGiven);
				break;
			case LootType.Nails:
				eventNailsEarnedFromPremiumGacha(CurrencyGiven);
				break;
			case LootType.Cloth:
				eventClothEarnedFromPremiumGacha(CurrencyGiven);
				break;
			}
			break;
		case PCSource.Soft_PostBattleLoot:
			switch (loottype)
			{
			case LootType.Gold:
				eventGoldEarnedFromRaidLoot(CurrencyGiven);
				break;
			case LootType.Wood:
				eventWoodEarnedFromRaidLoot(CurrencyGiven);
				break;
			case LootType.Rope:
				eventRopeEarnedFromRaidLoot(CurrencyGiven);
				break;
			case LootType.Nails:
				eventNailsEarnedFromRaidLoot(CurrencyGiven);
				break;
			case LootType.Cloth:
				eventClothEarnedFromRaidLoot(CurrencyGiven);
				break;
			}
			break;
		case PCSource.Soft_PVP_Battle:
			switch (loottype)
			{
			case LootType.Gold:
				eventGoldEarnedInPvp(CurrencyGiven);
				break;
			case LootType.Wood:
				eventWoodEarnedInPvp(CurrencyGiven);
				break;
			case LootType.Rope:
				eventRopeEarnedInPvp(CurrencyGiven);
				break;
			case LootType.Nails:
				eventNailsEarnedInPvp(CurrencyGiven);
				break;
			case LootType.Cloth:
				eventClothEarnedInPvp(CurrencyGiven);
				break;
			}
			break;
		case PCSource.Soft_PVP_NemesisBlock:
			switch (loottype)
			{
			case LootType.Gold:
				eventGoldEarnedFromNemesisBlock(CurrencyGiven);
				break;
			case LootType.Wood:
				eventWoodEarnedFromNemesisBlock(CurrencyGiven);
				break;
			case LootType.Rope:
				eventRopeEarnedFromNemesisBlock(CurrencyGiven);
				break;
			case LootType.Nails:
				eventNailsEarnedFromNemesisBlock(CurrencyGiven);
				break;
			case LootType.Cloth:
				eventClothEarnedFromNemesisBlock(CurrencyGiven);
				break;
			}
			break;
		case PCSource.StartOfGame:
			switch (loottype)
			{
			case LootType.Gold:
				eventGoldEarnedFromStartOfGame(CurrencyGiven);
				break;
			case LootType.Wood:
				eventWoodEarnedFromStartOfGame(CurrencyGiven);
				break;
			case LootType.Rope:
				eventRopeEarnedFromStartOfGame(CurrencyGiven);
				break;
			case LootType.Nails:
				eventNailsEarnedFromStartOfGame(CurrencyGiven);
				break;
			case LootType.Cloth:
				eventClothEarnedFromStartOfGame(CurrencyGiven);
				break;
			}
			break;
		case PCSource.OtherMessage:
			switch (loottype)
			{
			case LootType.Gold:
				eventGoldEarnedFromMessage(CurrencyGiven);
				break;
			case LootType.Wood:
				eventWoodEarnedFromMessage(CurrencyGiven);
				break;
			case LootType.Rope:
				eventRopeEarnedFromMessage(CurrencyGiven);
				break;
			case LootType.Nails:
				eventNailsEarnedFromMessage(CurrencyGiven);
				break;
			case LootType.Cloth:
				eventClothEarnedFromMessage(CurrencyGiven);
				break;
			}
			break;
		case PCSource.Alchemist_Boat:
			AlchemstSourced(loottype, CurrencyGiven);
			break;
		case PCSource.Alchemist_Siege:
			AlchemstSourced(loottype, CurrencyGiven);
			break;
		case PCSource.DailyCheckIn:
			switch (loottype)
			{
			case LootType.Gold:
				eventGoldEarnedFromDailyCheckIn(CurrencyGiven);
				break;
			case LootType.Wood:
				eventWoodEarnedFromDailyCheckIn(CurrencyGiven);
				break;
			case LootType.Rope:
				eventRopeEarnedFromDailyCheckIn(CurrencyGiven);
				break;
			case LootType.Nails:
				eventNailsEarnedFromDailyCheckIn(CurrencyGiven);
				break;
			case LootType.Cloth:
				eventClothEarnedFromDailyCheckIn(CurrencyGiven);
				break;
			}
			break;
		case PCSource.EventReward:
			switch (loottype)
			{
			case LootType.Gold:
				eventGoldEarnedFromEventReward(CurrencyGiven);
				break;
			case LootType.Wood:
				eventWoodEarnedFromEventReward(CurrencyGiven);
				break;
			case LootType.Rope:
				eventRopeEarnedFromEventReward(CurrencyGiven);
				break;
			case LootType.Nails:
				eventNailsEarnedFromEventReward(CurrencyGiven);
				break;
			case LootType.Cloth:
				eventClothEarnedFromEventReward(CurrencyGiven);
				break;
			}
			break;
		case PCSource.SellWeapons:
			switch (loottype)
			{
			case LootType.Gold:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQwgM", CurrencyGiven);
				break;
			case LootType.Wood:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQxAM", CurrencyGiven);
				break;
			case LootType.Rope:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQxwM", CurrencyGiven);
				break;
			case LootType.Nails:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQxQM", CurrencyGiven);
				break;
			case LootType.Cloth:
				GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQwwM", CurrencyGiven);
				break;
			}
			break;
		case PCSource.Alchemist_LevelUp:
		case PCSource.Alchemist_Forge:
		case PCSource.DebugTest:
			break;
		}
	}

	private static void AlchemstSourced(LootType loottype, int CurrencyGiven)
	{
		switch (loottype)
		{
		case LootType.Gold:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQhwM", CurrencyGiven);
			break;
		case LootType.Wood:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQhAM", CurrencyGiven);
			break;
		case LootType.Rope:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQgwM", CurrencyGiven);
			break;
		case LootType.Nails:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQhgM", CurrencyGiven);
			break;
		case LootType.Cloth:
			GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQhQM", CurrencyGiven);
			break;
		}
	}

	private static void eventGoldSpentTotal(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQeg", Spent);
	}

	private static void eventGoldEarnedTotal(int Earned)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQeQ", Earned);
	}

	private static void eventGoldEarnedInPvp(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQhAE", Spent);
	}

	private static void eventGoldEarnedFromNemesisBlock(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQjgM", Spent);
	}

	private static void eventGoldEarnedFromStartOfGame(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("NOTDONE", Spent);
	}

	private static void eventGoldEarnedFromPremiumPurchase(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQkwM", Spent);
	}

	private static void eventGoldEarnedFromMerchant(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQmQM", Spent);
	}

	internal static void eventGoldEarnedFromMessage(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQnQM", Spent);
	}

	private static void eventGoldEarnedFromRaidLoot(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQjQE", Spent);
	}

	private static void eventGoldEarnedFromPremiumGacha(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQkgE", Spent);
	}

	private static void eventGoldEarnedFromAdvert(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQlwE", Spent);
	}

	private static void eventGoldEarnedFromAchievement(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQnAE", Spent);
	}

	private static void eventGoldEarnedFromDailyCheckIn(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQsQM", Spent);
	}

	private static void eventGoldEarnedFromEventReward(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQvAM", Spent);
	}

	private static void eventRopeEarnedTotal(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQew", Spent);
	}

	private static void eventRopeEarnedInPvp(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQiAE", Spent);
	}

	private static void eventRopeEarnedFromPremiumPurchase(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQlwM", Spent);
	}

	private static void eventRopeEarnedFromNemesisBlock(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQkgM", Spent);
	}

	private static void eventRopeEarnedFromStartOfGame(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("NOTDONE", Spent);
	}

	private static void eventRopeEarnedFromMerchant(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQmgM", Spent);
	}

	internal static void eventRopeEarnedFromMessage(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQngM", Spent);
	}

	private static void eventRopeEarnedFromRaidLoot(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQjwE", Spent);
	}

	private static void eventRopeEarnedFromPremiumGacha(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQlAE", Spent);
	}

	private static void eventRopeEarnedFromAdvert(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQmQE", Spent);
	}

	private static void eventRopeEarnedFromAchievement(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQngE", Spent);
	}

	private static void eventRopeEarnedFromDailyCheckIn(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQswM", Spent);
	}

	private static void eventRopeEarnedFromEventReward(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQvgM", Spent);
	}

	private static void eventWoodEarnedTotal(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQfQ", Spent);
	}

	private static void eventWoodEarnedInPvp(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQhQE", Spent);
	}

	private static void eventWoodEarnedFromPremiumPurchase(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQlgM", Spent);
	}

	private static void eventWoodEarnedFromNemesisBlock(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQjwM", Spent);
	}

	private static void eventWoodEarnedFromStartOfGame(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("NOTDONE", Spent);
	}

	private static void eventWoodEarnedFromMerchant(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQnAM", Spent);
	}

	internal static void eventWoodEarnedFromMessage(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQnwM", Spent);
	}

	private static void eventWoodEarnedFromRaidLoot(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQjgE", Spent);
	}

	private static void eventWoodEarnedFromPremiumGacha(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQkwE", Spent);
	}

	private static void eventWoodEarnedFromAdvert(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQmAE", Spent);
	}

	private static void eventWoodEarnedFromAchievement(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQnQE", Spent);
	}

	private static void eventWoodEarnedFromDailyCheckIn(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQtAM", Spent);
	}

	private static void eventWoodEarnedFromEventReward(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQvQM", Spent);
	}

	private static void eventClothEarnedTotal(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQfw", Spent);
	}

	private static void eventClothEarnedInPvp(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQigE", Spent);
	}

	private static void eventClothEarnedFromPremiumPurchase(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQlQM", Spent);
	}

	private static void eventClothEarnedFromNemesisBlock(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQkAM", Spent);
	}

	private static void eventClothEarnedFromStartOfGame(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("NOTDONE", Spent);
	}

	internal static void eventClothEarnedFromMessage(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQoQM", Spent);
	}

	private static void eventClothEarnedFromRaidLoot(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQkAE", Spent);
	}

	private static void eventClothEarnedFromMerchant(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQmwM", Spent);
	}

	private static void eventClothEarnedFromPremiumGacha(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQlQE", Spent);
	}

	private static void eventClothEarnedFromAdvert(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQmgE", Spent);
	}

	private static void eventClothEarnedFromAchievement(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQnwE", Spent);
	}

	private static void eventClothEarnedFromDailyCheckIn(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQsgM", Spent);
	}

	private static void eventClothEarnedFromEventReward(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQvwM", Spent);
	}

	private static void eventNailsEarnedTotal(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQgQE", Spent);
	}

	private static void eventNailsEarnedInPvp(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQjAE", Spent);
	}

	private static void eventNailsEarnedFromPremiumPurchase(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQlAM", Spent);
	}

	private static void eventNailsEarnedFromMerchant(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQmAM", Spent);
	}

	private static void eventNailsEarnedFromNemesisBlock(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQkQM", Spent);
	}

	private static void eventNailsEarnedFromStartOfGame(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("NOTDONE", 0);
	}

	internal static void eventNailsEarnedFromMessage(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQoAM", Spent);
	}

	private static void eventNailsEarnedFromRaidLoot(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQkQE", Spent);
	}

	private static void eventNailsEarnedFromPremiumGacha(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQlgE", Spent);
	}

	private static void eventNailsEarnedFromAdvert(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQmwE", Spent);
	}

	private static void eventNailsEarnedFromAchievement(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQoAE", Spent);
	}

	private static void eventNailsEarnedFromDailyCheckIn(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQtgM", Spent);
	}

	private static void eventNailsEarnedFromEventReward(int Spent)
	{
		GpgsMain.SubmitGPGS_Event("CgkI6q2495EREAIQwAM", Spent);
	}
}
