using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.DraggedIconSystem.PopUpMessage;

internal class PopUpHandler
{
	private string DescText;

	private string DescText2;

	private Color Clr;

	private float Timer;

	private bool Exiting;

	public PopUpHandler(TryToAssignWeaponResult trytoassignweaponresult, Weapon weapon, Player player)
	{
		DescText = "";
		DescText2 = "";
		Clr = Color.White;
		Exiting = false;
		switch (trytoassignweaponresult)
		{
		case TryToAssignWeaponResult.SellWeapon:
			LayoutSharedData.PrepareEquipmentLayoutData(weapon);
			PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.EquipmentSell);
			break;
		case TryToAssignWeaponResult.CanBeMerged:
			if (player.inventory.weaponsInventory.WeaponInventoryStatus[(int)weapon].CurrentUpgradeLevel < (int)WeaponData.MaxNumberOfLevelsForWeaponUpgrades && player.inventory.weaponsInventory.WeaponInventoryStatus[(int)weapon].NumberHeldInReserve > 0)
			{
				LayoutSharedData.PrepareEquipmentLayoutData(weapon);
				LayoutSharedData.equipmentSlotIndex_ID = (int)weapon;
				PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.EquipmentMerge);
			}
			break;
		case TryToAssignWeaponResult.CannotBePlaced_UnknownError:
			break;
		case TryToAssignWeaponResult.WeapinCanBeSwappedWithOneInSlot_WeaponInSlotIsDestroyed:
			LayoutSharedData.PrepareEquipmentLayoutData(weapon);
			PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.EquipmentBrokenDiscard);
			break;
		case TryToAssignWeaponResult.UnnasiginWeapon_WeaponIsBroken:
			LayoutSharedData.PrepareEquipmentLayoutData(weapon);
			PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.EquipmentBrokenDiscard);
			break;
		case TryToAssignWeaponResult.CannotBePlacedOrSwapped_AnotherSlotHasSameWeapon:
			PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.CannotEquipSameWeapon);
			break;
		case TryToAssignWeaponResult.BringUpWeaponInfo:
			LayoutSharedData.PrepareEquipmentLayoutData(weapon);
			PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.EquipmentInformation);
			break;
		case TryToAssignWeaponResult.WeapponCanBePlacedInThisSlot_AsItIsEmpty:
			break;
		case TryToAssignWeaponResult.WeapinCanBeSwappedWithOneInSlot:
		case TryToAssignWeaponResult.CanUnnassignWeapon:
			break;
		}
	}

	public bool UpdatePopUpHandler(float DeltaTime, TouchInput touchinput)
	{
		return !PremiumCurrencyManager.PremiumOverlayactive;
	}

	public void DrawPopUpHandler(SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawJustifiedText(DescText, 4f, Sengine.ReferenceScreenRes * 0.5f, Clr, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true, Uppercase: true);
		TextFunctions.DrawJustifiedText(DescText2, 4f, new Vector2(Sengine.ReferenceScreenRes.X * 0.5f, Sengine.ReferenceScreenRes.Y * 0.55f), Clr, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true, Uppercase: true);
	}
}
