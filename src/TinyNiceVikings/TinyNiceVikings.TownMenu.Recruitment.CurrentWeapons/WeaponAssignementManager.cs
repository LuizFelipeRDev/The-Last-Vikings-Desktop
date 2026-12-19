using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Camera;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons.EquipedWeapons;
using TinyNiceVikings.TownMenu.Recruitment.Heroes;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.ActiveWeapons;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.WeaponsRack.ReservedWepaonsGrid;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;
using TinyNiceVikings.WeaponMergeReveal;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;

internal class WeaponAssignementManager
{
	private IconDragController icondragcontroller;

	private WeaponsRackManager inventory_weaponsrack;

	private CurrentWeaponsManager currentweaponsmanager;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	private Vector2 FranePosition;

	private SwapButton swapbutton;

	private SwapButton swapToHeroesbutton;

	private readonly List<KeyboardFocusTarget> focusTargets = new List<KeyboardFocusTarget>();

	private const float ReserveScrollPadding = 4f;

	// HeroViewFrame draws the base bar's rows 0-2 and 97-102 over the
	// reserve icons; only rows 3-96 are the transparent opening.
	private const float ReserveApertureTopSourceY = 3f;

	private const float ReserveApertureBottomSourceY = 97f;

	private const float ReserveBaseBarOffsetY = 18f;

	public bool SwitchingPage;

	internal static bool ResetIconsNow = false;

	public WeaponAssignementManager(Player player, float ParentScale, bool IsFirstRun)
	{
		icondragcontroller = new IconDragController();
		lerper = new LerpHandler_Float();
		FranePosition = new Vector2(83f, 237f) * ParentScale;
		currentweaponsmanager = new CurrentWeaponsManager(ParentScale, player);
		inventory_weaponsrack = new WeaponsRackManager(ParentScale, player, currentweaponsmanager.activeweaponsframe.vLocation, new Vector2(currentweaponsmanager.activeweaponsframe.DrawRect.Width, currentweaponsmanager.activeweaponsframe.DrawRect.Height) * currentweaponsmanager.activeweaponsframe.scale);
		swapbutton = new SwapButton(ParentScale);
		swapToHeroesbutton = new SwapButton(ParentScale, IsForWeaponShortcut: false, IsForHeroes: true);
		SwitchingPage = false;
		if (IsFirstRun)
		{
			SetUpForFirstScreenAccess();
		}
		else
		{
			BringBackOn(ForceReset: true);
		}
	}

	public void SetUpForFirstScreenAccess()
	{
		swapbutton.initializeonNewScreen();
		swapToHeroesbutton.initializeonNewScreen();
	}

	public void BringBackOn(bool ForceReset)
	{
		lerper.SetLerp(ForceReset, 1024f, 0f, 3f, ForceResetSpeed: true);
	}

	private void LerpOff()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, 1024f, 3f, ForceResetSpeed: true);
	}

	public bool UpdateWeaponAssignementManager(float DeltaTime, Player player, Vector2 MainOffset, out bool ActivateHint)
	{
		ActivateHint = false;
		if (WeaponMergeRevealManager.ResetCameraFromSHowingWeaponMergeNow)
		{
			WeaponMergeRevealManager.ResetCameraFromSHowingWeaponMergeNow = false;
			CameraManager.HardSetCameraPosition(WeaponMergeRevealManager.WorldPosition);
			inventory_weaponsrack.ResetIcons(player, Weapon.None, ResetAll: true);
		}
		if (ResetIconsNow)
		{
			inventory_weaponsrack.ResetIcons(player, Weapon.None, ResetAll: true);
		}
		if (!SwitchingPage)
		{
			icondragcontroller.UpdateIconDragController(player.player.touchinput, inventory_weaponsrack, currentweaponsmanager.activeweaponsframe.activeweaponmanager, MainOffset + inventory_weaponsrack.ExtraOffset + inventory_weaponsrack.dragcontroller.CurrentOffset, currentweaponsmanager.activeweaponsframe.activeweaponmanager.BaseOffsetForIconsOnEquippedMenu + (MainOffset - Offset), DeltaTime, player);
		}
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(lerper.Value, 0f);
		RegisterKeyboardFocus(player, MainOffset, Offset);
		inventory_weaponsrack.UpdateUnEquippedWeaponsManager(DeltaTime, Offset, swapbutton.vLocation.X, player.player.touchinput, icondragcontroller.IsDraggingIconHorizontally, MainOffset != Vector2.Zero, player);
		bool flag = swapbutton.UpdateSwapButton(Offset, player, DeltaTime);
		bool flag2 = swapToHeroesbutton.UpdateSwapButton(Offset, player, DeltaTime);
		currentweaponsmanager.UpdateWeaponsRackManager(DeltaTime, MainOffset - Offset, player.player.touchinput, icondragcontroller.IsDraggingIconHorizontally, out var tapweaponresult, player, inventory_weaponsrack, out ActivateHint);
		if (tapweaponresult != TryToAssignWeaponResult.None)
		{
			icondragcontroller.MakeNewPopUpMessage(tapweaponresult, player);
		}
		if ((flag || flag2) && !SwitchingPage)
		{
			if (flag)
			{
				RecruitmentOverlayManager.nextrecruitscreentype = RecruitButtonType.Recruit;
			}
			else
			{
				RecruitmentOverlayManager.nextrecruitscreentype = RecruitButtonType.Hero;
			}
			SwitchToOtherPage();
			player.player.touchinput.MultiTouchTapArray[0] = new Vector2(-1000f, -1000f);
		}
		if (SwitchingPage && lerper.Value > 900f)
		{
			result = true;
			SwitchingPage = false;
		}
		return result;
	}

	private void RegisterKeyboardFocus(Player player, Vector2 mainOffset, Vector2 pageOffset)
	{
		focusTargets.Clear();
		bool canFocus = !SwitchingPage && !icondragcontroller.IsDraggingIconHorizontally && !IconDragController.WepaonSwapPopUpIsActive && !icondragcontroller.ConfirmDialogueActive && !inventory_weaponsrack.IsTryingToDrag && !currentweaponsmanager.activeweaponsframe.activeweaponmanager.IsTryingToDrag && mainOffset.X == 0f && lerper.Value == 0f && inventory_weaponsrack.IsOffsetSettled && TownTutorialManager.activetowntutorial != ActiveTownTutorial.EquipWeapon && TownTutorialManager.activetowntutorial != ActiveTownTutorial.EquipHero_Seqyn_SeaBattle;
		if (canFocus)
		{
			Vector2 weaponOffset = mainOffset - pageOffset;
			AddActiveWeaponFocusTargets(weaponOffset, player);
			AddReserveWeaponFocusTargets(pageOffset, player);
			currentweaponsmanager.AddKeyboardFocusTargets(weaponOffset, focusTargets);
			swapbutton.AddKeyboardFocusTargets(focusTargets);
			swapToHeroesbutton.AddKeyboardFocusTargets(focusTargets);
		}
		KeyboardFocusManager.UpdatePanel("WeaponAssignment", player, focusTargets);
	}

	private void AddActiveWeaponFocusTargets(Vector2 weaponOffset, Player player)
	{
		ActiveWeaponIconsManager active = currentweaponsmanager.activeweaponsframe.activeweaponmanager;
		for (int i = 0; i < active.weaponsiconswithstats.Count; i++)
		{
			WeaponIconWithStats icon = active.weaponsiconswithstats[i];
			if (icon.weaponimage.WeaponIndex <= -1)
			{
				continue;
			}
			Vector2 center = weaponOffset + active.BaseOffsetForIconsOnEquippedMenu + icon.vLocation;
			Vector2 size = new Vector2((float)icon.weaponiconframe.DrawRect.Width * icon.weaponiconframe.scale, (float)icon.weaponiconframe.DrawRect.Height * icon.weaponiconframe.scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier);
			int slot = i;
			focusTargets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.MakeScreenRect(center, size), center, useReleaseTap: true, useMultiTouchTap: false, () => UnequipActiveWeapon(slot, player)));
		}
	}

	private void AddReserveWeaponFocusTargets(Vector2 pageOffset, Player player)
	{
		WeaponsInReserveManager reserve = inventory_weaponsrack.weaponsreserve;
		Vector2 reserveOffset = pageOffset + inventory_weaponsrack.ExtraOffset + inventory_weaponsrack.dragcontroller.CurrentOffset;
		HeroViewFrame frame = inventory_weaponsrack.weaponrackframe;
		Vector2 frameTopLeft = frame.vLocation + pageOffset + inventory_weaponsrack.ExtraOffset;
		Vector2 frameSize = new Vector2((float)frame.DrawRect.Width * frame.scale, 121f * frame.scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier);
		GetReserveAperture(frameTopLeft, frame, out float apertureTop, out float apertureBottom);
		for (int i = 0; i < reserve.weaponicons.Count; i++)
		{
			WeaponIconWithStats icon = reserve.weaponicons[i];
			int weaponIndex = icon.weaponimage.WeaponIndex;
			if (weaponIndex <= -1)
			{
				continue;
			}
			Vector2 center = reserveOffset + icon.vLocation;
			Vector2 size = new Vector2((float)icon.weaponiconframe.DrawRect.Width * icon.weaponiconframe.scale, (float)icon.weaponiconframe.DrawRect.Height * icon.weaponiconframe.scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier);
			int iconIndex = i;
			Weapon weapon = (Weapon)weaponIndex;
			KeyboardFocusTarget target = KeyboardFocusTarget.Tap(KeyboardFocusManager.MakeScreenRect(center, size), center, useReleaseTap: true, useMultiTouchTap: false, () => EquipReserveWeapon(weapon, player));
			target.IsVisible = IsReserveIconInFrame(center, size.Y, frameTopLeft, frameSize, apertureTop, apertureBottom);
			target.OnFocused = delegate
			{
				EnsureReserveIconVisible(iconIndex, pageOffset);
				RefreshReserveTarget(iconIndex, pageOffset, target);
			};
			focusTargets.Add(target);
		}
	}

	private static void GetReserveAperture(Vector2 frameTopLeft, HeroViewFrame frame, out float apertureTop, out float apertureBottom)
	{
		float baseBarTop = frameTopLeft.Y + ReserveBaseBarOffsetY * frame.scale * Sengine.ScreenRatioUpwardsMultiplier.Y;
		float sourcePixelHeight = frame.scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
		apertureTop = baseBarTop + ReserveApertureTopSourceY * sourcePixelHeight;
		apertureBottom = baseBarTop + ReserveApertureBottomSourceY * sourcePixelHeight;
	}

	private static bool IsReserveIconInFrame(Vector2 center, float iconHeight, Vector2 frameTopLeft, Vector2 frameSize, float apertureTop, float apertureBottom)
	{
		if (center.Y >= WeaponsInReserveManager.BottomOfZone || center.Y >= Sengine.ReferenceScreenRes.Y - 150f || center.Y <= 100f - (1f - Sengine.ScreenRationReductionMultiplier.Y) * 400f)
		{
			return false;
		}
		float iconTop = center.Y - iconHeight * 0.5f;
		float iconBottom = center.Y + iconHeight * 0.5f;
		return center.X > frameTopLeft.X && center.X < frameTopLeft.X + frameSize.X && iconBottom > apertureTop && iconTop < apertureBottom;
	}

	private void EnsureReserveIconVisible(int iconIndex, Vector2 pageOffset)
	{
		WeaponsInReserveManager reserve = inventory_weaponsrack.weaponsreserve;
		if (iconIndex < 0 || iconIndex >= reserve.weaponicons.Count)
		{
			return;
		}
		HeroViewFrame frame = inventory_weaponsrack.weaponrackframe;
		Vector2 frameTopLeft = frame.vLocation + pageOffset + inventory_weaponsrack.ExtraOffset;
		GetReserveAperture(frameTopLeft, frame, out float apertureTop, out float apertureBottom);
		WeaponIconWithStats icon = reserve.weaponicons[iconIndex];
		float iconHeight = (float)icon.weaponiconframe.DrawRect.Height * icon.weaponiconframe.scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
		float minCenterY = apertureTop + iconHeight * 0.5f + ReserveScrollPadding;
		float maxCenterY = apertureBottom - iconHeight * 0.5f - ReserveScrollPadding;
		if (maxCenterY < minCenterY)
		{
			float apertureCenterY = (apertureTop + apertureBottom) * 0.5f;
			minCenterY = apertureCenterY;
			maxCenterY = apertureCenterY;
		}
		float scrollY = inventory_weaponsrack.dragcontroller.CurrentOffset.Y;
		float centerY = pageOffset.Y + inventory_weaponsrack.ExtraOffset.Y + scrollY + icon.vLocation.Y;
		float targetScrollY = scrollY;
		if (centerY < minCenterY)
		{
			targetScrollY += minCenterY - centerY;
		}
		else if (centerY > maxCenterY)
		{
			targetScrollY -= centerY - maxCenterY;
		}
		else
		{
			return;
		}
		inventory_weaponsrack.dragcontroller.SetScrollOffsetY(targetScrollY);
	}

	private void RefreshReserveTarget(int iconIndex, Vector2 pageOffset, KeyboardFocusTarget target)
	{
		WeaponsInReserveManager reserve = inventory_weaponsrack.weaponsreserve;
		if (target == null || iconIndex < 0 || iconIndex >= reserve.weaponicons.Count)
		{
			return;
		}
		WeaponIconWithStats icon = reserve.weaponicons[iconIndex];
		Vector2 center = pageOffset + inventory_weaponsrack.ExtraOffset + inventory_weaponsrack.dragcontroller.CurrentOffset + icon.vLocation;
		Vector2 size = new Vector2((float)icon.weaponiconframe.DrawRect.Width * icon.weaponiconframe.scale, (float)icon.weaponiconframe.DrawRect.Height * icon.weaponiconframe.scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier);
		target.Bounds = KeyboardFocusManager.MakeScreenRect(center, size);
		target.TapPoint = center;
	}

	private void UnequipActiveWeapon(int slotIndex, Player player)
	{
		if (slotIndex < 0 || slotIndex >= player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes.Count || player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[slotIndex].X <= -1)
		{
			return;
		}
		player.inventory.weaponsInventory.UnnasignWeapon(slotIndex, player);
		RefreshWeaponIcons(player);
	}

	private void EquipReserveWeapon(Weapon weapon, Player player)
	{
		int weaponIndex = (int)weapon;
		if (weaponIndex <= -1 || player.inventory.weaponsInventory.WeaponInventoryStatus[weaponIndex].NumberHeldInReserve <= 0)
		{
			return;
		}
		for (int i = 0; i < player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes.Count; i++)
		{
			if (player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[i].X != -1)
			{
				continue;
			}
			if (player.inventory.weaponsInventory.CanWeaponBePlaced(i, weapon) != TryToAssignWeaponResult.WeapponCanBePlacedInThisSlot_AsItIsEmpty)
			{
				continue;
			}
			player.inventory.weaponsInventory.AssignWepon(i, TryToAssignWeaponResult.WeapponCanBePlacedInThisSlot_AsItIsEmpty, weapon, player);
			RefreshWeaponIcons(player);
			return;
		}
	}

	private void RefreshWeaponIcons(Player player)
	{
		currentweaponsmanager.activeweaponsframe.activeweaponmanager.ResetIcons(player);
		inventory_weaponsrack.ResetIcons(player, Weapon.None, ResetAll: true);
		player.SaveThisPlayer();
	}

	private void SwitchToOtherPage()
	{
		if (!SwitchingPage)
		{
			SwitchingPage = true;
			LerpOff();
		}
	}

	public void PlayerIniatedExitBackToTown()
	{
		swapbutton.LerpOffFinalExit();
		swapToHeroesbutton.LerpOffFinalExit();
	}

	public void PreFrameDrawWeaponAssignmentManager(SpriteBatch pointspritebatch, Vector2 MainOffset)
	{
		inventory_weaponsrack.PreDrawUnEquippedWeaponsManager(pointspritebatch, MainOffset, icondragcontroller.draggediconmanager.DraggingAnIconNow);
		currentweaponsmanager.PreDrawWeaponsRackManager(pointspritebatch, MainOffset - Offset, icondragcontroller.draggediconmanager.DraggingAnIconNow);
	}

	public void DrawWeaponAssignementManager(SpriteBatch pointspritebatch, Vector2 MainOffset)
	{
		inventory_weaponsrack.DrawUnEquippedWeaponsManager(pointspritebatch, MainOffset, icondragcontroller.draggediconmanager.DraggingAnIconNow);
		currentweaponsmanager.DrawWeaponsRackManager(pointspritebatch, MainOffset - Offset, icondragcontroller.draggediconmanager.DraggingAnIconNow);
		swapbutton.DrawSwapButton(pointspritebatch);
		swapToHeroesbutton.DrawSwapButton(pointspritebatch);
		icondragcontroller.DrawIconDragController(pointspritebatch);
	}
}
