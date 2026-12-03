using GooglePlayServices;
using TinyNiceVikings.Boats;

namespace TinyNiceVikings.Annalytics.gpgs;

internal class GpgsMain
{
	internal static void PlayerPurchasedNewBoat(BoatType boatpurchased)
	{
		SubmitGPGS_Event("CgkI6q2495EREAIQQg", 1);
		switch (boatpurchased)
		{
		case BoatType.SecondBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQNA", 1);
			break;
		case BoatType.ThirdBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQNQ", 1);
			break;
		case BoatType.FourthBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQNg", 1);
			break;
		case BoatType.FifthBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQNw", 1);
			break;
		case BoatType.SixthBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQOA", 1);
			break;
		case BoatType.SeventhBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQOQ", 1);
			break;
		case BoatType.EightBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQOg", 1);
			break;
		case BoatType.NinthBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQOw", 1);
			break;
		case BoatType.TenthBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQPA", 1);
			break;
		case BoatType.EleventhBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQPQ", 1);
			break;
		case BoatType.TwelfthBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQPg", 1);
			break;
		case BoatType.ThirteenthBoat_Hydra:
			SubmitGPGS_Event("CgkI6q2495EREAIQPw", 1);
			break;
		case BoatType.FourteenthBoat_Griffin:
			SubmitGPGS_Event("CgkI6q2495EREAIQQA", 1);
			break;
		}
	}

	internal static void PlayerPurchasedNewSeat(BoatType boat_SeatPurchasedFor)
	{
		SubmitGPGS_Event("CgkI6q2495EREAIQQQ", 1);
		switch (boat_SeatPurchasedFor)
		{
		case BoatType.BasicStartingBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQJg", 1);
			break;
		case BoatType.SecondBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQJw", 1);
			break;
		case BoatType.ThirdBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQKA", 1);
			break;
		case BoatType.FourthBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQKQ", 1);
			break;
		case BoatType.FifthBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQKg", 1);
			break;
		case BoatType.SixthBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQKw", 1);
			break;
		case BoatType.SeventhBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQLA", 1);
			break;
		case BoatType.EightBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQLQ", 1);
			break;
		case BoatType.NinthBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQLg", 1);
			break;
		case BoatType.TenthBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQLw", 1);
			break;
		case BoatType.EleventhBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQMA", 1);
			break;
		case BoatType.TwelfthBoat:
			SubmitGPGS_Event("CgkI6q2495EREAIQMQ", 1);
			break;
		case BoatType.ThirteenthBoat_Hydra:
			SubmitGPGS_Event("CgkI6q2495EREAIQMg", 1);
			break;
		case BoatType.FourteenthBoat_Griffin:
			SubmitGPGS_Event("CgkI6q2495EREAIQMw", 1);
			break;
		}
	}

	internal static void SubmitGPGS_Event(string _eventID, int _incrementAmount)
	{
		if (_incrementAmount > 0)
		{
			GooglePlayServicesManager.instance.SubmitEvent(_eventID, _incrementAmount);
		}
	}
}
