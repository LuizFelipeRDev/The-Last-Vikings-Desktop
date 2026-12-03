namespace TinyNiceVikings;

internal enum TryToAssignWeaponResult
{
	WeapponCanBePlacedInThisSlot_AsItIsEmpty,
	WeapinCanBeSwappedWithOneInSlot,
	WeapinCanBeSwappedWithOneInSlot_WeaponInSlotIsDestroyed,
	CannotBePlacedOrSwapped_AnotherSlotHasSameWeapon,
	CanBeMerged,
	CanUnnassignWeapon,
	UnnasiginWeapon_WeaponIsBroken,
	CannotBePlaced_UnknownError,
	BringUpWeaponInfo,
	SellWeapon,
	WeaponIsAtMaxLevel,
	None
}
