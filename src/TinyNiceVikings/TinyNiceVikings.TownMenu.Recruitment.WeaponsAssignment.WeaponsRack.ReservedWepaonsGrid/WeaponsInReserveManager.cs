using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.WeaponsRack.ReservedWepaonsGrid;

internal class WeaponsInReserveManager
{
	public List<WeaponIconWithStats> weaponicons;

	private static Vector2 TopLeftOffset;

	public float FullheightOfAllIcons;

	private WeaponGridFilter weaponsgridfilter;

	internal static float WidthOfZone = 179f;

	internal static float BottomOfZone;

	private bool IsForPostRaid;

	private ViewType filtertype;

	public WeaponsInReserveManager(Player player, float ParentScale, bool _IsForPostRaid, out float StartYForFocusedIcon)
	{
		StartYForFocusedIcon = 0f;
		IsForPostRaid = _IsForPostRaid;
		BottomOfZone = Sengine.ReferenceScreenRes.Y - SceneData.PixelScale * SceneData.FloorHeight;
		BottomOfZone -= 130f;
		filtertype = ViewType.WeaponsRack_All;
		TopLeftOffset = new Vector2(58f, 64f);
		TopLeftOffset.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		weaponsgridfilter = new WeaponGridFilter(filtertype, player.inventory);
		weaponicons = new List<WeaponIconWithStats>();
		int num = 0;
		int num2 = 3;
		int num3 = 0;
		if (IsForPostRaid)
		{
			num2 = 5;
		}
		float num4 = -1f;
		float num5 = -1f;
		float num6 = 12f;
		float num7 = WidthOfZone * ParentScale / (float)(num2 + 1);
		float num8 = 0f;
		if (IsForPostRaid)
		{
			num7 = 0f;
			num8 = WidthOfZone * ((float)num2 - 1f);
			num8 *= 0.5f;
			if (num2 == 5)
			{
				num8 = 8f;
			}
		}
		for (int i = 0; i < weaponsgridfilter.TheseIconIndexes.Count; i++)
		{
			WeaponIconWithStats weaponIconWithStats = new WeaponIconWithStats(weaponsgridfilter.TheseIconIndexes[i], filtertype, player.inventory, player);
			if (num4 == -1f)
			{
				num4 = (float)weaponIconWithStats.weaponiconframe.DrawRect.Width * weaponIconWithStats.weaponiconframe.scale;
				num5 = (float)weaponIconWithStats.weaponiconframe.DrawRect.Height * weaponIconWithStats.weaponiconframe.scale;
			}
			weaponIconWithStats.vLocation = TopLeftOffset + new Vector2(num8 + (WidthOfZone * 0.5f + (float)num * WidthOfZone), num6 + num5 * 0.5f + (float)num3 * (num6 + num5) * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier);
			num++;
			if (num == num2)
			{
				num = 0;
				num3++;
			}
			weaponicons.Add(weaponIconWithStats);
			if (StartYForFocusedIcon == 0f && (weaponIconWithStats.UsingWeaponCanBeMergedIcon || weaponIconWithStats.UsingWeaponBrokenIcon || weaponIconWithStats.UsingNewWeaponFoundIcon))
			{
				StartYForFocusedIcon = weaponIconWithStats.vLocation.Y;
			}
		}
		if (weaponicons.Count > 0)
		{
			FullheightOfAllIcons = (float)(num3 + 2) * (num5 + num6) * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		else
		{
			FullheightOfAllIcons = 0f;
		}
		if (!IsForPostRaid)
		{
			return;
		}
		StartYForFocusedIcon = 0f;
		for (int j = 0; j < player.inventory.weaponsInventory.WeaponsEarned_ButNotTransferred.Count; j++)
		{
			if (j < player.inventory.weaponsInventory.WeaponsEarned_ButNotTransferred[j] && player.inventory.weaponsInventory.WeaponsEarned_ButNotTransferred[j] > -1 && player.inventory.weaponsInventory.WeaponsEarned_ButNotTransferred[j] < weaponicons.Count)
			{
				weaponicons[player.inventory.weaponsInventory.WeaponsEarned_ButNotTransferred[j]].AddRevealComponent(player, j);
				if (StartYForFocusedIcon == 0f)
				{
					StartYForFocusedIcon = weaponicons[player.inventory.weaponsInventory.WeaponsEarned_ButNotTransferred[j]].vLocation.Y;
				}
			}
		}
	}

	public void ResetIcons(Weapon weapon, Player player, bool RsetAll = false)
	{
		for (int i = 0; i < weaponicons.Count; i++)
		{
			if (weaponicons[i].weaponimage.WeaponIndex == (int)weapon || RsetAll)
			{
				weaponicons[i].SetUp(weaponicons[i].weaponimage.WeaponIndex, filtertype, player.inventory, player);
			}
		}
	}

	public void UpdateWeaponsInReserveManager(float DeltaTime, bool IconIsBeingDragged, Vector2 Offset, TouchInput touchinput, ref bool IsTryingToDrag, ref int IndexOfDraggedIcon, bool FullScreenLerpIsActive, Player player, out bool ResetIconsNow_usedForCancellingNew, bool TouchIsInFrame)
	{
		ResetIconsNow_usedForCancellingNew = false;
		if (IconIsBeingDragged)
		{
			return;
		}
		bool IsHeld = false;
		bool flag = false;
		for (int i = 0; i < weaponicons.Count; i++)
		{
			bool flag2 = weaponicons[i].UpdateWeaponIconWithStats(DeltaTime, Offset, touchinput, ref IsHeld, player, i);
			if (!FullScreenLerpIsActive && flag2 && menuStateManager.menustate == MenuState.TownHub && TouchIsInFrame)
			{
				if (player.inventory.weaponsInventory.TryToUnNewThisIcon(i))
				{
					ResetIconsNow_usedForCancellingNew = true;
				}
				TryToAssignWeaponResult tryToAssignWeaponResult = TryToAssignWeaponResult.BringUpWeaponInfo;
				Weapon weaponIndex = (Weapon)weaponicons[i].weaponimage.WeaponIndex;
				LayoutSharedData.equipmentSlotIndex_ID = weaponicons[i].weaponimage.WeaponIndex;
				PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.EquipmentInformation);
			}
			if (FullScreenLerpIsActive || !((weaponicons[i].vLocation + Offset).Y < BottomOfZone))
			{
				continue;
			}
			if (flag2)
			{
				weaponicons[i].SelectOrDeselect(SelectThisIcon: true);
				for (int j = 0; j < weaponicons.Count; j++)
				{
					if (j != i)
					{
						weaponicons[j].SelectOrDeselect(SelectThisIcon: false);
					}
				}
				flag = true;
			}
			if (IsHeld && weaponicons[i].weaponstatus != WeaponIconStatus.PreviouslyDiscovered_HoldingNone && weaponicons[i].weaponstatus != WeaponIconStatus.Undiscovered_Black)
			{
				IsHeld = false;
				IsTryingToDrag = true;
				IndexOfDraggedIcon = i;
			}
		}
	}

	public void DrawWeaponsInReserveManager(SpriteBatch pointspritebatch, Vector2 Offset, bool BlockingDragBecauseIconIsBeingDragged)
	{
		for (int i = 0; i < weaponicons.Count; i++)
		{
			if (weaponicons[i].vLocation.Y + Offset.Y < Sengine.ReferenceScreenRes.Y - 150f && weaponicons[i].vLocation.Y + Offset.Y > 100f - (1f - Sengine.ScreenRationReductionMultiplier.Y) * 400f)
			{
				weaponicons[i].DrawWeaponIconWithStats(pointspritebatch, Offset, BlockingDragBecauseIconIsBeingDragged);
			}
		}
		if (!IsForPostRaid)
		{
			return;
		}
		for (int j = 0; j < weaponicons.Count; j++)
		{
			if (weaponicons[j].vLocation.Y + Offset.Y < Sengine.ReferenceScreenRes.Y + 100f && weaponicons[j].vLocation.Y + Offset.Y > -100f)
			{
				weaponicons[j].PostDrawWeaponIconWithStats(pointspritebatch, Offset);
			}
		}
	}
}
