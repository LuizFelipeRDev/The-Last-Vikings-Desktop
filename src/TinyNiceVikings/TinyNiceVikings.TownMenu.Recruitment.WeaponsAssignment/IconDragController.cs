using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons.EquipedWeapons;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.ActiveWeapons;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.DraggedIconSystem;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.DraggedIconSystem.PopUpMessage;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;

internal class IconDragController
{
	public bool IsDraggingIconHorizontally;

	private bool LockedToVertical;

	public DraggedIconManager draggediconmanager;

	public TryToAssignWeaponResult CurrentDragResult;

	public bool ConfirmDialogueActive;

	internal static bool WepaonSwapPopUpIsActive;

	private PopUpMessageHandler popupmessagehandler;

	public IconDragController()
	{
		IsDraggingIconHorizontally = false;
		LockedToVertical = false;
		draggediconmanager = new DraggedIconManager();
		CurrentDragResult = TryToAssignWeaponResult.None;
		ConfirmDialogueActive = false;
		WepaonSwapPopUpIsActive = false;
	}

	public void MakeNewPopUpMessage(TryToAssignWeaponResult Activeweapon_tappresult, Player player)
	{
		if (Activeweapon_tappresult == TryToAssignWeaponResult.BringUpWeaponInfo)
		{
			popupmessagehandler = new PopUpMessageHandler(Activeweapon_tappresult, player, ActiveWeaponIconsManager.weapontypetapped);
			WepaonSwapPopUpIsActive = true;
		}
	}

	public void UpdateIconDragController(TouchInput touchinput, WeaponsRackManager weaponsrackmanager, ActiveWeaponIconsManager currentweaponsmanager, Vector2 weaponsrackOffset, Vector2 currentweaponsoffset, float DeltaTime, Player player)
	{
		if (WepaonSwapPopUpIsActive)
		{
			IsDraggingIconHorizontally = true;
			if (popupmessagehandler.UpdatePopUpMessageHandler(touchinput, DeltaTime, out var PlacemantWasMade_NotCancelled))
			{
				if (PlacemantWasMade_NotCancelled)
				{
				}
				DectivateDrags(weaponsrackmanager, currentweaponsmanager);
				WepaonSwapPopUpIsActive = false;
				IsDraggingIconHorizontally = false;
			}
		}
		else
		{
			if (PremiumCurrencyManager.PremiumOverlayactive)
			{
				return;
			}
			if (!IsDraggingIconHorizontally)
			{
				if (touchinput.DragActive)
				{
					if (!LockedToVertical && touchinput.DragVector.Length() > 10f && !LockedToVertical && !IsDraggingIconHorizontally)
					{
						if ((Math.Abs(touchinput.TouchStartLocation.X - touchinput.TouchLocation.X) > Math.Abs(touchinput.TouchStartLocation.Y - touchinput.TouchLocation.Y) && weaponsrackmanager.IsTryingToDrag) || currentweaponsmanager.IsTryingToDrag)
						{
							IsDraggingIconHorizontally = true;
							draggediconmanager.SetNewIconDrag(weaponsrackmanager, currentweaponsmanager, weaponsrackOffset, currentweaponsoffset, touchinput, player);
						}
						else if (touchinput.DragVector.Length() > 70f)
						{
							LockedToVertical = true;
						}
					}
				}
				else
				{
					LockedToVertical = false;
				}
			}
			else if (!touchinput.DragActive)
			{
				LockedToVertical = false;
				if (IsDraggingIconHorizontally)
				{
					IsDraggingIconHorizontally = false;
					if (!draggediconmanager.DraggingFromUnequippedWeaponsFrame)
					{
						CurrentDragResult = player.inventory.weaponsInventory.TryToSwapThisACtiveWeaponWithAnotherActiveSlot(SwapManagerForUnEquipingAWeapon.CurrentActiveWeaponSlotSelectedForPlacement, SwapManagerForUnEquipingAWeapon.SlotToSwapWith, player);
						if (CurrentDragResult == TryToAssignWeaponResult.WeapinCanBeSwappedWithOneInSlot_WeaponInSlotIsDestroyed)
						{
							popupmessagehandler = new PopUpMessageHandler(CurrentDragResult, player, (Weapon)player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[SwapManagerForUnEquipingAWeapon.CurrentActiveWeaponSlotSelectedForPlacement].X);
							WepaonSwapPopUpIsActive = true;
						}
						else if (CurrentDragResult == TryToAssignWeaponResult.WeapinCanBeSwappedWithOneInSlot && draggediconmanager.ExtraDragOffset.Length() > 100f && SwapManagerForUnEquipingAWeapon.CurrentActiveWeaponSlotSelectedForPlacement > -1)
						{
							bool flag = true;
							player.inventory.weaponsInventory.UnnasignWeapon(SwapManagerForUnEquipingAWeapon.CurrentActiveWeaponSlotSelectedForPlacement, player);
						}
						weaponsrackmanager.ResetIcons(player, draggediconmanager.WeaponTrypeBeingDragged, ResetAll: true);
						currentweaponsmanager.ResetIcons(player);
					}
					else if (SwapManagerForEquippingaWeapon.CanPlaceInToActiveWeaponSlotNow && SwapManagerForEquippingaWeapon.CurrentActiveWeaponSlotSelectedForPlacement > -1)
					{
						CurrentDragResult = player.inventory.weaponsInventory.CanWeaponBePlaced(SwapManagerForEquippingaWeapon.CurrentActiveWeaponSlotSelectedForPlacement, draggediconmanager.WeaponTrypeBeingDragged);
						if (CurrentDragResult == TryToAssignWeaponResult.WeapponCanBePlacedInThisSlot_AsItIsEmpty || CurrentDragResult == TryToAssignWeaponResult.WeapinCanBeSwappedWithOneInSlot)
						{
							player.inventory.weaponsInventory.AssignWepon(SwapManagerForEquippingaWeapon.CurrentActiveWeaponSlotSelectedForPlacement, CurrentDragResult, draggediconmanager.WeaponTrypeBeingDragged, player);
							currentweaponsmanager.ResetIcons(player);
							weaponsrackmanager.ResetIcons(player, draggediconmanager.WeaponTrypeBeingDragged, ResetAll: true);
							DectivateDrags(weaponsrackmanager, currentweaponsmanager);
						}
						else if (CurrentDragResult != TryToAssignWeaponResult.None)
						{
							if (player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[SwapManagerForEquippingaWeapon.CurrentActiveWeaponSlotSelectedForPlacement].X < 0)
							{
							}
							popupmessagehandler = new PopUpMessageHandler(CurrentDragResult, player, (Weapon)player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[SwapManagerForEquippingaWeapon.CurrentActiveWeaponSlotSelectedForPlacement].X);
							WepaonSwapPopUpIsActive = true;
							WepaonSwapPopUpIsActive = false;
						}
						SwapManagerForEquippingaWeapon.CanPlaceInToActiveWeaponSlotNow = false;
						SwapManagerForEquippingaWeapon.CurrentActiveWeaponSlotSelectedForPlacement = -1;
					}
					else
					{
						DectivateDrags(weaponsrackmanager, currentweaponsmanager);
					}
				}
			}
			draggediconmanager.UpdateDraggedIconManager(weaponsrackmanager, currentweaponsmanager, touchinput, DeltaTime, player);
		}
	}

	private void DectivateDrags(WeaponsRackManager weaponsrackmanager, ActiveWeaponIconsManager currentweaponsmanager)
	{
		weaponsrackmanager.IsTryingToDrag = false;
		weaponsrackmanager.IndexOfDraggedIcon = -1;
		currentweaponsmanager.IsTryingToDrag = false;
		currentweaponsmanager.IndexOfDraggedIcon = -1;
	}

	public void DrawIconDragController(SpriteBatch pointspritebatch)
	{
		draggediconmanager.DrawDragIconManager(pointspritebatch);
		if (WepaonSwapPopUpIsActive)
		{
			popupmessagehandler.DrawPopUpMessageHandler(pointspritebatch);
		}
	}
}
