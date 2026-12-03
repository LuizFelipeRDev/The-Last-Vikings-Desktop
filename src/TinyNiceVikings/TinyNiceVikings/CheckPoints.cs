namespace TinyNiceVikings;

internal class CheckPoints
{
	internal static bool IsThisAcheckPoint(int TownIndex, int Wave)
	{
		bool result = false;
		if (Wave == 0 && TownIndex == 0)
		{
			result = true;
		}
		else if (TownIndex == 24)
		{
			result = true;
		}
		else if (Wave == 0 && TownIndex < 5)
		{
			result = true;
		}
		else if (Wave == 0 && TownIndex == 5)
		{
			result = true;
		}
		else if (Wave == 0 && TownIndex < 10 && TownIndex % 2 == 0)
		{
			result = true;
		}
		else if (Wave == 0 && TownIndex == 12)
		{
			result = true;
		}
		else if (Wave == 0 && TownIndex == 2)
		{
			result = true;
		}
		else if (TownIndex % 5 == 4)
		{
			result = true;
		}
		if (Wave == 0)
		{
			if (TownIndex == 9)
			{
				result = false;
			}
			if (TownIndex == 10)
			{
				result = true;
			}
			if (TownIndex != 11)
			{
			}
		}
		return result;
	}
}
