using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.CampFire;
using TinyNiceVikings.TownMenu.MainMenu;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.MerchantShop;

internal class MerchantShopManager
{
	private List<ShopIcon> shopicons;

	public FreeStuff freestuff;

	private LerpHandler_Float Lerper;

	private UITextButton Back_btn;

	private TravellingMerchantRevealManager shoprevealthing;

	private readonly System.Collections.Generic.List<KeyboardFocusTarget> focusTargets = new System.Collections.Generic.List<KeyboardFocusTarget>();

	public MerchantShopManager(Player player, bool IsShop = true)
	{
		freestuff = new FreeStuff(player);
		if (IsShop)
		{
			MenuPositionHandler.BlockMenuDrag = true;
			shopicons = new List<ShopIcon>();
			shopicons.Add(new ShopIcon(ShopIconType.FreeThing, player, freestuff));
			shopicons.Add(new ShopIcon(ShopIconType.FTBP01, player, freestuff));
			shopicons.Add(new ShopIcon(ShopIconType.FTBP02, player, freestuff));
			shopicons.Add(new ShopIcon(ShopIconType.MonsterBox, player, freestuff));
			Lerper = new LerpHandler_Float();
			Lerper.SetLerp(SetStartingSize: true, 1f, 0f, 3f);
			shopicons[0].vLocation = new Vector2(512f, 200f);
			shopicons[1].vLocation = new Vector2(512f, 400f);
			shopicons[2].vLocation = new Vector2(768f, 200f);
			shopicons[3].vLocation = new Vector2(768f, 400f);
			if (TownTutorialManager.activetowntutorial != ActiveTownTutorial.ShowMerchantForFirstTime)
			{
				Back_btn = ButtonGetter.GetBackButton();
			}
		}
	}

	public ShopIconType UpdateMerchantShopManager(Player player, float DeltaTime, out bool GoBack)
	{
		ShopIconType result = ShopIconType.Count;
		Lerper.UpdateLerpHandler(DeltaTime);
		Vector2 iconOffset = new Vector2(Lerper.Value * 1024f, 0f);
		Vector2 backOffset = new Vector2(Lerper.Value * -200f, 0f);
		RegisterKeyboardFocus(player, iconOffset, backOffset);
		for (int i = 0; i < shopicons.Count; i++)
		{
			if (shopicons[i].UpdateShopIconType(player, new Vector2(Lerper.Value * 1024f, 0f), DeltaTime))
			{
				result = shopicons[i].shopicontype;
			}
		}
		GoBack = false;
		if (Back_btn != null)
		{
			GoBack = Back_btn.IsClicked(player.player.touchinput, new Vector2(Lerper.Value * -200f, 0f));
		}
		if (TownShortcut_OverrideManager.ForceThisNomadSubMenu != ShopIconType.Count)
		{
			result = TownShortcut_OverrideManager.ForceThisNomadSubMenu;
			TownShortcut_OverrideManager.ForceThisNomadSubMenu = ShopIconType.Count;
		}
		return result;
	}

	private void RegisterKeyboardFocus(Player player, Vector2 iconOffset, Vector2 backOffset)
	{
		focusTargets.Clear();
		for (int i = 0; i < shopicons.Count; i++)
		{
			ShopIcon icon = shopicons[i];
			if (icon.IsBlocked)
			{
				continue;
			}
			Vector2 center = iconOffset + icon.vLocation;
			Vector2 size = new Vector2(icon.DrawRect.Width * icon.scale, icon.DrawRect.Height * icon.scale * Sengine.ScreenRatioUpwardsMultiplier.Y);
			focusTargets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.MakeScreenRect(center, size), center, useReleaseTap: false, useMultiTouchTap: true));
		}
		if (Back_btn != null && Back_btn.bActive)
		{
			focusTargets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.GetButtonScreenRect(Back_btn, backOffset), Back_btn.vLocation + backOffset, useReleaseTap: true, useMultiTouchTap: false));
		}
		KeyboardFocusManager.UpdatePanel("MerchantShop", player, focusTargets);
	}

	public void DrawMerchantShopManager(MainMenuManager mainmenumanager)
	{
		for (int i = 0; i < shopicons.Count; i++)
		{
			shopicons[i].DrawShopIconType(new Vector2(Lerper.Value * 1024f, 0f));
		}
		if (shoprevealthing != null)
		{
			shoprevealthing.DrawTravellingMerchantRevealManager(AssetContainer.pointspritebatch, mainmenumanager);
		}
		if (Back_btn != null)
		{
			Back_btn.DrawButton(AssetContainer.pointspritebatch, new Vector2(Lerper.Value * -200f, 0f));
		}
	}
}
