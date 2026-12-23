using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.TownMenu.LootVault.GhostBank;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.TownMenu.ShortCuts;

namespace TinyNiceVikings.TownMenu.QuickLinkMenu;

internal class QuickLinkSubMenu
{
	private ScreenFade screenfadeforBG;

	private bool Exiting;

	private SubMenuBtns submenubuttons;

	public QuickLinkSubMenu(Player player)
	{
		screenfadeforBG = new ScreenFade(Game1.WHitePixelRect);
		screenfadeforBG.BeginCustomFade(FadeToBlack: true, 0.7f);
		Exiting = false;
		submenubuttons = new SubMenuBtns(player);
	}

	public bool UpdateQuickLinkSubMenu(ref float DeltaTime, Player player)
	{
		bool result = false;
		screenfadeforBG.UpdateScreenFade(DeltaTime);
		bool flag = true;
		ButtonTypeForSubMeny buttonTypeForSubMeny = submenubuttons.UpdateSubMenuBtns(DeltaTime, player);
		switch (buttonTypeForSubMeny)
		{
		case ButtonTypeForSubMeny.RecruitShop:
			if (menuStateManager.menustate == MenuState.TownHub)
			{
				flag = false;
			}
			else
			{
				ShortCutmanager.lastshortcutpressed = SHORTCUT.UpgradeWeapon;
			}
			goto default;
		case ButtonTypeForSubMeny.BoatShop:
			if (menuStateManager.menustate == MenuState.BoatYard)
			{
				flag = false;
			}
			else
			{
				ShortCutmanager.lastshortcutpressed = SHORTCUT.BuyBoat;
			}
			goto default;
		case ButtonTypeForSubMeny.Barry:
			if (!GhostMerchantDesktopRules.IsAvailable(player))
			{
				break;
			}
			ShortCutmanager.lastshortcutpressed = SHORTCUT.BarryGhostShipGacha;
			menuStateManager.lastmenustate = MenuState.Pier;
			MenuPositionHandler.BlockMenuDrag = true;
			menuStateManager.menustate = MenuState.Pier;
			MenuManager.QuickLinkActivated = true;
			RouteSelectionManager.currentlyselectedRoute = Route.Mercenaries;
			goto default;
		case ButtonTypeForSubMeny.getLoot_LootCave:
			ShortCutmanager.lastshortcutpressed = SHORTCUT.TunnelOfTime;
			goto default;
		case ButtonTypeForSubMeny.GhostVault:
			if (menuStateManager.menustate == MenuState.Vault)
			{
				flag = false;
			}
			else
			{
				ShortCutmanager.lastshortcutpressed = SHORTCUT.LootVault;
			}
			goto default;
		case ButtonTypeForSubMeny.HackSilver:
			PremiumCurrencyManager.ActivatePremiumCurrencyManager(IAPType.IAPOnly);
			goto default;
		case ButtonTypeForSubMeny.Merchant:
			ShortCutmanager.lastshortcutpressed = SHORTCUT.Merchant;
			goto default;
		case ButtonTypeForSubMeny.Pier:
			ShortCutmanager.lastshortcutpressed = SHORTCUT.Pier;
			goto default;
		default:
			if (buttonTypeForSubMeny != ButtonTypeForSubMeny.GhostVault && flag)
			{
				GhostBankUIController.ForceGhistVaultTabsOffScreen = true;
			}
			if (buttonTypeForSubMeny != ButtonTypeForSubMeny.HackSilver && flag)
			{
				TownShortcut_OverrideManager.ShortCutWasTapped(ShortCutmanager.lastshortcutpressed, player);
			}
			break;
		case ButtonTypeForSubMeny.None:
			break;
		}
		if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f || submenubuttons.FocusConfirmed)
		{
			RequestExit();
		}
		if (Exiting && (screenfadeforBG.FadeFromBlackComplete || screenfadeforBG.fAlpha == 0f))
		{
			result = true;
		}
		player.player.touchinput.EmptyTouchInput();
		DeltaTime = 0f;
		return result;
	}

	/// <summary>
	/// Closes the menu the same way any tap does, so B / Escape and the Start
	/// button can back out of it without activating a destination.
	/// </summary>
	internal void RequestExit()
	{
		if (Exiting)
		{
			return;
		}
		Exiting = true;
		submenubuttons.BeginExit();
		screenfadeforBG.BeginFade(FadeToBlack: false);
	}

	public void DrawQuickLinkSubMenu(SpriteBatch pointspritebatch)
	{
		screenfadeforBG.DrawFade(pointspritebatch, AssetContainer.SpriteSheet);
		submenubuttons.DrawSubMenuBtns(pointspritebatch);
	}
}
