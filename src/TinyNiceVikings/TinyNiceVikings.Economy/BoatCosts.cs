using TinyNiceVikings.Boats;

namespace TinyNiceVikings.Economy;

internal class BoatCosts
{
	internal static CostInfo GetNextBoatCosts(PlayerBoatData currentplayerboatdata, out BoatType nextboattype)
	{
		nextboattype = BoatData.GetNextBoatUnlocked(currentplayerboatdata.ThisBoatType);
		return GetBoatCostByBoat(nextboattype);
	}

	internal static CostInfo GetBoatCostByBoat(BoatType boattype)
	{
		CostInfo costInfo = new CostInfo();
		switch (boattype)
		{
		case BoatType.BasicStartingBoat:
			costInfo.SetCosts(0, 0, 0, 0, 0);
			break;
		case BoatType.SecondBoat:
			costInfo.SetCosts(150, 3, 2, 2, 2);
			break;
		case BoatType.ThirdBoat:
			costInfo.SetCosts(4000, 20, 10, 14, 35);
			break;
		case BoatType.FourthBoat:
			costInfo.SetCosts(10000, 30, 15, 22, 50);
			break;
		case BoatType.FifthBoat:
			costInfo.SetCosts(18000, 40, 20, 30, 65);
			break;
		case BoatType.SixthBoat:
			costInfo.SetCosts(32000, 50, 25, 40, 80);
			break;
		case BoatType.SeventhBoat:
			costInfo.SetCosts(50000, 60, 35, 52, 95);
			break;
		case BoatType.EightBoat:
			costInfo.SetCosts(70000, 70, 45, 65, 110);
			break;
		case BoatType.NinthBoat:
			costInfo.SetCosts(95000, 90, 60, 70, 125);
			break;
		case BoatType.TenthBoat:
			costInfo.SetCosts(120000, 110, 75, 85, 140);
			break;
		case BoatType.EleventhBoat:
			costInfo.SetCosts(145000, 130, 90, 100, 160);
			break;
		case BoatType.TwelfthBoat:
			costInfo.SetCosts(175000, 150, 110, 120, 180);
			break;
		case BoatType.ThirteenthBoat_Hydra:
			costInfo.SetCosts(210000, 180, 130, 150, 210);
			break;
		case BoatType.FourteenthBoat_Griffin:
			costInfo.SetCosts(250000, 210, 150, 180, 240);
			break;
		case BoatType.Count:
			costInfo.SetCosts(0, 0, 0, 0, 0);
			break;
		case BoatType.BlackHand:
			costInfo.SetCosts(100, 100, 50, 60, 35);
			break;
		}
		return costInfo;
	}

	internal static CostInfo GetCurrentBoatCosts(PlayerBoatData currentplayerboatdata)
	{
		return GetCostForSeat(currentplayerboatdata.ThisBoatType);
	}

	internal static CostInfo GetCostForSeat(BoatType boattype)
	{
		CostInfo costInfo = new CostInfo();
		switch (boattype)
		{
		case BoatType.BasicStartingBoat:
			costInfo.SetCosts(50, 2, 1, 1, 1);
			break;
		case BoatType.SecondBoat:
			costInfo.SetCosts(200, 2, 2, 2, 2);
			break;
		case BoatType.ThirdBoat:
			costInfo.SetCosts(450, 6, 5, 5, 5);
			break;
		case BoatType.FourthBoat:
			costInfo.SetCosts(800, 10, 9, 7, 7);
			break;
		case BoatType.FifthBoat:
			costInfo.SetCosts(1200, 15, 12, 9, 9);
			break;
		case BoatType.SixthBoat:
			costInfo.SetCosts(1500, 20, 15, 12, 12);
			break;
		case BoatType.SeventhBoat:
			costInfo.SetCosts(1850, 25, 20, 15, 16);
			break;
		case BoatType.EightBoat:
			costInfo.SetCosts(2500, 30, 24, 18, 20);
			break;
		case BoatType.NinthBoat:
			costInfo.SetCosts(3000, 34, 27, 21, 23);
			break;
		case BoatType.TenthBoat:
			costInfo.SetCosts(3400, 37, 30, 24, 26);
			break;
		case BoatType.EleventhBoat:
			costInfo.SetCosts(3800, 41, 33, 26, 28);
			break;
		case BoatType.TwelfthBoat:
			costInfo.SetCosts(4300, 45, 36, 28, 30);
			break;
		case BoatType.ThirteenthBoat_Hydra:
			costInfo.SetCosts(4900, 48, 38, 29, 33);
			break;
		case BoatType.FourteenthBoat_Griffin:
			costInfo.SetCosts(5500, 50, 40, 30, 35);
			break;
		case BoatType.BlackHand:
			costInfo.SetCosts(15, 10, 5, 5, 5);
			break;
		}
		return costInfo;
	}

	internal static int GetMaximumSeatsForThisBoat(BoatType boattype)
	{
		int result = 0;
		switch (boattype)
		{
		case BoatType.BasicStartingBoat:
			result = 2;
			break;
		case BoatType.SecondBoat:
			result = 3;
			break;
		case BoatType.ThirdBoat:
			result = 4;
			break;
		case BoatType.FourthBoat:
			result = 5;
			break;
		case BoatType.FifthBoat:
			result = 6;
			break;
		case BoatType.SixthBoat:
			result = 7;
			break;
		case BoatType.SeventhBoat:
			result = 8;
			break;
		case BoatType.EightBoat:
			result = 9;
			break;
		case BoatType.NinthBoat:
			result = 10;
			break;
		case BoatType.TenthBoat:
			result = 11;
			break;
		case BoatType.EleventhBoat:
			result = 12;
			break;
		case BoatType.TwelfthBoat:
			result = 13;
			break;
		case BoatType.ThirteenthBoat_Hydra:
			result = 14;
			break;
		case BoatType.FourteenthBoat_Griffin:
			result = 15;
			break;
		}
		return result;
	}
}
