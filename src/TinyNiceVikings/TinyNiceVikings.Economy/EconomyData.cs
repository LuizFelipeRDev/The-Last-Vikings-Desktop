using TinyNiceVikings.Boats;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.Economy;

internal class EconomyData
{
	internal static PriceCheck pricecheck;

	internal static int MaximumInAnyArmyBar = 100;

	internal static float MaximumInHeroBar = 40f;

	internal static float MaximumInVikingRecruitBar = 20f;

	internal static int GetTicketReset(bool PlayerWonButBotNothing, bool WasNemesisBattle)
	{
		if (PlayerWonButBotNothing)
		{
			return 60;
		}
		return 120;
	}

	internal static LootList GetCostForBoatSeat(BoatType boattype)
	{
		CostInfo costForSeat = BoatCosts.GetCostForSeat(boattype);
		return costForSeat.GetAsLootList();
	}

	internal static int GetHoursForEachStarRechargeOnTown()
	{
		return 1;
	}

	internal static int GetCostForAVikingUnit()
	{
		return 50;
	}

	// Desktop: the ghost ship resource ball costs 120 HS for 80 units of the
	// resource the player picks before paying (1.5 HS per unit), instead of
	// the old random roll for 100 HS.
	internal const int BlackHandResourceCostHackSilver = 120;

	internal static int GetCostForBlackHand(GACHATYPE gachatype)
	{
		int result = 1000000000;
		switch (gachatype)
		{
		case GACHATYPE.WeaponOrHero:
			result = 175;
			result *= 2;
			break;
		case GACHATYPE.Hero:
			result = 175;
			result *= 2;
			break;
		case GACHATYPE.Weapon:
			result = 175;
			result *= 2;
			break;
		case GACHATYPE.Gold:
			result = 25;
			result *= 2;
			break;
		case GACHATYPE.Resource:
			result = BlackHandResourceCostHackSilver;
			break;
		}
		return result;
	}
}
