using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.ActiveWeapons;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.WeaponsRack;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.DraggedIconSystem;

internal class SwapManagerForUnEquipingAWeapon
{
	internal static bool CanSwapThisWeaponWithAnotherSlot;

	internal static int CurrentActiveWeaponSlotSelectedForPlacement;

	internal static int SlotToSwapWith;

	private bool TargetDrawIsActive;

	private WeaponIconPacementFrame weaponplacementframe;

	public SwapManagerForUnEquipingAWeapon(int SelectedSlotForDrag)
	{
		SlotToSwapWith = -1;
		CanSwapThisWeaponWithAnotherSlot = false;
		CurrentActiveWeaponSlotSelectedForPlacement = SelectedSlotForDrag;
		SwapManagerForEquippingaWeapon.CanPlaceInToActiveWeaponSlotNow = false;
		SwapManagerForEquippingaWeapon.CurrentActiveWeaponSlotSelectedForPlacement = -1;
		weaponplacementframe = new WeaponIconPacementFrame(PlaceNotSwap: false);
	}

	public void UpdateSwapManagerForUnEquipingAWeapon(ActiveWeaponIconsManager currentweaponsmanager, float DeltaTime, Vector2 CurrentDraggedIconLocation, Vector2 currentweaponsoffset, Player player)
	{
		int Index = -1;
		SwapManagerForEquippingaWeapon.GetClosestActiveWeaponsSlot(currentweaponsmanager, ref Index, new Vector2(0f, 0f), currentweaponsoffset, out var ShortestLength);
		if (ShortestLength < SwapManagerForEquippingaWeapon.DragDistanceTollerance && Index != -1 && Index != CurrentActiveWeaponSlotSelectedForPlacement)
		{
			bool flag = false;
			TargetDrawIsActive = true;
			SlotToSwapWith = Index;
			weaponplacementframe.SetLocationAndType(currentweaponsmanager.weaponsiconswithstats[Index].vLocation + CurrentDraggedIconLocation, currentweaponsmanager.weaponsiconswithstats[Index], Index, player);
		}
		else
		{
			TargetDrawIsActive = false;
			Index = -1;
			SlotToSwapWith = -1;
		}
		if (TargetDrawIsActive)
		{
			weaponplacementframe.UpdateWeaponIconPacementFrame(DeltaTime);
		}
	}

	public void DrawSwapManagerForUnEquipingAWeapon(SpriteBatch pointspriteBatch)
	{
		if (TargetDrawIsActive)
		{
			weaponplacementframe.DrawWeaponIconPacementFrame(pointspriteBatch);
		}
	}
}
