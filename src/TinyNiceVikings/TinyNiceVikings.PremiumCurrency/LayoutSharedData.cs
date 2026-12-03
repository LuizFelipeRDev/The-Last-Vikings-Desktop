using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.PremiumCurrency;

internal class LayoutSharedData
{
	public static int hacksilverToSpend = 0;

	public static int goldToSpend = 0;

	public static int goldToBeReceived = 0;

	public static Weapon weaponRef;

	public static int equipmentSlotIndex_ID = 0;

	public static int weaponMergeSuccessRate = 0;

	public static int hacksilverToBePurchased = 0;

	public static string realmoneyToBeSpent = "0";

	public static void PrepareEquipmentLayoutData(Weapon weapon)
	{
		weaponRef = weapon;
	}
}
