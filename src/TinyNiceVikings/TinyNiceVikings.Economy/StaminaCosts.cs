namespace TinyNiceVikings.Economy;

internal class StaminaCosts
{
	internal static int StartingStamina = 5;

	public int GetCostForPlay(bool IsLandBattle, int TownIndex, int Wave)
	{
		int num = 1;
		num = ((TownIndex < 10) ? 1 : ((TownIndex >= 18) ? 3 : 2));
		if (Wave != 0)
		{
			num += Wave + 2;
		}
		if (num > 10)
		{
			num = 10;
		}
		return num;
	}

	public void StminaLevel()
	{
	}
}
