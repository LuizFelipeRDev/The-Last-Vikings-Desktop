using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons.EquipedWeapons;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.ActiveWeapons;

internal class ActiveWeaponIconsManager
{
	private WeaponGridFilter weapongridfilter;

	public List<WeaponIconWithStats> weaponsiconswithstats;

	public Vector2 BaseOffsetForIconsOnEquippedMenu;

	public bool IsTryingToDrag;

	public int IndexOfDraggedIcon;

	internal static Weapon weapontypetapped;

	internal static bool ResetPowerBars;

	internal static bool SetMergeIconToGreen_ForMerge;

	internal static int IconToMergerWeaponIndex;

	public ActiveWeaponIconsManager(Player player)
	{
		SetMergeIconToGreen_ForMerge = false;
		IconToMergerWeaponIndex = -1;
		weapontypetapped = Weapon.None;
		IsTryingToDrag = false;
		BaseOffsetForIconsOnEquippedMenu = new Vector2(100f, 0f);
		weapongridfilter = new WeaponGridFilter(ViewType.Equipped, player.inventory);
		ResetIcons(player);
	}

	public void DeactivateGreen(int IndexOfDraggedIcon)
	{
		for (int i = 0; i < weaponsiconswithstats.Count; i++)
		{
			weaponsiconswithstats[i].SetGreen(SetGreen: false);
		}
	}

	public void ResetIcons(Player player)
	{
		weaponsiconswithstats = new List<WeaponIconWithStats>();
		float num = Sengine.ReferenceScreenRes.Y - SceneData.PixelScale * SceneData.FloorHeight;
		num -= 121f * SceneData.PixelScale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
		int numberOfUniqueWeaponsInReserve = player.inventory.weaponsInventory.GetNumberOfUniqueWeaponsInReserve(ExcludeEquipped: true);
		int numberOfEquippedWeapons = player.inventory.weaponsInventory.GetNumberOfEquippedWeapons();
		int num2 = Math.Min(4 - numberOfEquippedWeapons, numberOfUniqueWeaponsInReserve);
		for (int i = 0; i < player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes.Count; i++)
		{
			WeaponIconWithStats weaponIconWithStats = new WeaponIconWithStats(player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[i].X, ViewType.ActiveWeaponsGrid, player.inventory, player);
			weaponIconWithStats.vLocation = new Vector2(0f, num);
			num += ((float)weaponIconWithStats.weaponiconframe.DrawRect.Height + 2f) * weaponIconWithStats.weaponiconframe.scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
			if (num2 > 0 && player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[i].X == -1)
			{
				weaponIconWithStats.AddAssignmentMesage();
				num2--;
			}
			weaponsiconswithstats.Add(weaponIconWithStats);
		}
		ResetPowerBars = true;
	}

	public void UpdateActiveWeaponIconsManager(float DeltaTIme, Vector2 Offset, TouchInput touchinput, bool IconIsBeingDragged, out TryToAssignWeaponResult tapweaponresult, Player player, WeaponsRackManager weaponsrackmanager, out bool ResetIconsNow)
	{
		ResetIconsNow = false;
		tapweaponresult = TryToAssignWeaponResult.None;
		bool IsHeld = false;
		if (!IconIsBeingDragged)
		{
			IndexOfDraggedIcon = -1;
		}
		if (IsTryingToDrag && touchinput.TouchLocation.X < 0f)
		{
			IsTryingToDrag = false;
		}
		if (SetMergeIconToGreen_ForMerge)
		{
			for (int i = 0; i < weaponsiconswithstats.Count; i++)
			{
				if (weaponsiconswithstats[i].weaponimage.WeaponIndex == IconToMergerWeaponIndex)
				{
					weaponsiconswithstats[i].SetGreen();
					SetMergeIconToGreen_ForMerge = false;
				}
			}
		}
		for (int j = 0; j < weaponsiconswithstats.Count; j++)
		{
			if (weaponsiconswithstats[j].UpdateWeaponIconWithStats(DeltaTIme, Offset + BaseOffsetForIconsOnEquippedMenu, touchinput, ref IsHeld, player, j))
			{
				if (player.inventory.weaponsInventory.TryToUnNewThisIcon(j))
				{
					ResetIconsNow = true;
				}
				touchinput.EmptyTouchInput();
				if (weaponsiconswithstats[j].weaponimage.WeaponIndex > -1)
				{
					weaponsiconswithstats[j].SelectOrDeselect(SelectThisIcon: true);
					tapweaponresult = TryToAssignWeaponResult.BringUpWeaponInfo;
					weapontypetapped = (Weapon)weaponsiconswithstats[j].weaponimage.WeaponIndex;
					LayoutSharedData.equipmentSlotIndex_ID = weaponsiconswithstats[j].weaponimage.WeaponIndex;
					for (int k = 0; k < weaponsiconswithstats.Count; k++)
					{
						if (k != j)
						{
							weaponsiconswithstats[k].SelectOrDeselect(SelectThisIcon: false);
						}
					}
				}
			}
			if (!IsHeld || IconIsBeingDragged || weaponsiconswithstats[j].weaponimage.WeaponIndex <= -1)
			{
				continue;
			}
			if (weaponsiconswithstats[j].weaponimage.WeaponIndex > -1)
			{
				IsTryingToDrag = true;
				weaponsrackmanager.IsTryingToDrag = false;
				weaponsrackmanager.IndexOfDraggedIcon = -1;
				for (int l = 0; l < weaponsiconswithstats.Count; l++)
				{
					weaponsiconswithstats[l].SelectOrDeselect(SelectThisIcon: false);
				}
			}
			IndexOfDraggedIcon = j;
		}
	}

	public void DrawActiveWeaponIconsManager(SpriteBatch pointspritebatch, Vector2 Offset, bool BlockingDragBecauseIconIsBeingDragged)
	{
		foreach (WeaponIconWithStats weaponsiconswithstat in weaponsiconswithstats)
		{
			weaponsiconswithstat.DrawWeaponIconWithStats(pointspritebatch, Offset + BaseOffsetForIconsOnEquippedMenu, BlockingDragBecauseIconIsBeingDragged);
		}
	}
}
