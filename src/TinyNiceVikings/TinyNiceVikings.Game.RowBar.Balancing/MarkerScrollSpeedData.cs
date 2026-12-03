using TinyNiceVikings.Boats;

namespace TinyNiceVikings.Game.RowBar.Balancing;

internal class MarkerScrollSpeedData
{
	internal static void GetScrollSpeed(BoatType boattype, ref float DefaultSpeed, ref float MaxSpeed, ref float SpeedIncrement)
	{
		switch (boattype)
		{
		case BoatType.BasicStartingBoat:
			DefaultSpeed = 250f;
			SpeedIncrement = 10f;
			MaxSpeed = 350f;
			break;
		case BoatType.SecondBoat:
			DefaultSpeed = 250f;
			SpeedIncrement = 13f;
			MaxSpeed = 400f;
			break;
		case BoatType.ThirdBoat:
			DefaultSpeed = 250f;
			SpeedIncrement = 18f;
			MaxSpeed = 450f;
			break;
		case BoatType.FourthBoat:
			DefaultSpeed = 250f;
			SpeedIncrement = 20f;
			MaxSpeed = 480f;
			break;
		case BoatType.FifthBoat:
			DefaultSpeed = 250f;
			SpeedIncrement = 25f;
			MaxSpeed = 500f;
			break;
		case BoatType.SixthBoat:
			DefaultSpeed = 250f;
			SpeedIncrement = 28f;
			MaxSpeed = 530f;
			break;
		case BoatType.SeventhBoat:
			DefaultSpeed = 250f;
			SpeedIncrement = 30f;
			MaxSpeed = 560f;
			break;
		case BoatType.EightBoat:
			DefaultSpeed = 250f;
			SpeedIncrement = 32f;
			MaxSpeed = 590f;
			break;
		case BoatType.NinthBoat:
			DefaultSpeed = 250f;
			SpeedIncrement = 32f;
			MaxSpeed = 590f;
			break;
		case BoatType.TenthBoat:
			DefaultSpeed = 250f;
			SpeedIncrement = 32f;
			MaxSpeed = 590f;
			break;
		case BoatType.EleventhBoat:
			DefaultSpeed = 250f;
			SpeedIncrement = 32f;
			MaxSpeed = 590f;
			break;
		case BoatType.TwelfthBoat:
			DefaultSpeed = 250f;
			SpeedIncrement = 32f;
			MaxSpeed = 590f;
			break;
		case BoatType.ThirteenthBoat_Hydra:
			DefaultSpeed = 250f;
			SpeedIncrement = 38f;
			MaxSpeed = 680f;
			break;
		case BoatType.FourteenthBoat_Griffin:
			DefaultSpeed = 250f;
			SpeedIncrement = 40f;
			MaxSpeed = 700f;
			break;
		}
	}

	internal static float GetMaximumScrollSpeedMultiplier(BoatType boattype)
	{
		float result = 1.5f;
		switch (boattype)
		{
		case BoatType.BasicStartingBoat:
			result = 1.5f;
			break;
		case BoatType.SecondBoat:
			result = 2f;
			break;
		case BoatType.ThirdBoat:
			result = 2f;
			break;
		case BoatType.FourthBoat:
			result = 2.5f;
			break;
		case BoatType.FifthBoat:
			result = 3f;
			break;
		case BoatType.SixthBoat:
			result = 4.5f;
			break;
		case BoatType.SeventhBoat:
			result = 5.5f;
			break;
		case BoatType.EightBoat:
			result = 5.5f;
			break;
		case BoatType.NinthBoat:
			result = 5.5f;
			break;
		case BoatType.TenthBoat:
			result = 5.5f;
			break;
		case BoatType.EleventhBoat:
			result = 5.5f;
			break;
		case BoatType.TwelfthBoat:
			result = 5.5f;
			break;
		case BoatType.ThirteenthBoat_Hydra:
			result = 5.5f;
			break;
		case BoatType.FourteenthBoat_Griffin:
			result = 6f;
			break;
		}
		return result;
	}
}
