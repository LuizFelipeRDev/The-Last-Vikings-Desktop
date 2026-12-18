using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using SEngine.Localization;
using TinyNiceVikings.Economy;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Icons;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PremiumCurrency.Layout.equipment;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class EquipmentMergeLayout : BaseLayout
{
	private Vector2 DESCRIPTION_OFFSET = new Vector2(0f, -5f);

	private SuccessRateDisplay successRateDisplay;

	private int WeaponID = 0;

	private int minGoldAmt = 0;

	private Player owner = null;

	private UIButton backButton = null;

	private UITextButton mergeButton = null;

	private MaxButton maxButton;

	private PlusButton plusButton;

	private MinusButton minusButton;

	private UIIconButton getmoregoldButton;

	private CurrencyDisplay mergeCostDisplay = null;

	private Weapon weaponType;

	private bool hasEnoughGold = false;

	public EquipmentMergeLayout(int _weaponSlotIndex, Player player, Weapon weapontobemerged)
	{
		LayoutSharedData.weaponRef = (Weapon)_weaponSlotIndex;
		owner = player;
		WeaponMergePercentages.MWeaponTypeToMerge = weapontobemerged;
		weaponType = weapontobemerged;
		WeaponMergePercentages.CurrentLevelOfWeapon = player.inventory.weaponsInventory.WeaponInventoryStatus[(int)weapontobemerged].CurrentUpgradeLevel;
		DESCRIPTION_OFFSET.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		WeaponID = _weaponSlotIndex;
		frameBox = new UITiledFramebox(6, 4, SceneData.PixelScale);
		frameBox.vLocation = CommonData.FrameboxInitialPosTopOfScreen;
		frameBox.title = Localization.GetText(1385);
		minGoldAmt = (LayoutSharedData.goldToSpend = WeaponMergePercentages.GetWeaponBaseCost(weaponType, player.inventory.weaponsInventory.WeaponInventoryStatus[(int)weaponType].CurrentUpgradeLevel));
		successRateDisplay = new SuccessRateDisplay(weaponType);
		successRateDisplay.vLocation.Y = -135f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		LayoutSharedData.weaponMergeSuccessRate = successRateDisplay.successRate;
		buttons = ButtonManager.CreateButtons(BUTTON_LAYOUT.BACK_AND_MERGE);
		backButton = buttons[0];
		mergeButton = buttons[1] as UITextButton;
		plusButton = new PlusButton();
		plusButton.vLocation.X = 70f;
		minusButton = new MinusButton(minGoldAmt);
		minusButton.vLocation.X = -70f;
		plusButton.vLocation.Y = (minusButton.vLocation.Y = 34f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		minusButton.bActive = false;
		maxButton = new MaxButton();
		maxButton.vLocation.X = 185f;
		maxButton.vLocation.Y = plusButton.vLocation.Y;
		maxButton.bActive = true;
		getmoregoldButton = new UIIconButton(IconData.GetRectange(IconData.SPRITE.BUY_GOLD), IconData.GetTexture(IconData.SPRITE.BUY_GOLD));
		getmoregoldButton.scale = 0f;
		getmoregoldButton.scaleVec.X *= 0.7f;
		getmoregoldButton.vLocation.X = 70f;
		getmoregoldButton.vLocation.Y = 34f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		MakeCostCurrencyDisplay(IconData.SPRITE.COINS);
	}

	public void MakeCostCurrencyDisplay(IconData.SPRITE icontype)
	{
		mergeCostDisplay = new CurrencyDisplay(icontype, this);
		mergeCostDisplay.vLocation.X = 0f;
		mergeCostDisplay.vLocation.Y = 67f * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public int GetCurrentWeaponDurability(Player player)
	{
		ActiveWeapon[] weaponInventoryStatus = player.inventory.weaponsInventory.WeaponInventoryStatus;
		return player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponID].BattlesRemainingUntilDestroyed;
	}

	private bool isMergeButtonRed()
	{
		return mergeButton.textColor == CommonData.FrameTextRedColor;
	}

	public override void AddKeyboardFocusTargets(List<KeyboardFocusTarget> targets)
	{
		if (!IsLerpedIn())
		{
			return;
		}
		base.AddKeyboardFocusTargets(targets);
		if (plusButton != null && plusButton.bActive && plusButton.scale > 0.25f)
		{
			targets.Add(KeyboardFocusTarget.Direct(KeyboardFocusManager.GetButtonScreenRect(plusButton, frameBox.vLocation), StepMergeRateUp));
		}
		if (minusButton != null && minusButton.bActive && minusButton.scale > 0.25f)
		{
			targets.Add(KeyboardFocusTarget.Direct(KeyboardFocusManager.GetButtonScreenRect(minusButton, frameBox.vLocation), StepMergeRateDown));
		}
		if (maxButton != null && maxButton.bActive && maxButton.scale > 0.25f)
		{
			targets.Add(KeyboardFocusTarget.Direct(KeyboardFocusManager.GetButtonScreenRect(maxButton, frameBox.vLocation), ApplyMaxMergeRate));
		}
		if (getmoregoldButton != null && !hasEnoughGold && getmoregoldButton.scale > 0.1f && !FlagSettings.BlockConvertingCurrenyToGold)
		{
			targets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.GetButtonScreenRect(getmoregoldButton, frameBox.vLocation), frameBox.vLocation + getmoregoldButton.vLocation, useReleaseTap: true, useMultiTouchTap: false));
		}
	}

	private void StepMergeRateUp()
	{
		if (successRateDisplay == null || !plusButton.bActive || successRateDisplay.successRate >= WeaponMergePercentages.MergeMaxSuccessRate)
		{
			return;
		}
		successRateDisplay.successRate++;
		LayoutSharedData.goldToSpend = WeaponMergePercentages.GetCostForThisPercent(successRateDisplay.successRate);
		maxButton.bActive = true;
	}

	private void StepMergeRateDown()
	{
		if (successRateDisplay == null || owner == null || !minusButton.bActive || LayoutSharedData.goldToSpend <= minGoldAmt)
		{
			return;
		}
		int gold = owner.inventory.GetItemCount(LootType.Gold);
		do
		{
			successRateDisplay.successRate--;
			LayoutSharedData.goldToSpend = WeaponMergePercentages.GetCostForThisPercent(successRateDisplay.successRate);
			if (successRateDisplay.successRate <= 0)
			{
				break;
			}
		}
		while (gold < LayoutSharedData.goldToSpend);
		maxButton.bActive = true;
	}

	private void ApplyMaxMergeRate()
	{
		if (successRateDisplay == null || successRateDisplay.successRate >= WeaponMergePercentages.MergeMaxSuccessRate)
		{
			return;
		}
		successRateDisplay.successRate = WeaponMergePercentages.MergeMaxSuccessRate;
		LayoutSharedData.goldToSpend = WeaponMergePercentages.GetCostForThisPercent(successRateDisplay.successRate);
		maxButton.bActive = true;
	}

	public override BUTTON_RESULT UpdateButtons(float DeltaTime, Player player)
	{
		int itemCount = player.inventory.GetItemCount(LootType.Gold);
		bool flag = plusButton.UpdatePlusButton(DeltaTime, player, frameBox.vLocation, ref LayoutSharedData.goldToSpend, ref successRateDisplay.successRate);
		bool flag2 = minusButton.UpdateMinusButton(DeltaTime, player, frameBox.vLocation, ref LayoutSharedData.goldToSpend, ref successRateDisplay.successRate);
		if (flag || flag2)
		{
			maxButton.bActive = true;
		}
		maxButton.UpdateMaxButton(DeltaTime, player, frameBox.vLocation, ref LayoutSharedData.goldToSpend, ref successRateDisplay.successRate);
		hasEnoughGold = LayoutSharedData.goldToSpend <= itemCount;
		if (!hasEnoughGold)
		{
			mergeButton.textColor = CommonData.FrameTextRedColor;
		}
		else
		{
			mergeButton.textColor = CommonData.FrameTextOrangeColor;
		}
		plusButton.bActive = hasEnoughGold && successRateDisplay.successRate < WeaponMergePercentages.MergeMaxSuccessRate;
		if (!FlagSettings.BlockConvertingCurrenyToGold)
		{
			if (plusButton.scale == 0f && !hasEnoughGold && player.player.touchinput.MultiTouchTouchLocations[0].X < 0f)
			{
				getmoregoldButton.scale += DeltaTime * 10f;
				getmoregoldButton.scale = ((getmoregoldButton.scale > SceneData.PixelScale) ? SceneData.PixelScale : getmoregoldButton.scale);
			}
			else if (hasEnoughGold)
			{
				getmoregoldButton.scale -= DeltaTime * 10f;
				if (getmoregoldButton.scale < 0f)
				{
					getmoregoldButton.scale = 0f;
				}
			}
		}
		mergeCostDisplay.UpdateCurrencyDisplay(LayoutSharedData.goldToSpend);
		LayoutSharedData.weaponMergeSuccessRate = successRateDisplay.successRate;
		TouchInput touchinput = player.player.touchinput;
		if (backButton.IsClicked(touchinput, Vector2.Zero) || player.inputmap.BackTapped)
		{
			player.inputmap.ConsumBackButton();
			return BUTTON_RESULT.BACK;
		}
		if (mergeButton.IsClicked(touchinput, Vector2.Zero))
		{
			if (isMergeButtonRed())
			{
				return BUTTON_RESULT.GO_TO_BLACKHAND;
			}
			return BUTTON_RESULT.SPECIAL_ACTION;
		}
		if (getmoregoldButton.IsClicked(touchinput, frameBox.vLocation) && !FlagSettings.BlockConvertingCurrenyToGold)
		{
			return BUTTON_RESULT.GET_MORE_GOLD;
		}
		return BUTTON_RESULT.NONE;
	}

	public override void Draw(SpriteBatch pointspritebatch)
	{
		frameBox.DrawFramebox(pointspritebatch, Vector2.Zero);
		successRateDisplay.DrawSuccessRateDisplay(pointspritebatch, frameBox.vLocation);
		mergeCostDisplay.DrawCurrencyDisplay(pointspritebatch, frameBox.vLocation);
		maxButton.DrawButton(pointspritebatch, frameBox.vLocation);
		plusButton.DrawButton(pointspritebatch, frameBox.vLocation);
		minusButton.DrawButton(pointspritebatch, frameBox.vLocation);
		getmoregoldButton.DrawButton(pointspritebatch, frameBox.vLocation);
		if (hasEnoughGold)
		{
			TextFunctions.DrawJustifiedText(Localization.GetText(1386), SceneData.PixelScale, frameBox.vLocation + DESCRIPTION_OFFSET, CommonData.FrameTextColor, 1f, CommonData.FrameTextFont, pointspritebatch);
		}
		else
		{
			TextFunctions.DrawJustifiedText(Localization.GetText(1334), SceneData.PixelScale, frameBox.vLocation + DESCRIPTION_OFFSET, CommonData.FrameTextRedColor, 1f, CommonData.FrameTextFont, pointspritebatch);
		}
		ButtonManager.Draw(frameBox, pointspritebatch, BUTTON_LAYOUT.BACK_AND_MERGE, buttons);
	}
}
