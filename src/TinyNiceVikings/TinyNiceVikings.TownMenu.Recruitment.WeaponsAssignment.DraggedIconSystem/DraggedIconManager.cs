using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons.EquipedWeapons;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.ActiveWeapons;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.DraggedIconSystem;

internal class DraggedIconManager
{
	private Vector2 BaseOffset;

	private WeaponIconWithStats currentlyheldIcon;

	public bool DraggingFromUnequippedWeaponsFrame;

	public bool DraggingAnIconNow;

	public Vector2 ExtraDragOffset;

	private Vector2 weaponsrackOffset;

	private Vector2 currentweaponsoffset;

	private SwapManagerForEquippingaWeapon swapmanagerforequiping;

	private SwapManagerForUnEquipingAWeapon swapmanagerforUNEQUIP;

	public Weapon WeaponTrypeBeingDragged;

	public void SetNewIconDrag(WeaponsRackManager weaponsrackmanager, ActiveWeaponIconsManager currentweaponsmanager, Vector2 _weaponsrackOffset, Vector2 _currentweaponsoffset, TouchInput touchinput, Player player)
	{
		if (DraggingAnIconNow)
		{
			return;
		}
		if (weaponsrackmanager.IsTryingToDrag)
		{
			WeaponTrypeBeingDragged = (Weapon)weaponsrackmanager.weaponsreserve.weaponicons[weaponsrackmanager.IndexOfDraggedIcon].weaponimage.WeaponIndex;
			weaponsrackOffset = _weaponsrackOffset;
			currentweaponsoffset = _currentweaponsoffset;
			DraggingFromUnequippedWeaponsFrame = true;
			swapmanagerforequiping = new SwapManagerForEquippingaWeapon();
			currentlyheldIcon = weaponsrackmanager.weaponsreserve.weaponicons[weaponsrackmanager.IndexOfDraggedIcon];
			BaseOffset = weaponsrackOffset;
			DraggingAnIconNow = true;
			weaponsrackmanager.weaponsreserve.weaponicons[weaponsrackmanager.IndexOfDraggedIcon].UsingNewWeaponFoundIcon = false;
			player.inventory.weaponsInventory.WeaponInventoryStatus[weaponsrackmanager.weaponsreserve.weaponicons[weaponsrackmanager.IndexOfDraggedIcon].weaponimage.WeaponIndex].IsNew = false;
			if (player.inventory.weaponsInventory.WeaponInventoryStatus[weaponsrackmanager.weaponsreserve.weaponicons[weaponsrackmanager.IndexOfDraggedIcon].weaponimage.WeaponIndex].IsCurrentlyInUse)
			{
				ActiveWeaponIconsManager.SetMergeIconToGreen_ForMerge = true;
				ActiveWeaponIconsManager.IconToMergerWeaponIndex = (int)WeaponTrypeBeingDragged;
			}
			SwapManagerForEquippingaWeapon.CurrentIndexForWeaponBeingDragged = (int)WeaponTrypeBeingDragged;
		}
		else if (currentweaponsmanager.IndexOfDraggedIcon > -1)
		{
			currentweaponsoffset = _currentweaponsoffset;
			WeaponTrypeBeingDragged = (Weapon)currentweaponsmanager.weaponsiconswithstats[currentweaponsmanager.IndexOfDraggedIcon].weaponimage.WeaponIndex;
			currentlyheldIcon = currentweaponsmanager.weaponsiconswithstats[currentweaponsmanager.IndexOfDraggedIcon];
			currentweaponsmanager.weaponsiconswithstats[currentweaponsmanager.IndexOfDraggedIcon].UsingNewWeaponFoundIcon = false;
			DraggingFromUnequippedWeaponsFrame = false;
			BaseOffset = currentweaponsmanager.BaseOffsetForIconsOnEquippedMenu;
			weaponsrackOffset = Vector2.Zero;
			DraggingAnIconNow = true;
			player.inventory.weaponsInventory.WeaponInventoryStatus[currentweaponsmanager.weaponsiconswithstats[currentweaponsmanager.IndexOfDraggedIcon].weaponimage.WeaponIndex].IsNew = false;
			swapmanagerforUNEQUIP = new SwapManagerForUnEquipingAWeapon(currentweaponsmanager.IndexOfDraggedIcon);
			SwapManagerForEquippingaWeapon.CurrentIndexForWeaponBeingDragged = (int)WeaponTrypeBeingDragged;
		}
		ExtraDragOffset = touchinput.DragVector;
	}

	public void UpdateDraggedIconManager(WeaponsRackManager weaponsrackmanager, ActiveWeaponIconsManager currentweaponsmanager, TouchInput touchinput, float DeltaTime, Player player)
	{
		if (!IconDragController.WepaonSwapPopUpIsActive && DraggingAnIconNow)
		{
			if (touchinput.TouchLocation.X < 0f)
			{
				DraggingAnIconNow = false;
				currentweaponsmanager.DeactivateGreen(weaponsrackmanager.IndexOfDraggedIcon);
			}
			ExtraDragOffset = touchinput.DragVector;
			if (DraggingFromUnequippedWeaponsFrame)
			{
				swapmanagerforequiping.UpdateSwpaManagerForEquippingaWeapon(currentweaponsmanager, ExtraDragOffset + currentlyheldIcon.vLocation + BaseOffset, currentweaponsoffset, DeltaTime, player);
			}
			else
			{
				swapmanagerforUNEQUIP.UpdateSwapManagerForUnEquipingAWeapon(currentweaponsmanager, DeltaTime, currentweaponsoffset, ExtraDragOffset + currentlyheldIcon.vLocation + BaseOffset, player);
			}
		}
	}

	public void DrawDragIconManager(SpriteBatch pointspritebatch)
	{
		if (DraggingAnIconNow)
		{
			if (DraggingFromUnequippedWeaponsFrame)
			{
				swapmanagerforequiping.DrawSwpaManagerForEquippingaWeapon(pointspritebatch);
			}
			else
			{
				swapmanagerforUNEQUIP.DrawSwapManagerForUnEquipingAWeapon(pointspritebatch);
			}
			currentlyheldIcon.DrawWeaponIconWithStats(pointspritebatch, BaseOffset + ExtraDragOffset, BlockingDragBecauseIconIsBeingDragged: false, IsDrawnByDragHandler: true);
		}
	}
}
