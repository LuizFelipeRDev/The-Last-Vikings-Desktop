using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Economy;

internal class WeaponMergePercentages
{
	internal static int MergeMaxSuccessRate = 75;

	internal static Weapon MWeaponTypeToMerge;

	internal static int CurrentLevelOfWeapon;

	internal static int GetWeaponBaseCost(Weapon weapon, int Level)
	{
		return GetCostForThisPercent(20, Level);
	}

	internal static int GetCostForThisPercent(int Percent, int CurrentLevelWeapon)
	{
		CurrentLevelWeapon++;
		int num = CurrentLevelWeapon * 100;
		int num2 = 25;
		switch (CurrentLevelWeapon)
		{
		case 1:
			num2 = 10;
			break;
		case 2:
			num2 = 15;
			break;
		case 3:
			num2 = 25;
			break;
		case 4:
			num2 = 50;
			break;
		case 5:
			num2 = 75;
			break;
		}
		num += (Percent - 20) * num2;
		return num + 100;
	}

	internal static int GetCostForThisPercent(int Percent)
	{
		return GetCostForThisPercent(Percent, CurrentLevelOfWeapon);
	}
}
