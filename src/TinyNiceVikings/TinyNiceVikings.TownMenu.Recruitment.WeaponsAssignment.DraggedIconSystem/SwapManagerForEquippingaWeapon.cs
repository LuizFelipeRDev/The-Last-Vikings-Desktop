using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.ActiveWeapons;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.WeaponsRack;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.DraggedIconSystem;

internal class SwapManagerForEquippingaWeapon
{
	private bool TargetDrawIsActive;

	private WeaponIconPacementFrame weaponplacementframe;

	internal static float DragDistanceTollerance = 250f;

	internal static bool CanPlaceInToActiveWeaponSlotNow;

	internal static int CurrentActiveWeaponSlotSelectedForPlacement;

	internal static int CurrentIndexForWeaponBeingDragged;

	public SwapManagerForEquippingaWeapon()
	{
		CurrentIndexForWeaponBeingDragged = -1;
		CanPlaceInToActiveWeaponSlotNow = false;
		CurrentActiveWeaponSlotSelectedForPlacement = -1;
		weaponplacementframe = new WeaponIconPacementFrame(PlaceNotSwap: false);
	}

	public void UpdateSwpaManagerForEquippingaWeapon(ActiveWeaponIconsManager currentweaponsmanager, Vector2 CurrentDraggedIconLocation, Vector2 currentweaponsoffset, float DeltaTime, Player player)
	{
		TargetDrawIsActive = false;
		int Index = -1;
		GetClosestActiveWeaponsSlot(currentweaponsmanager, ref Index, currentweaponsoffset, CurrentDraggedIconLocation, out var ShortestLength);
		if (ShortestLength < DragDistanceTollerance && Index != -1)
		{
			TargetDrawIsActive = true;
			CanPlaceInToActiveWeaponSlotNow = true;
			CurrentActiveWeaponSlotSelectedForPlacement = Index;
			weaponplacementframe.SetLocationAndType(currentweaponsmanager.weaponsiconswithstats[Index].vLocation + currentweaponsoffset, currentweaponsmanager.weaponsiconswithstats[Index], Index, player);
		}
		else
		{
			CanPlaceInToActiveWeaponSlotNow = false;
			CurrentActiveWeaponSlotSelectedForPlacement = -1;
		}
		weaponplacementframe.UpdateWeaponIconPacementFrame(DeltaTime);
	}

	internal static void GetClosestActiveWeaponsSlot(ActiveWeaponIconsManager currentweaponsmanager, ref int Index, Vector2 currentweaponsoffset, Vector2 CurrentDraggedIconLocation, out float ShortestLength)
	{
		ShortestLength = 1024f;
		for (int i = 0; i < currentweaponsmanager.weaponsiconswithstats.Count; i++)
		{
			float num = Math.Abs((currentweaponsmanager.weaponsiconswithstats[i].vLocation + currentweaponsoffset - CurrentDraggedIconLocation).Length());
			if (num < ShortestLength)
			{
				ShortestLength = num;
				Index = i;
			}
		}
	}

	public void DrawSwpaManagerForEquippingaWeapon(SpriteBatch pointspritebatch)
	{
		if (TargetDrawIsActive)
		{
			weaponplacementframe.DrawWeaponIconPacementFrame(pointspritebatch);
		}
	}
}
