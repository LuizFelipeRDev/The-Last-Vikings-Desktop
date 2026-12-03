using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Icons;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PremiumCurrency.Layout.equipment;
using TinyNiceVikings.PremiumCurrency.Strings;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;
using TinyNiceVikings.Utility;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class EquipmentLayout : BaseLayout
{
	private const float DESCRIPTION_OFFSET_X = 200f;

	private const float DESCRIPTION_OFFSET_Y = 70f;

	private UILabelAndCounter durabilityCount = null;

	private WeaponPanel weaponPanel;

	private FrameSpecialStringPlacementManager descriptionObj;

	private int WeaponID = 0;

	private int weaponDurability = 0;

	private int totalDurability = 0;

	private bool isBroken = false;

	private bool notEnoughGold = false;

	private BUTTON_LAYOUT buttonLayout;

	private UIButton backButton = null;

	private UIButton repairButton = null;

	private UIButton goldexchangeButton = null;

	private CurrencyDisplay repairCostDisplay = null;

	private GameObject repairIcon = null;

	public EquipmentLayout(int _weaponSlotIndex, Player player)
	{
		WeaponID = _weaponSlotIndex;
		frameBox = new UITiledFramebox(6, 4, SceneData.PixelScale);
		frameBox.vLocation = CommonData.FrameboxInitialPosTopOfScreen;
		initialYValue = frameBox.vLocation.Y;
		frameBox.title = "EQUIPMENT INFO";
		WeaponData.GetWeaponRepairCost(LayoutSharedData.weaponRef, out LayoutSharedData.goldToSpend, out LayoutSharedData.hacksilverToSpend);
		weaponPanel = new WeaponPanel();
		weaponPanel.vLocation.X = (0f - frameBox.GetTotalWidth()) / 2f + 60f;
		weaponPanel.vLocation.Y = -110f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		weaponDurability = GetCurrentWeaponDurability(player);
		totalDurability = WeaponData.GetNumberOfBattlesThisWeaponSurvivesFor(LayoutSharedData.weaponRef);
		durabilityCount = new UILabelAndCounter("Durability");
		durabilityCount.vLocation.X = -25f;
		durabilityCount.vLocation.Y = -100f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		durabilityCount.currentCount = weaponDurability;
		durabilityCount.totalCount = totalDurability;
		if (weaponDurability <= 0)
		{
			isBroken = true;
			weaponPanel.SetWeapon(LayoutSharedData.weaponRef, WeaponIconStatus.Broken);
			weaponPanel.vLocation.Y -= 20f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			MakeCostCurrencyDisplay(IconData.SPRITE.HACKSILVER_SMALL);
			List<SpecialString> strings = SpecialStringUtil.ConvertNormalStringsToSpecialStrings(StringData.EQUIPMENT_REPAIR_BROKEN, CommonData.FrameTextOrangeColor, "left");
			descriptionObj = new FrameSpecialStringPlacementManager(strings, this, FrameSpecialStringPlacementManager.ALIGNMENT.LEFT, 70f, 200f);
			buttonLayout = BUTTON_LAYOUT.BACK_AND_REPAIR;
		}
		else if (weaponDurability >= totalDurability)
		{
			weaponPanel.SetWeapon(LayoutSharedData.weaponRef, WeaponIconStatus.Normal);
			List<SpecialString> strings2 = SpecialStringUtil.ConvertNormalStringsToSpecialStrings(StringData.EQUIPMENT_FULL_DURABIITY, CommonData.FrameTextOrangeColor, "left");
			descriptionObj = new FrameSpecialStringPlacementManager(strings2, this, FrameSpecialStringPlacementManager.ALIGNMENT.LEFT, 70f, 200f);
			buttonLayout = BUTTON_LAYOUT.SINGLE_BACK_BUTTON;
		}
		else
		{
			weaponPanel.SetWeapon(LayoutSharedData.weaponRef, WeaponIconStatus.Normal);
			notEnoughGold = LayoutSharedData.goldToSpend > player.inventory.GetItemCount(LootType.Gold);
			weaponPanel.vLocation.Y -= 20f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			MakeCostCurrencyDisplay(IconData.SPRITE.COINS);
			List<SpecialString> strings3 = SpecialStringUtil.ConvertNormalStringsToSpecialStrings(StringData.EQUIPMENT_REPAIR, CommonData.FrameTextOrangeColor, "left");
			descriptionObj = new FrameSpecialStringPlacementManager(strings3, this, FrameSpecialStringPlacementManager.ALIGNMENT.LEFT, 70f, 200f);
			if (!notEnoughGold)
			{
				buttonLayout = BUTTON_LAYOUT.BACK_AND_REPAIR;
			}
			else
			{
				buttonLayout = BUTTON_LAYOUT.BACK_AND_GOLDEXCHANGE;
			}
			repairIcon = IconData.MakeIcon(IconData.SPRITE.GREEN_HAMMER);
			repairIcon.scale = SceneData.PixelScale;
			repairIcon.vLocation.X = 70f;
			repairIcon.vLocation.Y = 25f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		buttons = ButtonManager.CreateButtons(buttonLayout);
		backButton = buttons[0];
		if (buttonLayout == BUTTON_LAYOUT.BACK_AND_REPAIR)
		{
			repairButton = buttons[1];
		}
		else if (buttonLayout == BUTTON_LAYOUT.BACK_AND_GOLDEXCHANGE)
		{
			goldexchangeButton = buttons[1];
		}
	}

	public void MakeCostCurrencyDisplay(IconData.SPRITE icontype)
	{
		repairCostDisplay = new CurrencyDisplay(icontype, this);
		repairCostDisplay.vLocation.X = 0f;
		repairCostDisplay.vLocation.Y = 67f * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public int GetCurrentWeaponDurability(Player player)
	{
		ActiveWeapon[] weaponInventoryStatus = player.inventory.weaponsInventory.WeaponInventoryStatus;
		return player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponID].BattlesRemainingUntilDestroyed;
	}

	public override BUTTON_RESULT UpdateButtons(float DeltaTime, Player player)
	{
		if (repairCostDisplay != null)
		{
			if (isBroken)
			{
				repairCostDisplay.UpdateCurrencyDisplay(LayoutSharedData.hacksilverToSpend);
			}
			else
			{
				repairCostDisplay.UpdateCurrencyDisplay(LayoutSharedData.goldToSpend);
			}
		}
		weaponPanel.UpdateWeaponPanel(DeltaTime);
		TouchInput touchinput = player.player.touchinput;
		if (backButton.IsClicked(touchinput, Vector2.Zero))
		{
			return BUTTON_RESULT.BACK;
		}
		if (repairButton != null && repairButton.IsClicked(touchinput, Vector2.Zero))
		{
			if (isBroken)
			{
				LayoutSharedData.hacksilverToSpend = 2;
				return BUTTON_RESULT.CONFIRMATION_FOR_EQUIPMENT_REPAIR;
			}
			return BUTTON_RESULT.SPEND_GOLD;
		}
		if (goldexchangeButton != null && goldexchangeButton.IsClicked(touchinput, Vector2.Zero) && !FlagSettings.BlockConvertingCurrenyToGold)
		{
			return BUTTON_RESULT.GET_MORE_GOLD;
		}
		return BUTTON_RESULT.NONE;
	}

	public override void Draw(SpriteBatch pointspritebatch)
	{
		frameBox.DrawFramebox(pointspritebatch, Vector2.Zero);
		if (repairCostDisplay != null)
		{
			repairCostDisplay.DrawCurrencyDisplay(pointspritebatch, frameBox.vLocation);
		}
		weaponPanel.DrawWeaponPanel(pointspritebatch, frameBox.vLocation);
		if (durabilityCount != null)
		{
			durabilityCount.DrawIconAndCounter(pointspritebatch, frameBox.vLocation);
		}
		descriptionObj.DrawStrings(pointspritebatch);
		if (repairIcon != null)
		{
			repairIcon.Draw(pointspritebatch, IconData.GetTexture(IconData.SPRITE.GREEN_HAMMER), frameBox.vLocation);
		}
		ButtonManager.Draw(frameBox, pointspritebatch, buttonLayout, buttons);
	}
}
