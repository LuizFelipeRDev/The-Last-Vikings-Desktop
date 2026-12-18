using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Gashapon.GachaRevealScreen;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PremiumCurrency.Layout.equipment;
using TinyNiceVikings.PremiumCurrency.Strings;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.PremiumCurrency.Layout;

internal class EquipmentInfoLayout : BaseLayout
{
	private const float DESCRIPTION_OFFSET_X = 200f;

	private const float DESCRIPTION_OFFSET_Y = 30f;

	private WeaponPanel weaponPanel;

	private FrameSpecialStringPlacementManager descriptionObj;

	private int WeaponID = 0;

	private BUTTON_LAYOUT buttonLayout;

	private UIButton backButton = null;

	private UIButton forgeButton = null;

	private UIButton SellButton = null;

	private bool UsingSell;

	private int ExtrasToSell;

	private bool ShowingGacha;

	private GachaRevealManager gacharevealscreen;

	private static void AddButtonTarget(List<KeyboardFocusTarget> targets, UIButton button)
	{
		if (button == null || !button.bActive || button.scale <= 0f)
		{
			return;
		}
		targets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.GetButtonScreenRect(button, Vector2.Zero), button.vLocation, useReleaseTap: true, useMultiTouchTap: false));
	}

	public override void AddKeyboardFocusTargets(List<KeyboardFocusTarget> targets)
	{
		if (!IsLerpedIn() || ShowingGacha)
		{
			return;
		}
		AddButtonTarget(targets, backButton);
		if (forgeButton != null)
		{
			AddButtonTarget(targets, forgeButton);
		}
		if (SellButton != null && UsingSell)
		{
			AddButtonTarget(targets, SellButton);
		}
	}

	public EquipmentInfoLayout(int _weaponSlotIndex, Player player)
	{
		WeaponID = _weaponSlotIndex;
		UsingSell = false;
		if (WeaponID > -1 && player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponID].NumberHeldInReserve > 0)
		{
			ExtrasToSell = player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponID].NumberHeldInReserve;
			if (!player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponID].IsCurrentlyInUse)
			{
				ExtrasToSell--;
			}
			if (ExtrasToSell > 0)
			{
				UsingSell = true;
			}
		}
		frameBox = new UITiledFramebox(6, 4, SceneData.PixelScale);
		frameBox.vLocation = CommonData.FrameboxInitialPosTopOfScreen;
		initialYValue = frameBox.vLocation.Y;
		frameBox.title = Localization.GetText(1382);
		weaponPanel = new WeaponPanel();
		weaponPanel.vLocation.X = (0f - frameBox.GetTotalWidth()) / 2f + 60f;
		weaponPanel.vLocation.Y = -110f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		weaponPanel.SetWeapon((Weapon)WeaponID, WeaponIconStatus.Normal);
		List<string> Text = new List<string>();
		WeaponDescriptions.GetWeaponDescription((Weapon)WeaponID, ref Text);
		WeaponDescriptions.AddStatsToDescription((Weapon)WeaponID, ref Text, player);
		bool flag = false;
		if (player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponID].NumberHeldInReserve > 1 && (float)player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponID].CurrentUpgradeLevel < WeaponData.MaxNumberOfLevelsForWeaponUpgrades)
		{
			flag = true;
		}
		else if (player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponID].NumberHeldInReserve > 0 && (float)player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponID].CurrentUpgradeLevel < WeaponData.MaxNumberOfLevelsForWeaponUpgrades && player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponID].IsCurrentlyInUse)
		{
			flag = true;
		}
		if (flag)
		{
			buttonLayout = BUTTON_LAYOUT.BACK_AND_MERGE;
		}
		else
		{
			buttonLayout = BUTTON_LAYOUT.SINGLE_BACK_BUTTON;
			if (player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponID].NumberHeldInReserve == -1)
			{
				weaponPanel.SetToLocked();
				Text = new List<string> { Localization.GetText(1387) };
			}
		}
		if (UsingSell)
		{
			if (buttonLayout == BUTTON_LAYOUT.BACK_AND_MERGE)
			{
				buttonLayout = BUTTON_LAYOUT.BACK_AND_MERGE_AND_SELL;
			}
			else
			{
				buttonLayout = BUTTON_LAYOUT.BACK_AND_SELL;
			}
		}
		buttons = ButtonManager.CreateButtons(buttonLayout);
		backButton = buttons[0];
		if (buttonLayout == BUTTON_LAYOUT.BACK_AND_MERGE_AND_SELL)
		{
			SellButton = buttons[1];
			forgeButton = buttons[2];
		}
		else if (buttonLayout == BUTTON_LAYOUT.BACK_AND_SELL)
		{
			SellButton = buttons[1];
		}
		else if (buttons.Count() > 1)
		{
			forgeButton = buttons[1];
		}
		if (UsingSell)
		{
			Text.Add(Localization.GetText(1388));
		}
		if (flag)
		{
		}
		string[] array = new string[Text.Count];
		for (int i = 0; i < Text.Count; i++)
		{
			array[i] = Text[i];
		}
		descriptionObj = new FrameSpecialStringPlacementManager(array, this, FrameSpecialStringPlacementManager.ALIGNMENT.LEFT, 30f, 200f);
	}

	public override BUTTON_RESULT UpdateButtons(float DeltaTime, Player player)
	{
		if (!ShowingGacha)
		{
			weaponPanel.UpdateWeaponPanel(DeltaTime);
			if (backButton.IsClicked(player.player.touchinput, Vector2.Zero) || player.inputmap.BackTapped)
			{
				player.inputmap.ConsumBackButton();
				return BUTTON_RESULT.BACK;
			}
			if (forgeButton != null && forgeButton.IsClicked(player.player.touchinput, Vector2.Zero))
			{
				return BUTTON_RESULT.GO_TO_FORGE_WEAPON;
			}
			if (SellButton != null && SellButton.IsClicked(player.player.touchinput, Vector2.Zero) && UsingSell)
			{
				UsingSell = false;
				forgeButton = null;
				GachaPair gachaPair = new GachaPair();
				gachaPair.loottype = (LootType)Game1.Rnd.Next(0, 6);
				gachaPair.SetGachaType(GACHATYPE.Resource);
				RarityDropType rarityDropType = WeaponRarity.getrarity((Weapon)WeaponID);
				player.inventory.weaponsInventory.SellWeapons(WeaponID);
				gachaPair.CountOrIndex = ExtrasToSell * (2 + (int)rarityDropType * 3);
				switch (rarityDropType)
				{
				case RarityDropType.VeryRare:
					gachaPair.CountOrIndex *= 2;
					break;
				case RarityDropType.UltraRare:
					gachaPair.CountOrIndex *= 3;
					break;
				}
				WeaponAssignementManager.ResetIconsNow = true;
				if (gachaPair.loottype > LootType.Rope)
				{
					gachaPair.loottype = LootType.Gold;
					gachaPair.SetGachaType(GACHATYPE.Gold);
					gachaPair.CountOrIndex *= 10;
				}
				buttonLayout = BUTTON_LAYOUT.SINGLE_BACK_BUTTON;
				PremiumCurrencyManager.HARDBLOCKSTATUSBAR = true;
				gacharevealscreen = new GachaRevealManager(gachaPair, player, _WillUseLerper: true, 0f, GachaLocation.SellWeapons);
				ShowingGacha = true;
				KeyboardFocusManager.Clear();
			}
		}
		if (ShowingGacha && gacharevealscreen.UpdateGachaRevealManager(DeltaTime, player))
		{
			ShowingGacha = false;
			PremiumCurrencyManager.HARDBLOCKSTATUSBAR = false;
		}
		return BUTTON_RESULT.NONE;
	}

	public override void Draw(SpriteBatch pointspritebatch)
	{
		frameBox.DrawFramebox(pointspritebatch, Vector2.Zero);
		weaponPanel.DrawWeaponPanel(pointspritebatch, frameBox.vLocation);
		descriptionObj.DrawStrings(pointspritebatch);
		ButtonManager.Draw(frameBox, pointspritebatch, buttonLayout, buttons);
		if (ShowingGacha)
		{
			gacharevealscreen.DrawGachaRevealManager(pointspritebatch);
		}
	}
}
