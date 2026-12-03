using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Icons;
using TinyNiceVikings.PremiumCurrency.Layout.equipment;
using TinyNiceVikings.PremiumCurrency.Strings;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;
using TinyNiceVikings.Utility;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class EquipmentSellLayout : BaseLayout
{
	private const float DESCRIPTION_OFFSET_X = 200f;

	private const float DESCRIPTION_OFFSET_Y = 70f;

	private UILabelAndCounter durabilityCount = null;

	private WeaponPanel weaponPanel;

	private FrameSpecialStringPlacementManager descriptionObj;

	private int WeaponID = 0;

	private int weaponDurability = 0;

	private int totalDurability = 0;

	private BUTTON_LAYOUT buttonLayout;

	private UIButton backButton = null;

	private UIButton sellButton = null;

	private CurrencyDisplay saleAmtDisplay = null;

	private GameObject moneyIcon = null;

	public EquipmentSellLayout(int _weaponSlotIndex, Player player)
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
		weaponPanel.SetWeapon(LayoutSharedData.weaponRef, WeaponIconStatus.Normal);
		weaponPanel.vLocation.Y -= 20f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		MakeCostCurrencyDisplay(IconData.SPRITE.COINS);
		List<SpecialString> strings = SpecialStringUtil.ConvertNormalStringsToSpecialStrings(StringData.EQUIPMENT_SELL, CommonData.FrameTextOrangeColor, "left");
		descriptionObj = new FrameSpecialStringPlacementManager(strings, this, FrameSpecialStringPlacementManager.ALIGNMENT.LEFT, 70f, 200f);
		moneyIcon = IconData.MakeIcon(IconData.SPRITE.MORE_COINS);
		moneyIcon.scale = SceneData.PixelScale;
		moneyIcon.vLocation.X = 70f;
		moneyIcon.vLocation.Y = 25f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		buttonLayout = BUTTON_LAYOUT.BACK_AND_SELL;
		buttons = ButtonManager.CreateButtons(buttonLayout);
		backButton = buttons[0];
		sellButton = buttons[1];
	}

	public void MakeCostCurrencyDisplay(IconData.SPRITE icontype)
	{
		saleAmtDisplay = new CurrencyDisplay(icontype, this, "Sell");
		saleAmtDisplay.vLocation.X = 0f;
		saleAmtDisplay.vLocation.Y = 67f * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public int GetCurrentWeaponDurability(Player player)
	{
		ActiveWeapon[] weaponInventoryStatus = player.inventory.weaponsInventory.WeaponInventoryStatus;
		return player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponID].BattlesRemainingUntilDestroyed;
	}

	public override BUTTON_RESULT UpdateButtons(float DeltaTime, Player player)
	{
		if (saleAmtDisplay != null)
		{
			int goldCost = 0;
			WeaponData.GetWeaponSaleCost(LayoutSharedData.weaponRef, out goldCost);
			saleAmtDisplay.UpdateCurrencyDisplay(goldCost);
		}
		weaponPanel.UpdateWeaponPanel(DeltaTime);
		TouchInput touchinput = player.player.touchinput;
		if (backButton.IsClicked(touchinput, Vector2.Zero))
		{
			return BUTTON_RESULT.BACK;
		}
		if (sellButton.IsClicked(touchinput, Vector2.Zero))
		{
			return BUTTON_RESULT.SPECIAL_ACTION;
		}
		return BUTTON_RESULT.NONE;
	}

	public override void Draw(SpriteBatch pointspritebatch)
	{
		frameBox.DrawFramebox(pointspritebatch, Vector2.Zero);
		if (saleAmtDisplay != null)
		{
			saleAmtDisplay.DrawCurrencyDisplay(pointspritebatch, frameBox.vLocation);
		}
		weaponPanel.DrawWeaponPanel(pointspritebatch, frameBox.vLocation);
		if (durabilityCount != null)
		{
			durabilityCount.DrawIconAndCounter(pointspritebatch, frameBox.vLocation);
		}
		descriptionObj.DrawStrings(pointspritebatch);
		if (moneyIcon != null)
		{
			moneyIcon.Draw(pointspritebatch, IconData.GetTexture(IconData.SPRITE.MORE_COINS), frameBox.vLocation);
		}
		ButtonManager.Draw(frameBox, pointspritebatch, buttonLayout, buttons);
	}
}
